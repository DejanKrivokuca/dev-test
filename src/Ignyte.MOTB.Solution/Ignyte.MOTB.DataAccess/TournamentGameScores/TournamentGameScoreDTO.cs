using Ignyte.MOTB.DataAccess.SharedModels;

namespace Ignyte.MOTB.DataAccess.TournamentGameScores
{
    public class TournamentGameScoreDTO : BaseDTO
    {
        public Guid Key { get; set; }
        public string Team1Name { get; set; } = "";
        public string Team2Name { get; set; } = "";
        public int Team1Score { get; set; } = 0;
        public int Team2Score { get; set; } = 0;
        public Guid TournamentKey { get; set; }
        public string TournamentName { get; set; } = "";
        public DateTime DateLastUpdated { get; set; }
    }
}
