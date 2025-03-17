using Ignyte.MOTB.RazorComponents.TournamentBracket.BracketData.InBracket;

namespace Ignyte.MOTB.RazorComponents.TournamentBracket.TournamentHierarchyCells
{
    public class TournamentCell :
        Ignyte.TournamentBracket.TournamentCell
        <
            BracketTournamentData,
            RoundCell, BracketRoundData,
            GameCell, BracketGameData,
            TeamCell, BracketTeamData
        >
    {
        public TournamentCell(BracketTournamentData data) : base(data)
        { }

        public TournamentCell(Ignyte.TournamentBracket.StandardGameCountInTournamentEnum standardGameCountInTournamentEnum) : base(new BracketTournamentData(), standardGameCountInTournamentEnum)
        { }

        public RoundCell GetRound(int index)
        {
            return (childCells![index] as RoundCell)!;
        }
    }
}
