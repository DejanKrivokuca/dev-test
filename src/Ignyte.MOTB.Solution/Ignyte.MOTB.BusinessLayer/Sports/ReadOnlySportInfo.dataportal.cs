using Csla;
using Ignyte.MOTB.DataAccess.Sports;

namespace Ignyte.MOTB.BusinessLayer.Sports;

public partial class ReadOnlySportInfo
{
    [FetchChild]
    private void Fetch(SportDTO data)
    {
        Key = data.Key;
        Name = data.Name;
        IsActive = data.IsActive;
    }
}
