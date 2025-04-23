using Microsoft.AspNetCore.Components.QuickGrid;

namespace Ignyte.MOTB.DataAccess.StripePlans.Query
{
    [Serializable]
    public class StripePlanListQueryPageObject
    {
        public int? Take { get; set; } = 10;
        public int Skip { get; set; } = 0;
        public string SortBy { get; set; } = "StripeKey";
        public SortDirection SortDirection { get; set; } = SortDirection.Ascending;
        public string NameSearchTerm { get; set; } = "";
        public string ValueSearchTerm { get; set; } = "";
        public string DescriptionSearchTerm { get; set; } = "";


    }
}

