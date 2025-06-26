using Microsoft.AspNetCore.Components.QuickGrid;

namespace Ignyte.MOTB.DataAccess.Banners.Query
{
    [Serializable]
    public class BannerListQueryPageObject
    {
        public int? Take { get; set; } = 10;
        public int Skip { get; set; } = 0;
        public string SortBy { get; set; } = "Title";
        public SortDirection SortDirection { get; set; } = SortDirection.Ascending;
        public string TitleSearchTerm { get; set; } = "";
        public string DescriptionSearchTerm { get; set; } = "";
        public bool? IsActiveSearchTerm { get; set; } = null ;
    }
}

