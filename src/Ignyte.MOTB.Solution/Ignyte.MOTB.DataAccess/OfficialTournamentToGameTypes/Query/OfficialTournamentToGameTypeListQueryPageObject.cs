using Microsoft.AspNetCore.Components.QuickGrid;

namespace Ignyte.MOTB.DataAccess.OfficialTournamentToGameTypes.Query
{
    [Serializable]
    public class OfficialTournamentToGameTypeListQueryPageObject
    {
        public int? Take { get; set; } = 1;
        public int Skip { get; set; } = 10;
        public string SortBy { get; set; } = "Seed";
        public SortDirection SortDirection { get; set; } = SortDirection.Ascending;
        public string ConferenceSearchTerm { get; set; } = "";
    }
}

