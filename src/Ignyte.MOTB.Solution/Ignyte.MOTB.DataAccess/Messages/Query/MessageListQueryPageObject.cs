using Microsoft.AspNetCore.Components.QuickGrid;

namespace Ignyte.MOTB.DataAccess.Messages.Query
{
    [Serializable]
    public class MessageListQueryPageObject
    {
        public int? Take { get; set; } = 10;
        public int Skip { get; set; } = 0;
        public string SortBy { get; set; } = "Message";
        public SortDirection SortDirection { get; set; } = SortDirection.Ascending;
        public string MessageSearchTerm { get; set; } = "";
        public string GroupNameSearchTerm { get; set; } = "";
        public string DateCreatedSearchTerm { get; set; } = "";
        //public bool IsPublicSearchTerm { get; set; }
        //public string IsPublicSearchTerm { get; set; } = "All";
        public Guid MessageBoardKey { get; set; } = Guid.Empty;

        public bool OnePageOnlyWithOffset { get; set; } = false;
    }
}
