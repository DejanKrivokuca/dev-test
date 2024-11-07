using System.Diagnostics;
using System.Runtime.Serialization;
using System.Text.Json;
using Csla;
using Ignyte.MOTB.BusinessLayer.Criteria;
using Ignyte.MOTB.DataAccess.Tournaments;
using Ignyte.MOTB.DataAccess.Tournaments.Query;

namespace Ignyte.MOTB.BusinessLayer.Tournaments
{
    public partial class ReadOnlyTournamentListTotalCount
    {

        [Fetch]
        private void Fetch(TournamentListQueryPageObjectCriteria criteria, [Inject] ITournamentDal dal)
        {
            if (criteria.TournamentListQueryPageObject == null) return;
            TotalCount = dal.FetchPagedTotalCount(criteria.TournamentListQueryPageObject);
        }

        [Fetch]
        private void Fetch(string jsonData, [Inject] ITournamentDal dal)
        {
            // Deserialize the JSON data
            Debug.WriteLine(jsonData);
            var myData = JsonSerializer.Deserialize<TournamentListQueryPageObject>(jsonData);
            if (myData == null) return;
            TotalCount = dal.FetchPagedTotalCount(myData);

            Debug.WriteLine($"Total number of elements: {this.TotalCount}");
        }
    }
}
