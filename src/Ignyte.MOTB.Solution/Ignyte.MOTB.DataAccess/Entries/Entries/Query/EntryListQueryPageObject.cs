using Microsoft.AspNetCore.Components.QuickGrid;

namespace Ignyte.MOTB.DataAccess.Entries.Query
{
    [Serializable]
    public class EntryListQueryPageObject
    {
        public int? Take { get; set; } = 1;
        public int Skip { get; set; } = 10;
        public string SortBy { get; set; } = "Name";
        public SortDirection SortDirection { get; set; } = SortDirection.Ascending;
        public string NameSearchTerm { get; set; } = "";
        public string TypeSearchTerm { get; set; } = "";
        public Guid UserIdSearchTerm { get; set; } = Guid.Empty;
    }
}

