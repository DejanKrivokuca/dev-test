using Ignyte.TournamentBracket;

namespace Ignyte.MOTB.RazorComponents.TournamentBracket.BracketData.InBracket
{
    public class BracketRoundData : IRoundCellData
    {
        public string RoundName { get; set; } = string.Empty;

        public Guid DatabaseId { get; set; }
    }
}
