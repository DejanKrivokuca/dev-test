using Microsoft.AspNetCore.Components.QuickGrid;

namespace Ignyte.MOTB.DataAccess.AdministratorDashboards.Query
{
    [Serializable]
    public class AdministratorDashboardListQueryPageObject
    {
        public int? Take { get; set; } = 1;
        public int Skip { get; set; } = 10;
        public string SortBy { get; set; } = "Name";
        public SortDirection SortDirection { get; set; } = SortDirection.Ascending;
        public string NameSearchTerm { get; set; } = "";
    }
}

