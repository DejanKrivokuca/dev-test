using System;
using System.ComponentModel.DataAnnotations;

namespace Ignyte.MOTB.DataAccess.GroupToTournaments
{
    public class GroupToTournamentDTO
    {
        public Guid? Key { get; set; }

        [Required]
        public Guid TGroupKey { get; set; }

        [Required]
        public Guid TTournamentKey { get; set; }

        [Required]
        public Guid TGameTypeKey { get; set; }

        public string GameTypeName { get; set; } = "";

        public int Players { get; set; } = 0;

        [Required]
        public Guid TMessageBoard { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Max entries per player must be at least 1.")]
        public int MaxEntriesPerPlayer { get; set; } = 1;

        [Required]
        public bool IncludesPrizePool { get; set; } = false; 

        [Required]
        [StringLength(50, ErrorMessage = "Entry payment method must not exceed 50 characters.")]
        public string EntryPaymentMethod { get; set; } = string.Empty;

        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "Entry price must be non-negative.")]
        public decimal EntryPrice { get; set; }

        [Required]
        public DateTime TStamp { get; set; } = DateTime.UtcNow;

        [Required]
        public DateTime DateCreated { get; set; } = DateTime.UtcNow;

        [Required]
        [StringLength(50, ErrorMessage = "CreatedBy must not exceed 50 characters.")]
        public string CreatedBy { get; set; } = Environment.UserName; 

        [StringLength(50, ErrorMessage = "LastUpdatedBy must not exceed 50 characters.")]
        public string? LastUpdatedBy { get; set; }

        [Required]
        [StringLength(50, ErrorMessage = "Source must not exceed 50 characters.")]
        public string Source { get; set; } = AppDomain.CurrentDomain.FriendlyName;

        public string Name { get; set; } = "";
        public bool? IsPublic { get; set; }
        public string ShortName { get; set; } = "";
        public string TournamentName { get; set; } = "";
    }
}
