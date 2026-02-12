using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;

namespace Ignyte.MOTB.Blazor.Server.Components.Pages.Public.Users;

/// <summary>
/// SSR page that handles one-time auto-login after signup.
/// Receives an encrypted time-limited token (Data Protection API) containing the userId.
/// Must run without @rendermode (SSR) to have access to HttpContext for setting auth cookies.
/// </summary>
public partial class AutoSignIn : ComponentBase
{
    [SupplyParameterFromQuery(Name = "token")]
    public string? Token { get; set; }

    protected override async Task OnInitializedAsync()
    {
        var httpContext = HttpContextAccessor.HttpContext;
        if (httpContext is null)
        {
            Logger.LogWarning("AutoSignIn: HttpContext is null");
            return;
        }

        if (string.IsNullOrEmpty(Token))
        {
            Logger.LogWarning("AutoSignIn: No token provided");
            httpContext.Response.Redirect("/login");
            return;
        }

        // Decrypt and validate the time-limited token
        Guid userId;
        try
        {
            var protector = DataProtectionProvider
                .CreateProtector("AutoSignIn")
                .ToTimeLimitedDataProtector();
            var userIdString = protector.Unprotect(Token);
            userId = Guid.Parse(userIdString);
        }
        catch (Exception ex)
        {
            Logger.LogWarning(ex, "AutoSignIn: Invalid or expired token");
            httpContext.Response.Redirect("/login");
            return;
        }

        var user = await UserManager.FindByIdAsync(userId.ToString());
        if (user is null)
        {
            Logger.LogWarning("AutoSignIn: User {UserId} not found", userId);
            httpContext.Response.Redirect("/login");
            return;
        }

        // Build claims matching the Login page pattern
        var roles = await UserManager.GetRolesAsync(user);
        var identity = new ClaimsIdentity("custom");
        var claims = new List<Claim>
        {
            new(ClaimTypes.Name, user.Username ?? string.Empty, ClaimValueTypes.String),
            new(ClaimTypes.Email, user.Email ?? string.Empty, ClaimValueTypes.Email),
            new(ClaimTypes.GivenName, user.FirstName ?? string.Empty, ClaimValueTypes.String),
            new(ClaimTypes.Surname, user.LastName ?? string.Empty, ClaimValueTypes.String),
            new("ActiveRole", roles.FirstOrDefault() ?? string.Empty, ClaimValueTypes.String),
            new(ClaimTypes.NameIdentifier, user.Id.ToString()!, ClaimValueTypes.String),
            new("EmailConfirmed", user.EmailConfirmed.ToString(), ClaimValueTypes.Boolean),
        };

        foreach (var role in roles)
            claims.Add(new Claim(ClaimTypes.Role, role, ClaimValueTypes.String));

        identity.AddClaims(claims);
        var principal = new ClaimsPrincipal(identity);

        await httpContext.SignInAsync(
            IdentityConstants.ApplicationScheme,
            principal,
            new AuthenticationProperties());

        Logger.LogInformation("AutoSignIn: User {UserId} signed in after signup", userId);
        httpContext.Response.Redirect("/customer/emailconfirmationneeded");
    }
}
