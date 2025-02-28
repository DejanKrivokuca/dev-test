using System.Diagnostics;
using System.Text.Json;
using Csla;
using Ignyte.MOTB.BusinessLayer.Criteria;
using Ignyte.MOTB.DataAccess.FakeUsers;
using Ignyte.MOTB.DataAccess.FakeUsers.Query;

namespace Ignyte.MOTB.BusinessLayer.FakeUsers
{
    [Serializable]
    public class FakeUserList() : BusinessListBase<FakeUserList, FakeUser>
    {
        // Example of an additional property

        [Fetch]
        private void Fetch([Inject] IFakeUserDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            Fetch(name: null, dal, childPortalFactory);
        }

        [Fetch]
        private void Fetch(string? name, [Inject] IFakeUserDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<FakeUser>();
                List<FakeUserDTO> list = name == null ? dal.Fetch() : dal.Fetch(name);
                foreach (var item in list)
                    Add(portal.FetchChild(item));
            }
        }

        [Fetch]
        private void Fetch(FakeUserListQueryPageObjectCriteria criteria, [Inject] IFakeUserDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<FakeUser>();
                if (criteria.FakeUserListQueryPageObject == null) return;
                var fakeUserListWithTotalCountModel = dal.FetchPaged(criteria.FakeUserListQueryPageObject);

                foreach (var item in fakeUserListWithTotalCountModel.FakeUserList)
                    Add(portal.FetchChild(item));
            }
        }

        [Fetch]
        private void Fetch(string jsonData, string emptyElement, [Inject] IFakeUserDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {

            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<FakeUser>();
                // Deserialize the JSON data
                var myData = JsonSerializer.Deserialize<FakeUserListQueryPageObject>(jsonData);
                if (myData == null) return;
                var fakeUserListWithTotalCountModel = dal.FetchPaged(myData);

                foreach (var item in fakeUserListWithTotalCountModel.FakeUserList)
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

