using Microsoft.AspNetCore.Components.QuickGrid;

namespace Ignyte.MOTB.DataAccess.GroupUserInvites.Query
{
    [Serializable]
    public class GroupUserInviteListQueryPageObject
    {
        public int? Take { get; set; } = 1;
        public int Skip { get; set; } = 10;
        public string SortBy { get; set; } = "InvitationDate";
        public SortDirection SortDirection { get; set; } = SortDirection.Ascending;
        public Guid? GroupSearchTerm { get; set; } = Guid.Empty;

    }
}

