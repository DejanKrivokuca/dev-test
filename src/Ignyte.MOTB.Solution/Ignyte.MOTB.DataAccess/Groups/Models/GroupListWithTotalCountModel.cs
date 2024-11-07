using Ignyte.MOTB.DataAccess.SharedModels;

namespace Ignyte.MOTB.DataAccess.Groups.Models;

public class GroupListWithTotalCountModel : IModel
{
    public int TotalCount { get; set; } = 0;

    public List<GroupDTO> GroupList { get; set; } = [];
}
