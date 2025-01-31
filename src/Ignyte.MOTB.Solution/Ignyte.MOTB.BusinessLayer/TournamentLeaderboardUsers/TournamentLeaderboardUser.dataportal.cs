using Csla;
using Ignyte.MOTB.DataAccess.TournamentLeaderboardUsers;

namespace Ignyte.MOTB.BusinessLayer.TournamentLeaderboardUsers
{
    public partial class TournamentLeaderboardUser
    {
        protected override void AddBusinessRules()
        {
            base.AddBusinessRules();
        }

        [FetchChild]
        private void Fetch(TournamentLeaderboardUserDTO data)
        {
            TIdentityUserId = data.TIdentityUserId;
            Username = data.Username;
            TotalPoints = data.TotalPoints;
            TournamentKey = data.TournamentKey;
        }

    }
}
