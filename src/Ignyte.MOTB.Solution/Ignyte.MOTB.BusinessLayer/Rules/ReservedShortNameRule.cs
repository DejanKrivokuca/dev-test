using Csla.Rules;

namespace Ignyte.MOTB.BusinessLayer.Rules
{
    public class ReservedShortNameRule : BusinessRule
    {
        private static readonly HashSet<string> ReservedNames = new(StringComparer.OrdinalIgnoreCase)
        {
            // Blazor pages (single-segment routes)
            "about", "accessdenied", "auto-signin", "confirmemail", "contactus",
            "edituserpublic", "error", "errors", "forgotpassword", "forgotpasswordconfirmation",
            "groups", "howtoplay", "invalidpasswordreset", "leaderboard", "leaderboards", "login", "logins",
            "privacypolicy", "registrationconfirmation", "resetpassword",
            "resetpasswordconfirmation", "signup", "termsandconditions",
            "tournament", "tournaments", "tournamentbracket",
            // Multi-segment root segments
            "administrator", "administrators", "customer", "customers", "api",
            // Controllers
            "logout", "culture", "cslastate",
            // SignalR hubs
            "socialgroupchathub", "socialgrouptoTournamentchathub",
            // Static assets (wwwroot folders)
            "asset", "assets", "bootstrap", "css", "fonts", "font-awesome-6", "images", "js",
            // Infrastructure
            "swagger", "health", "signin-oidc", "signout-callback-oidc", "register"
        };

        public ReservedShortNameRule(Csla.Core.IPropertyInfo primaryProperty)
            : base(primaryProperty)
        {
            InputProperties = [primaryProperty];
        }

        protected override void Execute(IRuleContext context)
        {
            var shortName = (string?)ReadProperty(context.Target, PrimaryProperty);
            if (!string.IsNullOrEmpty(shortName) && ReservedNames.Contains(shortName))
            {
                context.AddErrorResult("This short name is reserved and cannot be used.");
            }
        }
    }
}
