using Ignyte.MOTB.RazorComponents.TournamentBracket.BracketData.InBracket;

namespace Ignyte.MOTB.RazorComponents.TournamentBracket.TournamentHierarchyCells
{
    public class RoundCell : Ignyte.TournamentBracket.RoundCell<BracketRoundData>
    {
        public RoundCell() : base(new BracketRoundData())
        { }

        public RoundCell(BracketRoundData data) : base(data)
        {

        }

        public GameCell GetGame(int index)
        {
            return (childCells![index] as GameCell)!;
        }
    }
}
