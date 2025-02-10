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
        public DateOnly? FromDateTimeEntered { get; set; }
        public DateOnly? ToDateTimeEntered { get; set; }
        public DateOnly? FromDateTimeUpdated { get; set; }
        public DateOnly? ToDateTimeUpdated { get; set; }
        public string NameOrUsername { get; set; } = "";
        public bool UseNameOrUsername { get; set; } = false;
        public string NameOrTournamentName { get; set; } = "";
        public bool UseNameOrTournamentName { get; set; } = false;
    }
}

