using Ignyte.MOTB.DataAccess.FantasyDraftedTeams;
using Ignyte.MOTB.DataAccess.Games;
using Ignyte.MOTB.DataAccess.SharedModels;

namespace Ignyte.MOTB.DataAccess.Entries.FantasyEntries
{
    public class FantasyEntryDTO : BaseDTO
    {
        public FantasyEntryDTO()
        {
            this.FantasyDraftedTeamList = new List<FantasyDraftedTeamDTO>();
        }

        public Guid? Key { get; set; }
        public Guid TIdentityUserId { get; set; }
        public Guid? AccessUserId { get; set; }
        public Guid? TOfficialTournamentToGameTypeKey { get; set; }
        public Guid? TGroupToTournamentKey { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime DateTimeEntered { get; set; }
        public DateTime? DateTimeUpdated { get; set; }
        public string AccessUserRole { get; set; } = string.Empty;
        public List<FantasyDraftedTeamDTO> FantasyDraftedTeamList { get; set; }
    }
}
