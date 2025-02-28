using Microsoft.AspNetCore.Components.QuickGrid;

namespace Ignyte.MOTB.DataAccess.Users.Query
{
    [Serializable]
    public class UserListQueryPageObject
    {
        public int? Take { get; set; } = 1;
        public int Skip { get; set; } = 10;
        public string SortBy { get; set; } = "Username";
        public SortDirection SortDirection { get; set; } = SortDirection.Ascending;
        public string UsernameSearchTerm { get; set; } = "";
        public string EmailSearchTerm { get; set; } = "";
        public string FirstNameSearchTerm { get; set; } = "";
        public string LastNameSearchTerm { get; set; } = "";
        public string FakeUserSearchTerm { get; set; } = "All";
    }
}
