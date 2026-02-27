using System.ComponentModel.DataAnnotations;
using Ignyte.MOTB.DataAccess.OfficialTournamentToGameTypes;
using Ignyte.MOTB.DataAccess.SharedModels;
using Ignyte.MOTB.DataAccess.TournamentToTeams;

namespace Ignyte.MOTB.DataAccess.Tournaments
{

    public class TournamentForGroupDTO : BaseDTO
    {
        public TournamentForGroupDTO()
        {
            this.OfficialTournamentToGameTypeDTOList = new List<OfficialTournamentToGameTypeDTO>();
        }
        public Guid? Key { get; set; }

        [Required] public Guid TSportKey { get; set; }
        public string SportName { get; set; } = "";

        [Required] public Guid MasterTBracketKey { get; set; }

        [Required] public Guid TBracketSizeKey { get; set; }

        public int BracketSize { get; set; }

        [Required][StringLength(100)] public string Name { get; set; } = "";

        [Required] public int Year { get; set; } = -1;

        [Required] public DateTime DateTimeStart { get; set; }
        public DateTime? DateTimeEnd { get; set; }

        public int MaxEntriesPerPlayer { get; set; } = 1;

        public string GameType { get; set; } = "";
        public int TotalEntryCount { get; set; }
        public int DistinctUserCount { get; set; }
        public bool IsFinished { get; set; } = false;
        public bool IsStarted { get; set; } = false;
        public bool? IsPublished { get; set; } = false;
        public bool IsCreateEntryActionAllowed { get; set; } = false;

        public List<OfficialTournamentToGameTypeDTO> OfficialTournamentToGameTypeDTOList { get; set; }

        public Guid GroupToTournamentKey { get; set; }
        public Guid GameTypeKey { get; set; }
        public Guid UserKey { get; set; }
        public Guid OfficialTournamentToGameTypeKey { get; set; }
        public string ActionName { get; set; } = string.Empty;
    }
}
