using System.Diagnostics;
using System.Text.Json;
using Csla;
using Ignyte.MOTB.BusinessLayer.Criteria;
using Ignyte.MOTB.DataAccess.GroupToTournamentViews;
using Ignyte.MOTB.DataAccess.GroupToTournamentViews.Query;

namespace Ignyte.MOTB.BusinessLayer.GroupToTournamentViews
{
    [Serializable]
    public class GroupToTournamentViewList() : BusinessListBase<GroupToTournamentViewList, GroupToTournamentView>
    {
        // Example of an additional property

        [Fetch]
        private void Fetch([Inject] IGroupToTournamentViewDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            Fetch(name: null, dal, childPortalFactory);
        }

        [Fetch]
        private void Fetch(string? name, [Inject] IGroupToTournamentViewDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<GroupToTournamentView>();
                List<GroupToTournamentViewDTO> list = name == null ? dal.Fetch() : dal.Fetch(name);
                foreach (var item in list)
                    Add(portal.FetchChild(item));
            }
        }

        [Fetch]
        private void Fetch(GroupToTournamentViewListQueryPageObjectCriteria criteria, [Inject] IGroupToTournamentViewDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<GroupToTournamentView>();
                if (criteria.GroupToTournamentViewListQueryPageObject == null) return;
                var groupToTournamentViewListWithTotalCountModel = dal.FetchPaged(criteria.GroupToTournamentViewListQueryPageObject);

                foreach (var item in groupToTournamentViewListWithTotalCountModel.GroupToTournamentViewList)
                    Add(portal.FetchChild(item));
            }
        }

        [Fetch]
        private void Fetch(string jsonData, string emptyElement, [Inject] IGroupToTournamentViewDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {

            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<GroupToTournamentView>();
                // Deserialize the JSON data
                var myData = JsonSerializer.Deserialize<GroupToTournamentViewListQueryPageObject>(jsonData);
                if (myData == null) return;
                var groupToTournamentViewListWithTotalCountModel = dal.FetchPaged(myData);

                foreach (var item in groupToTournamentViewListWithTotalCountModel.GroupToTournamentViewList)
                    Add(portal.FetchChild(item));
            }
        }
    }
}

