using System.ComponentModel.DataAnnotations;
using Ignyte.MOTB.DataAccess.SharedModels;

namespace Ignyte.MOTB.DataAccess.PaymentRecords
{
    public class PaymentRecordDTO: BaseDTO
    {
        public Guid Key { get; set; }

        [Required]
        public Guid TIdentityUserId { get; set; }

        [Required]
        public Guid TGroupKey { get; set; }

        public Guid? TTournamentKey { get; set; }

        /// <summary>
        /// Direct link to TGroupToTournament.
        /// Null for backward compatibility with old records and subscription payments.
        /// </summary>
        public Guid? TGroupToTournamentKey { get; set; }

        /// <summary>
        /// Tournament Key from joined TGroupToTournament (for validation queries).
        /// Populated via JOIN in DAL.
        /// </summary>
        public Guid? GTT_TTournamentKey { get; set; }

        /// <summary>
        /// GameType Key from joined TGroupToTournament (for validation queries).
        /// Populated via JOIN in DAL.
        /// </summary>
        public Guid? GTT_TGameTypeKey { get; set; }

        [Required]
        public Guid TStripePlanKey { get; set; }

        [Required]
        [StringLength(64)]
        public required PaymentType PaymentType { get; set; }

        [Required]
        [StringLength(500)]
        public required string StripeId { get; set; }

        [Required]
        [StringLength(150)]
        public required string StripeStatus { get; set; }

        [Required]
        public bool WasSuccess { get; set; }

        public DateTime DateTimePurchased { get; set; }

        [Required] public decimal StripeAmount { get; set; }

        public string FullUserName { get; set; } = string.Empty;

        public string GroupName { get; set; } = string.Empty;
        public string TournamentName { get; set; } = string.Empty;
        public DateTime? SubscriptionValidTo { get; set; }
    }
}

