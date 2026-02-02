using Microsoft.AspNetCore.Components.QuickGrid;

namespace Ignyte.MOTB.DataAccess.Groups.Query
{
    [Serializable]
    public class GroupListQueryPageObject
    {
        public int? Take { get; set; } = 10;
        public int Skip { get; set; } = 0;
        public string SortBy { get; set; } = "Name";
        public SortDirection SortDirection { get; set; } = SortDirection.Ascending;
        public string NameSearchTerm { get; set; } = "";
        public string ShortNameSearchTerm { get; set; } = "";
        public string ShortNameExactSearchTerm { get; set; } = "";
        public Guid? UserIdSearchTerm { get; set; }
        //public bool IsPublicSearchTerm { get; set; }
        public string IsPublicSearchTerm { get; set; } = "All";
        public string IsOfficialSearchTerm { get; set; } = "All";
        public bool? GroupIsSystemSearchTerm { get; set; } = null;
    }
}
