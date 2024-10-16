using Csla;
using Ignyte.MOTB.DataAccess.Settings;

namespace Ignyte.MOTB.BusinessLayer.Settings;

public partial class ReadOnlySettingInfo
{
    [FetchChild]
    private void Fetch(SettingDTO data)
    {
        Key = data.Key;
        Name = data.Name;
        Value = data.Value;
        Description = data.Description;
    }
}