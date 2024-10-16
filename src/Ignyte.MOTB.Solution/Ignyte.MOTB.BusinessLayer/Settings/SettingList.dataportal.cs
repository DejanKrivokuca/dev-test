using System.Diagnostics;
using System.Text.Json;
using Csla;
using Ignyte.MOTB.BusinessLayer.Criterias;
using Ignyte.MOTB.DataAccess.Settings;
using Ignyte.MOTB.DataAccess.Settings.Query;

namespace Ignyte.MOTB.BusinessLayer.Settings
{
    [Serializable]
    public class SettingList() : BusinessListBase<SettingList, Setting>
    {
        // Example of an additional property

        [Fetch]
        private void Fetch([Inject] ISettingDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            Fetch(name: null, dal, childPortalFactory);
        }

        [Fetch]
        private void Fetch(string? name, [Inject] ISettingDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<Setting>();
                List<SettingDTO> list = name == null ? dal.Fetch() : dal.Fetch(name);
                foreach (var item in list)
                    Add(portal.FetchChild(item));
            }
        }

        [Fetch]
        private void Fetch(SettingListQueryPageObjectCriteria criteria, [Inject] ISettingDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<Setting>();
                if (criteria.SettingListQueryPageObject == null) return;
                var settingListWithTotalCountModel = dal.FetchPaged(criteria.SettingListQueryPageObject);

                foreach (var item in settingListWithTotalCountModel.SettingList)
                    Add(portal.FetchChild(item));
            }
        }

        [Fetch]
        private void Fetch(string jsonData, string emptyElement, [Inject] ISettingDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {

            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<Setting>();
                // Deserialize the JSON data
                var myData = JsonSerializer.Deserialize<SettingListQueryPageObject>(jsonData);
                if (myData == null) return;
                var settingListWithTotalCountModel = dal.FetchPaged(myData);

                foreach (var item in settingListWithTotalCountModel.SettingList)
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
