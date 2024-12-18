using Ignyte.MOTB.DataAccess.SharedModels;
using System;
using System.ComponentModel.DataAnnotations;

namespace Ignyte.MOTB.DataAccess.GroupToUsers

{
    public class GroupToUserDTO : BaseDTO
    {
        public Guid? Key { get; set; }

        public Guid TGroupKey { get; set; }

        public Guid TIdentityUserId { get; set; }

        public DateTime TStamp { get; set; } = DateTime.UtcNow;
        public DateTime DateCreated { get; set; } = DateTime.UtcNow;

        public string Source { get; set; } = AppDomain.CurrentDomain.FriendlyName;


    }
}
