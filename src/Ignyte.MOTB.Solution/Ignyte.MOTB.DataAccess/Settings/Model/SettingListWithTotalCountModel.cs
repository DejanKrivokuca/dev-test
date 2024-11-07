using Ignyte.MOTB.DataAccess.SharedModels;

namespace Ignyte.MOTB.DataAccess.Settings.Model;

public class SettingListWithTotalCountModel : IModel
{
    public int TotalCount { get; set; } = 0;

    public List<SettingDTO> SettingList { get; set; } = [];


}
