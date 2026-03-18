using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml.Linq;
using Csla;
using Ignyte.MOTB.BusinessLayer.Games;
using Ignyte.MOTB.BusinessLayer.Service;
using Ignyte.MOTB.DataAccess;
using Ignyte.MOTB.DataAccess.Countries;
using Ignyte.MOTB.DataAccess.Groups;
using Ignyte.MOTB.DataAccess.Groups.Models;
using Ignyte.MOTB.DataAccess.Groups.Query;
using Ignyte.MOTB.DataAccess.GroupToUsers;

namespace Ignyte.MOTB.BusinessLayer.GroupToUsers
{
    public partial class GroupToUser() 
    {
        [Create, RunLocal]
        private void Create()
        {
            Key = Guid.Empty;
            base.Child_Create();
        }

        [Insert]
        private async Task Insert([Inject] IGroupToUserDal dal)
        {
            using (BypassPropertyChecks)
            {
                var data = new GroupToUserDTO()
                {
                    TGroupKey = TGroupKey,
                    TIdentityUserId = TIdentityUserId,
                    CreatedBy = CreatedBy
                };
                var result = await dal.InsertAsync(data);
                Key = result.Key;
            }
        }

        [FetchChild]
        private void Fetch(GroupToUserDTO data)
        {
            Key = data.Key;
            TGroupKey = data.TGroupKey;
            TIdentityUserId = data.TIdentityUserId;
        }

        [Delete]
        private async Task DeleteMemberAsync(Guid groupKey, Guid userId, [Inject] IGroupToUserDal dal)
        {
            await dal.DeleteMemberFromGroupAsync(groupKey, userId);
        }
    }
}
