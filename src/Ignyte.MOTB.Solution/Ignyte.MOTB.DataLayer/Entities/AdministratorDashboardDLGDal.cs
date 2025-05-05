using Ignyte.MOTB.DataAccess.AdministratorDashboards;
using Microsoft.Extensions.Logging;

namespace Ignyte.MOTB.DataLayer.Entities
{
    public class AdministratorDashboardDLGDal : IAdministratorDashboardDal
    {
        private ILogger<AdministratorDashboardDLGDal> _logger;

        /// <summary>
        /// Async fetch of all elements
        /// </summary>
        /// <returns></returns>
        public async Task<List<AdministratorDashboardDTO>> FetchAsync()
        {
            var dbAdministratorDashboards = await USPAdministratorDashboard.GetAdministratorDashboardDataAsync();
            var result = from dbAdministratorDashboard in dbAdministratorDashboards
                         select CreateDTOForFetch(dbAdministratorDashboard);
            return result.ToList();
        }

        /// <summary>
        /// Fetch of all elements
        /// </summary>
        /// <returns></returns>
        public List<AdministratorDashboardDTO> Fetch()
        {
            var dbAdministratorDashboards = USPAdministratorDashboard.GetAdministratorDashboardData();
            var result = from dbAdministratorDashboard in dbAdministratorDashboards
                         select CreateDTOForFetch(dbAdministratorDashboard);
            return result.ToList();
        }

        /// <summary>
        /// Create DTO as separate method
        /// </summary>
        /// <param name="administratorDashboard"></param>
        /// <returns></returns>
        private static AdministratorDashboardDTO CreateDTOForFetch(USPAdministratorDashboard administratorDashboard)
        {
            return new AdministratorDashboardDTO()
            {
                ActiveUsers = administratorDashboard.ActiveUsers,
                OnlineUsers = administratorDashboard.OnlineUsers,
                PublicGroupCount = administratorDashboard.PublicGroupCount,
                PrivateGroupCount = administratorDashboard.PrivateGroupCount,
                GroupsPayingFor = administratorDashboard.GroupsPayingFor,
                TotalPrices = administratorDashboard.TotalPrices,
                MonthlyRevenue = administratorDashboard.MonthlyRevenue,
                YearlyRevenue = administratorDashboard.YearlyRevenue,
                TotalRevenue = administratorDashboard.TotalRevenue
            };
        }
    }
}


