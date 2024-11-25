using Ignyte.MOTB.DataAccess.Users;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;

namespace Ignyte.MOTB.Blazor.Server;

public class CookieEvents : CookieAuthenticationEvents
{
    private readonly UserManager<ApplicationUser> _userManager;

    public CookieEvents(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;   
    }

    private const string TicketIssuedTicks = nameof(TicketIssuedTicks);

    public override async Task SigningIn(CookieSigningInContext context)
    {
        context.Properties.SetString(TicketIssuedTicks, DateTimeOffset.UtcNow.Ticks.ToString());
            
        await base.SigningIn(context);
    }

    public override async Task ValidatePrincipal(CookieValidatePrincipalContext context)
    {
        var ticketIssuedTicksValue = context.Properties.GetString(TicketIssuedTicks);

        if (ticketIssuedTicksValue is null || !long.TryParse(ticketIssuedTicksValue, out long ticketIssuedTicks))
        {
            await RejectPrincipalAsync(context);
            return;
        }

        var ticketIssuedUtc = new DateTimeOffset(ticketIssuedTicks, TimeSpan.FromHours(0));

        if (DateTimeOffset.UtcNow - ticketIssuedUtc > TimeSpan.FromDays(3))
        {
            await RejectPrincipalAsync(context);
            return;
        }

        await base.ValidatePrincipal(context);
    }


    private static async Task RejectPrincipalAsync(CookieValidatePrincipalContext context)
    {
        context.RejectPrincipal();
        await context.HttpContext.SignOutAsync();
    }
}
