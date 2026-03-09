using Microsoft.AspNetCore.Components.QuickGrid;

namespace Ignyte.MOTB.DataAccess.Conferences.Query
{
    [Serializable]
    public class ConferenceListQueryPageObject
    {
        public int? Take { get; set; } = 10;
        public int Skip { get; set; } = 0;
        public string SortBy { get; set; } = "Name";
        public SortDirection SortDirection { get; set; } = SortDirection.Ascending;
        public string NameSearchTerm { get; set; } = "";
        public string DataCollectorIdSearchTerm { get; set; } = "";
    }
}
