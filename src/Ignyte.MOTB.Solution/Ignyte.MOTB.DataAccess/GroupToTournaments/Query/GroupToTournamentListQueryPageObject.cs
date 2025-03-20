using Microsoft.AspNetCore.Components.QuickGrid;

namespace Ignyte.MOTB.DataAccess.GroupToTournaments.Query
{
    [Serializable]
    public class GroupToTournamentListQueryPageObject
    {
        public int? Take { get; set; } = 1;
        public int Skip { get; set; } = 10;
        public string SortBy { get; set; } = "Name";
        public SortDirection SortDirection { get; set; } = SortDirection.Ascending;
        public string GroupNameSearchTerm { get; set; } = "";

        public string TournamentNameSearchTerm { get; set; } = "";

        public Guid GameTypeSearchTerm { get; set; } = Guid.Empty;

        public bool? GroupIsOfficial { get; set; } = null;

        public Guid? TournamentKey { get; set; } = null;
        public Guid? CurrentUserId { get; set; } = null;

        public bool? TournamentIsNotFinished { get; set; } = null;
    }
}
