using Ignyte.TournamentBracket;

namespace Ignyte.MOTB.RazorComponents.TournamentBracket.BracketData.InBracket
{
    public class BracketTeamData : ITeamCellData
    {
        public string TeamName { get; set; } = string.Empty;

        public string TeamFullName { get; set; } = string.Empty;

        public string TeamShortName { get; set; } = string.Empty;

        public int Seed { get; set; }

        public string OverallRecord { get; set; } = string.Empty;

        public string ConferenceRecord { get; set; } = string.Empty;

        public string TeamIconUrl { get; set; } = "_content/Ignyte.MOTB.RazorComponents/Icons/shield-crossed-out.png";

        public Guid DatabaseId { get; set; }

        public BracketTeamData()
        {

        }
    }
}
