using System.ComponentModel.DataAnnotations;
using Csla;

using Ignyte.MOTB.BusinessLayer.Game;
using Ignyte.MOTB.BusinessLayer.Sports;
using Ignyte.MOTB.DataAccess.Leaderboards;

namespace Ignyte.MOTB.BusinessLayer.Leaderboards
{
    public partial class LeaderboardTournamentYear
    {
        [FetchChild]
        private void FetchChild(int data)
        {
            TournamentYear = data;
        }
    }
}
