using Ignyte.TournamentBracket;

namespace Ignyte.MOTB.RazorComponents.TournamentBracket.BracketData
{
    public class BracketRoundData : IRoundData
    {
        public string RoundName { get; set; } = string.Empty;

        public Guid DatabaseId { get; set; }
    }
}
