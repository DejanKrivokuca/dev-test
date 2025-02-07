using Ignyte.MOTB.DataAccess.SharedModels;

namespace Ignyte.MOTB.DataAccess.FakeUsers.Model;

public class FakeUserListWithTotalCountModel : IModel
{
    public int TotalCount { get; set; } = 0;

    public List<FakeUserDTO> FakeUserList { get; set; } = [];


}

