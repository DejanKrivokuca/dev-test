using Microsoft.AspNetCore.Components.QuickGrid;

namespace Ignyte.MOTB.DataAccess.Leaderboards.Query
{
    [Serializable]
    public class LeaderboardListQueryPageObject
    {
        public int? Take { get; set; } = 10;
        public int Skip { get; set; } = 0;
        public string SortBy { get; set; } = "Points";
        public SortDirection SortDirection { get; set; } = SortDirection.Descending;

        public string EntryNameSearchTerm { get; set; } = "";
        public string TournamentNameSearchTerm { get; set; } = "";
        public string UsernameSearchTerm { get; set; } = "";
        public Guid? GameTypeSearchTerm { get; set; } = Guid.Empty;
        public Guid? SportSearchTerm { get; set; } = Guid.Empty;
        public Guid? TournamentKeySearchTerm { get; set; } = Guid.Empty;

        public int? TournamentYearSearchTerm { get; set; }

        public Guid? GroupToTournamentKey{ get; set; } = null;
    }
}