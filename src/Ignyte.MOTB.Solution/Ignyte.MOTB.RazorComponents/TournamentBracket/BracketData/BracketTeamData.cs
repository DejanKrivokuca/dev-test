using Ignyte.TournamentBracket;

namespace Ignyte.MOTB.RazorComponents.TournamentBracket.BracketData
{
    public class BracketTeamData : ITeamData
    {
        public string TeamName { get; set; } = string.Empty;

        public int Seed { get; set; }

        public string TeamIconUrl { get; set; } = "_content/Ignyte.MOTB.RazorComponents/Icons/shield-crossed-out.png";

        public Guid DatabaseId { get; set; }

        public BracketTeamData()
        {

        }

        public BracketTeamData(string teamName)
        {
            TeamName = teamName;
        }
    }
}
