using System.ComponentModel.DataAnnotations;
using Ignyte.MOTB.DataAccess.SharedModels;

namespace Ignyte.MOTB.DataAccess.GroupUserInvites
{
    public class GroupUserInviteDTO: BaseDTO
    {
        public Guid Key { get; set; }

        [Required]
        [StringLength(256)]
        public required string Email { get; set; }

        public Guid? TIdentityUserId { get; set; }

        [Required]
        public Guid TGroupKey { get; set; }

        public DateTime InvitationDate { get; set; }

        public bool IsAccepted { get; set; }

        public DateTime? DateAccepted { get; set; }

        public int TotalNumber { get; set; }
    }
}

