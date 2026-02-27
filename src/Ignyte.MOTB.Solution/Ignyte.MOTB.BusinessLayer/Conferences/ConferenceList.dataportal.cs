using System.Text.Json;
using Csla;
using Ignyte.MOTB.BusinessLayer.Criteria;
using Ignyte.MOTB.DataAccess.Conferences;
using Ignyte.MOTB.DataAccess.Conferences.Query;

namespace Ignyte.MOTB.BusinessLayer.Conferences
{
    [Serializable]
    public class ConferenceList() : BusinessListBase<ConferenceList, Conference>
    {
        [Fetch]
        private void Fetch([Inject] IConferenceDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            Fetch(name: null, dal, childPortalFactory);
        }

        [Fetch]
        private void Fetch(string? name, [Inject] IConferenceDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<Conference>();
                List<ConferenceDTO> list = name == null ? dal.Fetch() : dal.Fetch(name);
                foreach (var item in list)
                    Add(portal.FetchChild(item));
            }
        }

        [Fetch]
        private void Fetch(ConferenceListQueryPageObjectCriteria criteria, [Inject] IConferenceDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<Conference>();
                if (criteria.ConferenceListQueryPageObject == null) return;
                var conferenceListWithTotalCountModel = dal.FetchPaged(criteria.ConferenceListQueryPageObject);
                foreach (var item in conferenceListWithTotalCountModel.ConferenceList)
                    Add(portal.FetchChild(item));
            }
        }

        [Fetch]
        private void Fetch(string jsonData, string emptyElement, [Inject] IConferenceDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<Conference>();
                var myData = JsonSerializer.Deserialize<ConferenceListQueryPageObject>(jsonData);
                if (myData == null) return;
                var conferenceListWithTotalCountModel = dal.FetchPaged(myData);
                foreach (var item in conferenceListWithTotalCountModel.ConferenceList)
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
