using Csla;
using Ignyte.MOTB.DataAccess;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Ignyte.MOTB.DataAccess.Groups;
using Ignyte.MOTB.DataAccess.Groups.Query;

namespace Ignyte.MOTB.BusinessLayer.Groups
{
    public partial class ReadOnlyGroupListTotalCount
    {
        [Fetch]
        private void Fetch(GroupListQueryPageObjectCriteria criteria, [Inject] IGroupDal dal)
        {
            if (criteria.GroupListQueryPageObject == null) return;
            TotalCount = dal.FetchPagedTotalCount(criteria.GroupListQueryPageObject);
        }

        [Fetch]
        private void Fetch(string jsonData, [Inject] IGroupDal dal)
        {
            var myData = JsonSerializer.Deserialize<GroupListQueryPageObject>(jsonData);
            if (myData == null) return;
            TotalCount = dal.FetchPagedTotalCount(myData);

        }
    }
}
