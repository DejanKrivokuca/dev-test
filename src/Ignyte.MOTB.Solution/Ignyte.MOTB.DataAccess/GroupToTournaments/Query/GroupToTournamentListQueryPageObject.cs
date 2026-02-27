using Microsoft.AspNetCore.Components.QuickGrid;

namespace Ignyte.MOTB.DataAccess.GroupToTournaments.Query
{
    [Serializable]
    public class GroupToTournamentListQueryPageObject
    {
        public int? Take { get; set; } = 10;
        public int Skip { get; set; } = 0;
        public string SortBy { get; set; } = "DateCreated";
        public SortDirection SortDirection { get; set; } = SortDirection.Ascending;
        public string GroupNameSearchTerm { get; set; } = "";

        public string TournamentNameSearchTerm { get; set; } = "";

        public Guid? GameTypeKeySearchTerm { get; set; } = Guid.Empty;

        public bool? GroupIsOfficialSearchTerm { get; set; } = null;
        public bool? GroupIsSystemSearchTerm { get; set; } = null;
        public Guid? TournamentKeySearchTerm { get; set; } = Guid.Empty;
        public Guid? GroupKeySearchTerm { get; set; } = Guid.Empty;
        public Guid? CurrentUserIdSearchTerm { get; set; } = Guid.Empty;

        public bool? TournamentIsNotFinishedSearchTerm { get; set; } = null;
        public bool? TournamentIsNotStartedSearchTerm { get; set; } = null;
        public bool? EntryInputActiveSearchTerm { get; set; } = null;

        public bool? TournamentIsPublishedSearchTerm { get; set; } = true;
    }
}
