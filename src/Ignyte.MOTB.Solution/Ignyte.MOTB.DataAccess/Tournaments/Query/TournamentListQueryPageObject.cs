using Microsoft.AspNetCore.Components.QuickGrid;

namespace Ignyte.MOTB.DataAccess.Tournaments.Query
{
    [Serializable]
    public class TournamentListQueryPageObject
    {
        public int? Take { get; set; } = 10;
        public int Skip { get; set; } = 0;
        public string SortBy { get; set; } = "Name";
        public SortDirection SortDirection { get; set; } = SortDirection.Ascending;
        public string NameSearchTerm { get; set; } = "";
        public string SportSearchTerm { get; set; } = "-1";
        public int BracketSizeSearchTerm { get; set; } = -1;
        public int YearSearchTerm { get; set; } = -1;
        /// <summary>
        /// Tournament is active (in progress) IF current date/time is between tournament start date/time and tournament end date/time
        /// </summary>
        public bool? IsActiveSearchTerm { get; set; } = null;
        public bool? IsCurrentSearchTerm { get; set; } = null;
        public bool? IsPastSearchTerm { get; set; } = null;
        /// <summary>
        /// Tournament is open for new entries IF current date/time is less than tournament start date/time
        /// </summary>
        public bool? IsOpenForNewEntriesSearchTerm { get; set; } = null;
    }
}
