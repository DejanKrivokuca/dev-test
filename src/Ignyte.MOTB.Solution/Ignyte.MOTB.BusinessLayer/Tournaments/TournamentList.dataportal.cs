using System.Diagnostics;
using Csla;
using Ignyte.MOTB.BusinessLayer.Criteria;
using Ignyte.MOTB.DataAccess.Tournaments;
using Ignyte.MOTB.DataAccess.Tournaments.Query;
using Newtonsoft.Json;
using JsonSerializer = System.Text.Json.JsonSerializer;

namespace Ignyte.MOTB.BusinessLayer.Tournaments
{
    [Serializable]
    public class TournamentList() : BusinessListBase<TournamentList, Tournament>
    {
        // Example of an additional property

        [Fetch]
        private void Fetch([Inject] ITournamentDal dal,  [Inject] IChildDataPortalFactory childPortalFactory)
        {
            Fetch(name: null, dal,  childPortalFactory);
        }

        [Fetch]
        private void Fetch(string? name, [Inject] ITournamentDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<Tournament>();
                List<TournamentDTO> list = name == null ? dal.Fetch() : dal.Fetch(name);
                foreach (var item in list)
                    Add(portal.FetchChild(item));
            }
        }

        [Fetch]
        private void Fetch(TournamentListQueryPageObjectCriteria criteria, [Inject] ITournamentDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<Tournament>();
                if (criteria.TournamentListQueryPageObject == null) return;
                var tournamentListWithTotalCountModel = dal.FetchPaged(criteria.TournamentListQueryPageObject);

                foreach (var item in tournamentListWithTotalCountModel.TournamentList)
                    Add(portal.FetchChild(item));
            }
        }

        [Fetch]
        private void Fetch(string jsonData, string emptyElement,  [Inject] ITournamentDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            
            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<Tournament>();
                // Deserialize the JSON data
                Debug.WriteLine(jsonData);
                var myData = JsonSerializer.Deserialize<TournamentListQueryPageObject>(jsonData);
                if (myData == null) return;
                var tournamentListWithTotalCountModel = dal.FetchPaged(myData);

                foreach (var item in tournamentListWithTotalCountModel.TournamentList)
                {
                    var fetchObject = portal.FetchChild(item);
                    Add(fetchObject);
                }
            }
        }

        [Update]
        private void Update()
        {
            using (LoadListMode)
            {
                Child_Update();
            }
        }
    }
}
