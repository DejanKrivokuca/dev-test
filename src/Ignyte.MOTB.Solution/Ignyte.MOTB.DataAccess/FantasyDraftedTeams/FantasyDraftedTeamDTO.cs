using Ignyte.MOTB.DataAccess.SharedModels;

namespace Ignyte.MOTB.DataAccess.FantasyDraftedTeams
{
    [Serializable]
    public class FantasyDraftedTeamDTO : BaseDTO
    {
        public Guid? Key { get; set; }
        public Guid FantasyEntryKey { get; set; }
        public Guid TeamKey { get; set; }
        public DateTime Stamp { get; set; }
        public DateTime DateCreated { get; set; }
        public string Source { get; set; } = string.Empty;
        public string TeamName { get; set; } = string.Empty;

    }
}

