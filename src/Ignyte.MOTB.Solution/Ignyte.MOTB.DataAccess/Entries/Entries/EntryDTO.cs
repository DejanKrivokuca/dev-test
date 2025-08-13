using System.ComponentModel.DataAnnotations;
using Ignyte.MOTB.DataAccess.SharedModels;

namespace Ignyte.MOTB.DataAccess.Entries
{
    public class EntryDTO : BaseDTO
    {
        [Required] public Guid Key { get; set; }

        [Required] public Guid TIdentityUserId { get; set; }

        public string Username { get; set; } = string.Empty;

        [StringLength(50)] public string? Name { get; set; }

        [Required] [StringLength(16)] public required string Type { get; set; }

        public Guid? TOfficialTournamentToGameTypeKey { get; set; }

        public string TournamentName { get; set; } = string.Empty;

        public Guid? TGroupToTournamentKey { get; set; }
        public string GroupName { get; set; } = string.Empty;
        public int GroupMembersCount { get; set; } = 0;

        public bool? IsGroupPublic { get; set; }
        public bool? IsEntryValidForEdit { get; set; }

        public Guid? TBracketKey { get; set; }

        public Guid? TTeamKey { get; set; }
        public string TeamName { get; set; } = string.Empty;

        [Required] public DateTime DateTimeEntered { get; set; }

        public DateTime? DateTimeUpdated { get; set; }

        public int Rank { get; set; } = 0;
        public int Points { get; set; } = 0;
        public int PossiblePoints { get; set; } = 0;

        public bool IsCompleted { get; set; } = false;
        public string PackedWinnerList { get; set; } = string.Empty;
    }
}


