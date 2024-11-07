using System.Diagnostics;
using System.Text.Json;
using Csla;
using Ignyte.MOTB.BusinessLayer.Criteria;
using Ignyte.MOTB.DataAccess.Teams;
using Ignyte.MOTB.DataAccess.Teams.Query;

namespace Ignyte.MOTB.BusinessLayer.Teams
{
    [Serializable]
    public class TeamList() : BusinessListBase<TeamList, Team>
    {
        // Example of an additional property

        [Fetch]
        private void Fetch([Inject] ITeamDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            Fetch(name: null, dal, childPortalFactory);
        }

        [Fetch]
        private void Fetch(string? name, [Inject] ITeamDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<Team>();
                List<TeamDTO> list = name == null ? dal.Fetch() : dal.Fetch(name);
                foreach (var item in list)
                    Add(portal.FetchChild(item));
            }
        }

        [Fetch]
        private void Fetch(TeamListQueryPageObjectCriteria criteria, [Inject] ITeamDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<Team>();
                if (criteria.TeamListQueryPageObject == null) return;
                var teamListWithTotalCountModel = dal.FetchPaged(criteria.TeamListQueryPageObject);

                foreach (var item in teamListWithTotalCountModel.TeamList)
                    Add(portal.FetchChild(item));
            }
        }

        [Fetch]
        private void Fetch(string jsonData, string emptyElement, [Inject] ITeamDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {

            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<Team>();
                // Deserialize the JSON data
                var myData = JsonSerializer.Deserialize<TeamListQueryPageObject>(jsonData);
                if (myData == null) return;
                var teamListWithTotalCountModel = dal.FetchPaged(myData);

                foreach (var item in teamListWithTotalCountModel.TeamList)
                    Add(portal.FetchChild(item));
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

