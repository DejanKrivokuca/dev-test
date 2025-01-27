using Csla;
using Ignyte.MOTB.BusinessLayer.Rules;
using Ignyte.MOTB.DataAccess.GroupLeaderboards;

namespace Ignyte.MOTB.BusinessLayer.GroupLeaderboards
{
    public partial class GroupLeaderboard
    {
        protected override void AddBusinessRules()
        {
            base.AddBusinessRules();
        }

        [Create]
        private void Create()
        {
            Key = Guid.Empty;
            base.Child_Create();
        }

        [FetchChild]
        private void Fetch(GroupLeaderboardDTO data)
        {
            Key = data.Key;
            Name = data.Name;
            IsPublic = data.IsPublic;
            Players = data.Players;
            AvgPoints = data.AvgPoints;
        }

    }
}
