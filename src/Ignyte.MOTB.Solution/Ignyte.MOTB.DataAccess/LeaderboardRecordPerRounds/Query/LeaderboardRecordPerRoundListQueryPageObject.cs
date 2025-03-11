using Microsoft.AspNetCore.Components.QuickGrid;

namespace Ignyte.MOTB.DataAccess.LeaderboardRecordPerRounds.Query
{
    [Serializable]
    public class LeaderboardRecordPerRoundListQueryPageObject
    {
        public int? Take { get; set; } = 1;
        public int Skip { get; set; } = 10;
        public string SortBy { get; set; } = "Points";
        public SortDirection SortDirection { get; set; } = SortDirection.Descending;
        public Guid? TLeaderboardRecordKeySearchTerm { get; set; } = Guid.Empty;

    }
}