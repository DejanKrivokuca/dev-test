using Microsoft.AspNetCore.Components.QuickGrid;

namespace Ignyte.MOTB.DataAccess.FakeUsers.Query
{
    [Serializable]
    public class FakeUserListQueryPageObject
    {
        public int? Take { get; set; } = 10;
        public int Skip { get; set; } = 0;
        public string SortBy { get; set; } = "Username";
        public SortDirection SortDirection { get; set; } = SortDirection.Ascending;
        public string UsernameSearchTerm { get; set; } = "";
        public string EmailSearchTerm { get; set; } = "";
    }
}

