using System.Diagnostics;
using System.Text.Json;
using Csla;
using Ignyte.MOTB.BusinessLayer.Criteria;
using Ignyte.MOTB.DataAccess.GroupUserInvites;
using Ignyte.MOTB.DataAccess.GroupUserInvites.Query;

namespace Ignyte.MOTB.BusinessLayer.GroupUserInvites
{
    [Serializable]
    public class GroupUserInviteList() : BusinessListBase<GroupUserInviteList, GroupUserInvite>
    {
        // Example of an additional property

        [Fetch]
        private void Fetch([Inject] IGroupUserInviteDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            Fetch(name: null, dal, childPortalFactory);
        }

        [Fetch]
        private void Fetch(string? name, [Inject] IGroupUserInviteDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<GroupUserInvite>();
                List<GroupUserInviteDTO> list = name == null ? dal.Fetch() : dal.Fetch(name);
                foreach (var item in list)
                    Add(portal.FetchChild(item));
            }
        }

        [Fetch]
        private void Fetch(GroupUserInviteListQueryPageObjectCriteria criteria, [Inject] IGroupUserInviteDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<GroupUserInvite>();
                if (criteria.GroupUserInviteListQueryPageObject == null) return;
                var groupUserInviteListWithTotalCountModel = dal.FetchPaged(criteria.GroupUserInviteListQueryPageObject);

                foreach (var item in groupUserInviteListWithTotalCountModel.GroupUserInviteList)
                    Add(portal.FetchChild(item));
            }
        }

        [Fetch]
        private void Fetch(string jsonData, string emptyElement, [Inject] IGroupUserInviteDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {

            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<GroupUserInvite>();
                // Deserialize the JSON data
                var myData = JsonSerializer.Deserialize<GroupUserInviteListQueryPageObject>(jsonData);
                if (myData == null) return;
                var groupUserInviteListWithTotalCountModel = dal.FetchPaged(myData);

                foreach (var item in groupUserInviteListWithTotalCountModel.GroupUserInviteList)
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

