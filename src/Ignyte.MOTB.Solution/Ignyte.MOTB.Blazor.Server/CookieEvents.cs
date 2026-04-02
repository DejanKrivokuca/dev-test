using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;

namespace Ignyte.MOTB.Blazor.Server;

public class CookieEvents : CookieAuthenticationEvents
{
    private readonly ISecurityStampValidator _stampValidator;

    public CookieEvents(ISecurityStampValidator stampValidator)
    {
        _stampValidator = stampValidator;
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

        // Validate security stamp (uses interval-based caching — hits DB only once per ValidationInterval)
        await _stampValidator.ValidateAsync(context);
    }


    private static async Task RejectPrincipalAsync(CookieValidatePrincipalContext context)
    {
        context.RejectPrincipal();
        await context.HttpContext.SignOutAsync();
    }
}
