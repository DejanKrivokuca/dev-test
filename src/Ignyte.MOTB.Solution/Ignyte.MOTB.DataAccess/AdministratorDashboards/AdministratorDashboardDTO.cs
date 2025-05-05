using Ignyte.MOTB.DataAccess.SharedModels;

namespace Ignyte.MOTB.DataAccess.AdministratorDashboards
{
    public class AdministratorDashboardDTO
    {
        public int? ActiveUsers { get; set; }
        public int? OnlineUsers { get; set; }
        public int? PublicGroupCount { get; set; }
        public int? PrivateGroupCount { get; set; }
        public int? GroupsPayingFor { get; set; }
        public decimal? TotalPrices { get; set; }
        public decimal? MonthlyRevenue { get; set; }
        public decimal? YearlyRevenue { get; set; }
        public decimal? TotalRevenue { get; set; }
    }
}

