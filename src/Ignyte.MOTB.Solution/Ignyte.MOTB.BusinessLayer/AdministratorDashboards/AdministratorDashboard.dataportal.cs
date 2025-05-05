using Csla;
using Ignyte.MOTB.DataAccess.AdministratorDashboards;

namespace Ignyte.MOTB.BusinessLayer.AdministratorDashboards
{
    public partial class AdministratorDashboard
    {
        [FetchChild]
        private void FetchChild
            (AdministratorDashboardDTO data)
        {
            ActiveUsers = data.ActiveUsers ?? -1;
            OnlineUsers = data.OnlineUsers ?? -1;
            PublicGroupCount = data.PublicGroupCount ?? -1;
            PrivateGroupCount = data.PrivateGroupCount ?? -1;
            GroupsPayingFor = data.GroupsPayingFor ?? -1;
            TotalPrices = data.TotalPrices ?? -1;
            MonthlyRevenue = data.MonthlyRevenue ?? -1;
            YearlyRevenue = data.YearlyRevenue ?? -1;
            TotalRevenue = data.TotalRevenue ?? -1;
        }
    }
}

