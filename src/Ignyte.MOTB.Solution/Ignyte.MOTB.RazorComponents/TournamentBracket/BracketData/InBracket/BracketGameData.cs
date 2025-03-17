using Ignyte.TournamentBracket;

namespace Ignyte.MOTB.RazorComponents.TournamentBracket.BracketData.InBracket
{
    public class BracketGameData : IGameData
    {
        public int?[] Score { get; set; } = new int?[2];

        public int WinnerIndex { get; set; } = -1;

        public Guid DatabaseId { get; set; }

        public bool IsFirstPositionOfTeam1InTournament { get; set; } = false;
        public bool IsFirstPositionOfTeam2InTournament { get; set; } = false;
        public int DbGameNumber { get; set; }

    }
}
