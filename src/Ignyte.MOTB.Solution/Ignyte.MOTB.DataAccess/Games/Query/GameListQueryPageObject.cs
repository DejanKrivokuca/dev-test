using Microsoft.AspNetCore.Components.QuickGrid;

namespace Ignyte.MOTB.DataAccess.Games.Query
{
    [Serializable]
    public class GameListQueryPageObject
    {
        public int? Take { get; set; } = 10;
        public int Skip { get; set; } = 0;
        public string SortBy { get; set; } = "Key";
        public SortDirection SortDirection { get; set; } = SortDirection.Ascending;
        public int? RoundNumberSearchTerm { get; set; }
        public int? GameNumberSearchTerm { get; set; }
        public Guid? MasterBracketKeySearchTerm { get; set; } = Guid.Empty;
        public string DescriptionSearchTerm { get; set; } = "";
    }
}

