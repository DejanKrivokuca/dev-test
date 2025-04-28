using Ignyte.TournamentBracket;

namespace Ignyte.MOTB.RazorComponents.TournamentBracket.BracketData.InBracket
{
    public class BracketTournamentData : ITournamentCellData
    {
        public Guid DatabaseId { get; set; }
        
        public int RoundsCountWithTeamSelection { get; set; } = 1;

        public BracketTournamentData()
        { }
    }
}
