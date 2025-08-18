using Microsoft.AspNetCore.Components.QuickGrid;

namespace Ignyte.MOTB.DataAccess.Entries.Query
{
    [Serializable]
    public class EntryListQueryPageObject
    {
        public int? Take { get; set; } = 10;
        public int Skip { get; set; } = 0;
        public string SortBy { get; set; } = "Name";
        public SortDirection SortDirection { get; set; } = SortDirection.Ascending;
        public string NameSearchTerm { get; set; } = "";
        public string TypeSearchTerm { get; set; } = "";
        public string UsernameSearchTerm { get; set; } = "";
        public string GroupNameSearchTerm { get; set; } = "";
        public Guid? GroupKeySearchTerm { get; set; } = Guid.Empty;
        public string TournamentNameSearchTerm { get; set; } = "";
        public Guid UserIdSearchTerm { get; set; } = Guid.Empty;
        public Guid TGroupToTournamentKeySearchTerm { get; set; } = Guid.Empty;
        public DateOnly? FromDateTimeEnteredSearchTerm { get; set; }
        public DateOnly? ToDateTimeEnteredSearchTerm { get; set; }
        public DateOnly? FromDateTimeUpdatedSearchTerm { get; set; }
        public DateOnly? ToDateTimeUpdatedSearchTerm { get; set; }
        public string NameOrUsernameSearchTerm { get; set; } = "";
        public bool UseNameOrUsernameSearchTerm { get; set; } = false;
        public string NameOrTournamentNameSearchTerm { get; set; } = "";
        public bool UseNameOrTournamentNameSearchTerm { get; set; } = false;
        public bool ShowOnlyCurrentEntrySearchTerm { get; set; } = false;
        public string IsPublicSearchTerm { get; set; } = "All";
    }
}

