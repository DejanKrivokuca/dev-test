using Ignyte.MOTB.RazorComponents.TournamentBracket.BracketData.InBracket;

namespace Ignyte.MOTB.RazorComponents.TournamentBracket.TournamentHierarchyCells
{
    public class GameCell : Ignyte.TournamentBracket.GameCell<BracketGameData>
    {
        public GameCell() : base(new BracketGameData())
        { }

        public GameCell(BracketGameData data) : base(data)
        { }

        public TeamCell GetTeam(int index)
        {
            return (childCells![index] as TeamCell)!;
        }
    }
}
