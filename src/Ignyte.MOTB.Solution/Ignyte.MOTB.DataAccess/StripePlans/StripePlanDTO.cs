using System.ComponentModel.DataAnnotations;
using Ignyte.MOTB.DataAccess.SharedModels;

namespace Ignyte.MOTB.DataAccess.StripePlans
{
    public class StripePlanDTO: BaseDTO
    {
        public Guid Key { get; set; }

        [Required]
        [StringLength(50)]
        public required string Name { get; set; }

        [StringLength(500)] public string Description { get; set; } = string.Empty;

        [Required]
        [StringLength(150)]
        public required string StripeKey { get; set; }

        [Required]
        public bool IsSubscription { get; set; }

        [Required]
        public bool IsSinglePayment { get; set; }

        public bool IsActive { get; set; }
    }
}

