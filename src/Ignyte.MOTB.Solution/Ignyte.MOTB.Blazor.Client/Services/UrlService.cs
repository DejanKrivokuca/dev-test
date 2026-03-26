using Ignyte.MOTB.RazorComponents.SharedClasses;

namespace Ignyte.MOTB.Blazor.Client.Services
{
    public class UrlService
    {
        public struct Customer
        {
            public const string BracketViewTemplate = "/customer/tournamentbracket/view/{0}";
            public const string GroupJoinTemplate = "/customer/groups?joinGroupId={0}";
            public const string Leadeboards = "/customer/leaderboards";
        }

        public struct QueryStrings
        {
            public const string TournamentId = "tournamentId";
        }

        public struct Public
        {
            public const string BracketViewTemplate = "/tournamentbracket/view/{0}";
        }

        public static string GetTeamLogoUrl(string? icon)
        {
            if (string.IsNullOrEmpty(icon))
                return Constants.TeamLogos.Default;

            if (icon.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                icon.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                return icon;

            return $"{Constants.TeamLogos.Path}{icon}";
        }

    }
}
