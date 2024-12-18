using Csla;
using Ignyte.MOTB.BusinessLayer.Groups;
using Ignyte.MOTB.BusinessLayer.Service;
using Ignyte.MOTB.DataAccess.Groups;
using Ignyte.MOTB.DataAccess.Groups.Query;
using Ignyte.MOTB.DataAccess.GroupToUsers;
using System.Text.Json;

namespace Ignyte.MOTB.BusinessLayer.GroupToUsers
{
    [Serializable]
    public class GroupToUserList() : BusinessListBase<GroupToUserList, GroupToUser>
    {
        [Fetch]
        private void Fetch([Inject] IGroupToUserDal dal, [Inject] IChildDataPortal<GroupToUser> portal)
        {
            Fetch(name: null, dal, portal);
        }

        [Fetch]
        private void Fetch(string? name, [Inject] IGroupToUserDal dal, [Inject] IChildDataPortal<GroupToUser> portal)
        {
            using (LoadListMode)
            {
                List<GroupToUserDTO> list = name == null ? dal.Fetch() : dal.Fetch(name);
                foreach (var item in list)
                    Add(portal.FetchChild(item));
            }
        }

        [Fetch]
        private void Fetch(Guid userId, [Inject] IGroupToUserDal dal, [Inject] IChildDataPortal<GroupToUser> portal)
        {
            using (LoadListMode)
            {
                List<GroupToUserDTO> list = dal.FetchByUserId(userId);
                foreach (var item in list)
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

        [Serializable]
        public class GroupToUserListQueryPageObjectCriteria : CriteriaBase<GroupListQueryPageObjectCriteria>
        {
            public GroupListQueryPageObject? GroupListQueryPageObject { get; private set; }

            // Parameterless constructor for serialization
            public GroupToUserListQueryPageObjectCriteria()
            { }

            public GroupToUserListQueryPageObjectCriteria(GroupListQueryPageObject groupListQueryPageObject)
            {
                GroupListQueryPageObject = groupListQueryPageObject ?? throw new ArgumentNullException(nameof(groupListQueryPageObject)); ;
            }
        }
    }
}
