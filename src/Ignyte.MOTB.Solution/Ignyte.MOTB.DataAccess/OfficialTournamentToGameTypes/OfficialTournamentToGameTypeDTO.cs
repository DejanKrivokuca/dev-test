using Ignyte.MOTB.DataAccess.SharedModels;
using System.ComponentModel.DataAnnotations;

namespace Ignyte.MOTB.DataAccess.OfficialTournamentToGameTypes
{
    [Serializable]
    public class OfficialTournamentToGameTypeDTO : BaseDTO
    {
        public Guid? Key { get; set; }
        [Required] public Guid TTournamentKey { get; set; }
        [Required] public Guid TGameTypeKey { get; set; }
        [Required] public Guid TMessageBoard { get; set; }
        [Required] public decimal? Prizepool { get; set; }
        [Required] public decimal? FantasySalaryCup { get; set; }
        [Required] public bool IsPlayableOfficially { get; set; }
        [Required] public bool IsPlayableByGroup { get; set; }
        [Required] public bool ShowTeamRecords { get; set; }
        public int MaxSpinCount { get; set; } = 1;
    }
}

