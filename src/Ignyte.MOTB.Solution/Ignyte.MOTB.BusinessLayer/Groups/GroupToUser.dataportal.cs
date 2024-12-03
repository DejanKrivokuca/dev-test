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
using Ignyte.MOTB.DataAccess;
using Ignyte.MOTB.DataAccess.Groups;
using Ignyte.MOTB.DataAccess.Groups.Models;
using Ignyte.MOTB.DataAccess.Groups.Query;

namespace Ignyte.MOTB.BusinessLayer.Groups
{
    [Serializable]
    public class GroupToUser() : BusinessListBase<GroupList, Group>
    {
        [Fetch]
        private async Task Fetch(Guid groupId, [Inject] IGroupDal dal)
        {
            var result = await dal.InsertGroupToUserAsync(groupId);

        }
    }
}
