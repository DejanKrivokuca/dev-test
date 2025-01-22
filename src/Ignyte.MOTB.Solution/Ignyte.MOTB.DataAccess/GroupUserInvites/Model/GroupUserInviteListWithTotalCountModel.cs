using Ignyte.MOTB.DataAccess.SharedModels;

namespace Ignyte.MOTB.DataAccess.GroupUserInvites.Model;

public class GroupUserInviteListWithTotalCountModel : IModel
{
    public int TotalCount { get; set; } = 0;

    public List<GroupUserInviteDTO> GroupUserInviteList { get; set; } = [];


}

