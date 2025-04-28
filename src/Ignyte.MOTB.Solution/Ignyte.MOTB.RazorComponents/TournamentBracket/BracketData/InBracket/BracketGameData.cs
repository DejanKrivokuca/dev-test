using Ignyte.TournamentBracket;

namespace Ignyte.MOTB.RazorComponents.TournamentBracket.BracketData.InBracket
{
    public class BracketGameData : IGameCellData
    {
        public float?[] Score { get; set; } = new float?[2];

        public GameWinnerData Winner { get; set; } = new GameWinnerData();

        public Guid DatabaseId { get; set; }

        public bool IsFirstPositionOfTeam1InTournament { get; set; } = false;
        public bool IsFirstPositionOfTeam2InTournament { get; set; } = false;
        public int DbGameNumber { get; set; }
    }
}
