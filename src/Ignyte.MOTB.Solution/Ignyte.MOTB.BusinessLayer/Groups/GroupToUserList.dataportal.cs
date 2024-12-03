using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml.Linq;
using Csla;
using Ignyte.MOTB.DataAccess;
using Ignyte.MOTB.DataAccess.Groups;
using Ignyte.MOTB.DataAccess.Groups.Models;
using Ignyte.MOTB.DataAccess.Groups.Query;

namespace Ignyte.MOTB.BusinessLayer.Groups
{
    [Serializable]
    public class GroupToUserList() : BusinessListBase<GroupList, Group>
    {

        // Example of an additional property
        public int TotalCount { get; set; }


        [Fetch]
        private void Fetch([Inject] IGroupDal dal, [Inject] IChildDataPortal<Group> portal)
        {
            Fetch(name: null, dal, portal);
        }

        [Fetch]
        private void Fetch(string? name, [Inject] IGroupDal dal, [Inject] IChildDataPortal<Group> portal)
        {
            using (LoadListMode)
            {
                List<GroupDTO> list = name == null ? dal.Fetch() : dal.Fetch(name);
                foreach (var item in list)
                    Add(portal.FetchChild(item));
            }
        }

        [Fetch]
        private void Fetch(Guid userId, [Inject] IGroupDal dal, [Inject] IChildDataPortal<Group> portal)
        {
            using (LoadListMode)
            {
                List<GroupDTO> list = dal.FetchByUserId(userId);
                foreach (var item in list)
                    Add(portal.FetchChild(item));
            }
        }

        [Fetch]
        private void Fetch(GroupListQueryPageObjectCriteria criteria, [Inject] IGroupDal dal, [Inject] IChildDataPortal<Group> portal)
        {
            AddRange(new List<Group>());

            using (LoadListMode)
            {
                if (criteria.GroupListQueryPageObject == null) return;
                var groupListWithTotalCountModel = dal.FetchPaged(criteria.GroupListQueryPageObject);
                TotalCount = groupListWithTotalCountModel.TotalCount;

                foreach (var item in groupListWithTotalCountModel.GroupList)
                    Add(portal.FetchChild(item));
            }
        }

        [Fetch]
        private void Fetch(string jsonData, string emptyElement, [Inject] IGroupDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {

            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<Group>();
                // Deserialize the JSON data
                var myData = JsonSerializer.Deserialize<GroupListQueryPageObject>(jsonData);
                if (myData == null) return;
                var groupListWithTotalCountModel = dal.FetchPaged(myData);

                foreach (var item in groupListWithTotalCountModel.GroupList)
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

        [Fetch]
        private async Task Fetch(Guid groupId, [Inject] IGroupDal dal)
        {
            var result = await dal.InsertGroupToUserAsync(groupId);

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
