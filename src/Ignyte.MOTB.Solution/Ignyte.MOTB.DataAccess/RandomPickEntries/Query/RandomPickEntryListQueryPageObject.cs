using Microsoft.AspNetCore.Components.QuickGrid;

namespace Ignyte.MOTB.DataAccess.RandomPickEntries.Query
{
    [Serializable]
    public class RandomPickEntryListQueryPageObject
    {
        public int? Take { get; set; } = 10;
        public int Skip { get; set; } = 0;
        public string SortBy { get; set; } = "Key";
        public SortDirection SortDirection { get; set; } = SortDirection.Ascending;
    }
}

