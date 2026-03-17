namespace Ignyte.MOTB.DataAccess.Leaderboards
{
    public class LeaderboardDTO
    {
        public Guid? Key { get; set; }
        public string EntryName { get; set; } = "";
        public string TournamentName { get; set; } = "";
        public Guid? TournamentKey { get; set; }
        public string Year { get; set; } = "";
        public string Username { get; set; } = "";
        public int Points { get; set; }
        public int Position { get; set; }
        public int PossiblePoints { get; set; }
        public string GameType { get; set; } = "";
        public string Sport { get; set; } = "";
        public Guid? TraditionalEntryKey { get; set; }
        public Guid? FantasyEntryKey { get; set; }
        public Guid? RandomPickEntryKey { get; set; }
        public DateTime? EntryEndDateTime { get; set; }
    }
}