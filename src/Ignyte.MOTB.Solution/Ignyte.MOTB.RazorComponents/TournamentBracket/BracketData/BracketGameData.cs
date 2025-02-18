using Ignyte.TournamentBracket;

namespace Ignyte.MOTB.RazorComponents.TournamentBracket.BracketData
{
    public class BracketGameData : IGameData
    {
        public int?[] Score { get; set; } = new int?[2];

        public int WinnerIndex { get; set; } = -1;

        public Guid DatabaseId { get; set; }
    }
}
