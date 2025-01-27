using Csla;
using Ignyte.MOTB.DataAccess.GroupLeaderboards;

namespace Ignyte.MOTB.BusinessLayer.GroupLeaderboards
{
    public partial class ReadOnlyGroupLeaderboardInfo
    {
        [FetchChild]
        private void Fetch(GroupLeaderboardDTO data)
        {
            Key = data.Key;
            Name = data.Name;
            IsPublic = data.IsPublic;
        }
    }
}
