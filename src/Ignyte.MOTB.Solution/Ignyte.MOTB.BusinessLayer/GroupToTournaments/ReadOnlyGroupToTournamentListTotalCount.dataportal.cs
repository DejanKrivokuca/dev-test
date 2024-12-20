using Csla;
using Ignyte.MOTB.DataAccess;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Ignyte.MOTB.DataAccess.GroupToTournaments;
using Ignyte.MOTB.DataAccess.GroupToTournaments.Query;

namespace Ignyte.MOTB.BusinessLayer.GroupToTournaments
{
    public partial class ReadOnlyGroupToTournamentListTotalCount
    {
        [Fetch]
        private void Fetch(GroupToTournamentListQueryPageObjectCriteria criteria, [Inject] IGroupToTournamentDal dal)
        {
            if (criteria.GroupToTournamentListQueryPageObject == null) return;
            TotalCount = dal.FetchPagedTotalCount(criteria.GroupToTournamentListQueryPageObject);
        }

        [Fetch]
        private void Fetch(string jsonData, [Inject] IGroupToTournamentDal dal)
        {
            var myData = JsonSerializer.Deserialize<GroupToTournamentListQueryPageObject>(jsonData);
            if (myData == null) return;
            TotalCount = dal.FetchPagedTotalCount(myData);

        }
    }
}
