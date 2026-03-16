using Microsoft.AspNetCore.Components.QuickGrid;

namespace Ignyte.MOTB.DataAccess.LogViewer.Query
{
    [Serializable]
    public class LogListQueryPageObject
    {
        public int? Take { get; set; } = 10;
        public int Skip { get; set; } = 0;
        public string SortBy { get; set; } = "TimeStamp";
        public SortDirection SortDirection { get; set; } = SortDirection.Descending;
        public string MessageSearchTerm { get; set; } = string.Empty;
        public string LevelSearchTerm { get; set; } = string.Empty;
        public string UserIdSearchTerm { get; set; } = string.Empty;
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }
}
