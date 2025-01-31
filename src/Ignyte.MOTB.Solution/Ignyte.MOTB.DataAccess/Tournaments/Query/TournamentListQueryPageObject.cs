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
        public string SportSearchTerm { get; set; } = "";
        public int BracketSizeSearchTerm { get; set; }
        public bool? IsActive { get; set; }  = null;
    }
}
