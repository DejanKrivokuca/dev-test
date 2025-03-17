using Ignyte.MOTB.RazorComponents.TournamentBracket.BracketData.InBracket;

namespace Ignyte.MOTB.RazorComponents.TournamentBracket.TournamentHierarchyCells
{
    public class TeamCell : Ignyte.TournamentBracket.TeamCell<BracketTeamData>
    {
        public TeamCell() : base(new BracketTeamData())
        { }

        public TeamCell(BracketTeamData data) : base(data)
        { }
    }
}
