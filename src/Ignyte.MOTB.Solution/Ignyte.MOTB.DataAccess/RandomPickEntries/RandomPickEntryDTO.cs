using Ignyte.MOTB.DataAccess.SharedModels;
using System.ComponentModel.DataAnnotations;

namespace Ignyte.MOTB.DataAccess.RandomPickEntries
{
    public class RandomPickEntryDTO : BaseDTO
    {
        public Guid? Key { get; set; }

        [Required]
        public Guid TIdentityUserId { get; set; }

        [Required]
        public Guid TOfficialTournamentToGameTypeKey { get; set; }

        [Required]
        public Guid TTeamKey { get; set; }

        public string TeamName { get; set; } = string.Empty;

        [Required]
        public DateTime DateTimeEntered { get; set; }

        public Guid? TGroupToTournamentKey { get; set; }
        [Required]
        public string Name { get; set; } = string.Empty;
        public string AccessUserRole { get; set; } = string.Empty;
        public Guid? AccessUserId { get; set; }
        /// <summary>
        /// When true the DAL will allow an administrator (AccessUserRole == Administrator) to bypass normal ownership checks.
        /// </summary>
        public bool AllowAdminOverride { get; set; }
        public DateTime? DateTimeUpdated { get; set; }
    }
}
