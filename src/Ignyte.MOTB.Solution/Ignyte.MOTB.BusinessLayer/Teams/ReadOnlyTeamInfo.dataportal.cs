using Csla;
using Ignyte.MOTB.DataAccess.Teams;

namespace Ignyte.MOTB.BusinessLayer.Teams;

public partial class ReadOnlyTeamInfo
{
    [FetchChild]
    private void Fetch(TeamDTO data)
    {
        Key = data.Key;
        Name = data.Name;
        ShortName = data.ShortName;
        Icon = data.Icon;
    }
}
