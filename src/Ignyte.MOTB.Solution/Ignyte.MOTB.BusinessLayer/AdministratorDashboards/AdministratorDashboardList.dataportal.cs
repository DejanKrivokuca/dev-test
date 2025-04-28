using Csla;
using Ignyte.MOTB.DataAccess.AdministratorDashboards;

namespace Ignyte.MOTB.BusinessLayer.AdministratorDashboards
{
    [Serializable]
    public class AdministratorDashboardList() : BusinessListBase<AdministratorDashboardList, AdministratorDashboard>
    {
        // Example of an additional property

        [Fetch]
        private void Fetch([Inject] IAdministratorDashboardDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<AdministratorDashboard>();
                List<AdministratorDashboardDTO> list = dal.Fetch();
                foreach (var item in list)
                    Add(portal.FetchChild(item));
            }
        }
    }
}

