using Microsoft.AspNetCore.Components.QuickGrid;

namespace Ignyte.MOTB.DataAccess.Groups.Query
{
    [Serializable]
    public class GroupListQueryPageObject
    {
        public static class OfficialFilter
        {
            public const string All = "All";
            public const string Official = "Official";
            public const string NonOfficial = "NonOfficial";
        }

        public int? Take { get; set; } = 10;
        public int Skip { get; set; } = 0;
        public string SortBy { get; set; } = "Name";
        public SortDirection SortDirection { get; set; } = SortDirection.Ascending;
        public string NameSearchTerm { get; set; } = "";
        public string ShortNameSearchTerm { get; set; } = "";
        public string ShortNameExactSearchTerm { get; set; } = "";
        public string NameExactSearchTerm { get; set; } = "";
        public Guid? UserIdSearchTerm { get; set; }
        //public bool IsPublicSearchTerm { get; set; }
        public string IsPublicSearchTerm { get; set; } = "All";
        public string IsOfficialSearchTerm { get; set; } = OfficialFilter.All;
        public bool? GroupIsSystemSearchTerm { get; set; } = null;
    }
}
