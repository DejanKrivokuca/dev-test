using Microsoft.AspNetCore.Components.QuickGrid;

namespace Ignyte.MOTB.DataAccess.Groups.Query
{
    [Serializable]
    public class GroupListQueryPageObject
    {
        public int? Take { get; set; } = 1;
        public int Skip { get; set; } = 10;
        public string SortBy { get; set; } = "Name";
        public SortDirection SortDirection { get; set; } = SortDirection.Ascending;
        public string NameSearchTerm { get; set; } = "";
        public string ShortNameSearchTerm { get; set; } = "";
        //public bool IsPublicSearchTerm { get; set; }
        public string IsPublicSearchTerm { get; set; } = "All";


    }
}
