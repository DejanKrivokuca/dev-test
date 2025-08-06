namespace Ignyte.MOTB.RazorComponents.TournamentBracket.BracketData.BracketDto
{
    public class BracketData
    {
        public BracketTypeEnum BracketType { get; set; }
        public Guid BracketKey { get; set; }
        public List<Team> Teams { get; set; }
        public List<Game> Games { get; set; }

        public bool ShowTeamRecords { get; set; } = true;

        public BracketData()
        {
            Teams = new List<Team>();
            Games = new List<Game>();
        }

        /// <summary>
        /// Removes from Teams any team whose Key appears as Team1TTeamKey or Team2TTeamKey
        /// in one of the Games.
        /// </summary>
        public void RemoveTeamsInGames()
        {
            // 1. Gather all the keys used in the games
            var keysInGames = Games
                .SelectMany(g => new[] { g.Team1TTeamKey, g.Team2TTeamKey })
                .Where(k => k.HasValue)
                .Select(k => k!.Value)
                .ToHashSet();

            // 2. Remove any team whose Key is in that set
            Teams.RemoveAll(t => keysInGames.Contains(t.Key));
        }
    }
}
