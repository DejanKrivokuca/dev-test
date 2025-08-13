namespace Ignyte.MOTB.RazorComponents.TournamentBracket.BracketData.BracketDto
{
    public class Game
    {
        public Guid Key { get; set; }
        public Guid? Team1TTeamKey { get; set; }
        public Guid? Team2TTeamKey { get; set; }
        public Guid? Team1PreviousTGameKey { get; set; }
        public Guid? Team2PreviousTGameKey { get; set; }
        public Guid? WinnerTTeamKey { get; set; }
        public Guid? MasterBracketWinnerTTeamKey { get; set; }
        public int? Team1Score { get; set; }
        public int? Team2Score { get; set; }
        public int RoundNumber { get; set; }
        public int GameNumber { get; set; }
        public DateTime DateTimeStart { get; set; }
    }
}
