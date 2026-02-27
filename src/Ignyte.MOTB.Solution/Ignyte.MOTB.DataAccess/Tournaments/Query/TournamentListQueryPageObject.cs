using Microsoft.AspNetCore.Components.QuickGrid;

namespace Ignyte.MOTB.DataAccess.Tournaments.Query
{
    [Serializable]
    public class TournamentListQueryPageObject
    {
        public int? Take { get; set; } = int.MaxValue;
        public int Skip { get; set; } = 0;
        public string SortBy { get; set; } = "Name";
        public SortDirection SortDirection { get; set; } = SortDirection.Ascending;
        public string NameSearchTerm { get; set; } = "";
        public string SportSearchTerm { get; set; } = "-1";
        public int BracketSizeSearchTerm { get; set; } = -1;
        /// <summary>
        /// Search term for tournament year (based on tournament start date).
        /// </summary>
        public int YearSearchTerm { get; set; } = -1;
        /// <summary>
        /// Tournament is active (in progress)        
        /// IF current date/time is greater than tournament start date/time
        /// AND (tournament end date/time is greater than current date/time OR end date is NULL).
        /// SQL: now > DateTimeStart AND (DateTimeEnd > now OR DateTimeEnd IS NULL)
        /// </summary>
        public bool? IsActiveSearchTerm { get; set; } = null;
        /// <summary>
        /// Tournament is current (not yet ended)        
        /// IF tournament end date/time is greater than or equal to
        /// current date/time OR end date is NULL.
        /// SQL: DateTimeEnd >= now OR DateTimeEnd IS NULL
        /// </summary>
        public bool? IsCurrentSearchTerm { get; set; } = null;
        /// <summary>
        /// Tournament is past (finished)         
        /// IF current date/time is greater than tournament end date/time
        /// AND end date is NOT NULL.
        /// SQL: now > DateTimeEnd AND DateTimeEnd IS NOT NULL
        /// </summary>
        public bool? IsPastSearchTerm { get; set; } = null;
        /// <summary>
        /// Tournament has not started yet IF current date/time is less than tournament start date/time.
        /// SQL: now &lt; DateTimeStart
        /// </summary>
        public bool? IsNotStartedSearchTerm { get; set; } = null;
        /// <summary>
        /// Tournament entry period is currently open IF current date/time is between entry start and entry end dates.
        /// Note: This uses Entry dates, NOT tournament start/end dates.
        /// SQL: EntryStartDateTime &lt;= now AND EntryEndDateTime >= now
        /// </summary>
        public bool? IsOpenForNewEntriesSearchTerm { get; set; } = null;
        /// <summary>
        /// Filter by published status. Default true = only published tournaments.
        /// Set to null to show all (admin).
        /// </summary>
        public bool? IsPublishedSearchTerm { get; set; } = true;
    }
}
