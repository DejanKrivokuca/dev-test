using System.Text.Json;
using Csla;
using Ignyte.MOTB.BusinessLayer.Criterias;
using Ignyte.MOTB.DataAccess.Users;
using Ignyte.MOTB.DataAccess.Users.Query;

namespace Ignyte.MOTB.BusinessLayer.Users
{

    [Serializable]
    public class UserList : BusinessListBase<UserList, User>
    {

        [Fetch]
        private void Fetch(string? username, [Inject] IUserDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<User>();
                List<UserDTO> list;
                
                if(username != null)
                {
                    list = dal.FetchList(username);
                }
                else
                {
                    list = dal.FetchList();
                }

                foreach (var item in list)
                {
                    Add(portal.FetchChild(item));
                }
            }
        }

        [Fetch]
        private void Fetch(Guid groupId, [Inject] IUserDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<User>();
                List<UserDTO> list = dal.FetchGroupMembers(groupId);
                foreach (var item in list)
                    Add(portal.FetchChild(item));
            }
        }

        [Fetch]
        private void Fetch(UserListQueryPageObjectCriteria criteria, [Inject] IUserDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<User>();
                if (criteria.UserListQueryPageObject != null)
                {
                    var userListWithTotalCountModel = dal.FetchPaged(criteria.UserListQueryPageObject);

                    foreach (var item in userListWithTotalCountModel.UserList)
                    {
                        Add(portal.FetchChild(item));
                    }
                }
            }
        }

        [Fetch]
        private void Fetch(string jsonData, string emptyElement, [Inject] IUserDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {

            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<User>();
                // Deserialize the JSON data
                var myData = JsonSerializer.Deserialize<UserListQueryPageObject>(jsonData);
                if (myData != null)
                {
                    var userListWithTotalCountModel = dal.FetchPaged(myData);

                    foreach (var item in userListWithTotalCountModel.UserList)
                    {
                        Add(portal.FetchChild(item));
                    }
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
