namespace Ignyte.MOTB.Blazor.Server.Middleware;

/// <summary>
/// Middleware that redirects authenticated users with unconfirmed email to the email confirmation page.
/// Only applies to page navigation requests — static files, Blazor framework, and SignalR are excluded.
/// </summary>
public class EmailConfirmationMiddleware
{
    private readonly RequestDelegate _next;

    private static readonly HashSet<string> ExcludedExactPaths = new(StringComparer.OrdinalIgnoreCase)
    {
        "/confirmemail",
        "/login",
        "/signup",
        "/logout",
        "/forgotpassword",
        "/resetpassword",
        "/accessdenied",
        "/auto-signin",
        "/about",
        "/howtoplay",
        "/termsandconditions",
        "/privacypolicy"
    };

    private static readonly HashSet<string> ExcludedCustomerPaths = new(StringComparer.OrdinalIgnoreCase)
    {
        "/customer/emailconfirmationneeded",
        "/customer/about",
        "/customer/howtoplay"
    };

    private static readonly string[] ExcludedPathPrefixes =
    [
        "/_framework",
        "/_content",
        "/_blazor",
        "/css",
        "/js",
        "/images",
        "/assets",
        "/favicon",
        "/SocialGroupChatHub",
        "/SocialGroupToTournamentChatHub",
        "/Culture"
    ];

    public EmailConfirmationMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (ShouldSkip(context))
        {
            await _next(context);
            return;
        }

        // Check claim — no DB call. If claim is missing (old cookie), allow through.
        var emailConfirmedClaim = context.User.FindFirst("EmailConfirmed");
        if (emailConfirmedClaim != null && emailConfirmedClaim.Value == bool.FalseString)
        {
            context.Response.Redirect("/customer/emailconfirmationneeded");
            return;
        }

        await _next(context);
    }

    private static bool ShouldSkip(HttpContext context)
    {
        // Only check authenticated users
        if (context.User.Identity?.IsAuthenticated != true)
            return true;

        var path = context.Request.Path.Value ?? string.Empty;

        // Skip excluded exact paths (public + auth pages)
        if (ExcludedExactPaths.Contains(path))
            return true;

        // Skip allowed customer paths for unconfirmed users
        if (ExcludedCustomerPaths.Contains(path))
            return true;

        // Skip excluded path prefixes (static files, Blazor framework, SignalR hubs)
        foreach (var prefix in ExcludedPathPrefixes)
        {
            if (path.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                return true;
        }

        // Skip non-page requests (API calls with Accept: application/json, etc.)
        // But allow normal browser navigation
        if (context.Request.Headers.Accept.ToString().Contains("application/json"))
            return true;

        return false;
    }
}

public static class EmailConfirmationMiddlewareExtensions
{
    public static IApplicationBuilder UseEmailConfirmation(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<EmailConfirmationMiddleware>();
    }
}
