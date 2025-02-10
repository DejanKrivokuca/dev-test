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

        public struct Public
        {
            public const string BracketViewTemplate = "/tournamentbracket/view/{0}";
        }

    }
}
