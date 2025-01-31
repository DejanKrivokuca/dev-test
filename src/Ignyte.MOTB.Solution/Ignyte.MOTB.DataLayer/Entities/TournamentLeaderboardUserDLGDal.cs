using Ignyte.MOTB.DataAccess.TournamentLeaderboardUsers;
using Microsoft.Extensions.Logging;

namespace Ignyte.MOTB.DataLayer.Entities
{
    public class TournamentLeaderboardUserDLGDal : ITournamentLeaderboardUserDal
    {
        private ILogger<TournamentLeaderboardUserDLGDal> _logger;

        public TournamentLeaderboardUserDLGDal(ILogger<TournamentLeaderboardUserDLGDal> logger)
        {
            _logger = logger;
        }

        public List<TournamentLeaderboardUserDTO> FetchTopTenUsers(Guid tournamentId)
        {
            var result = TTournament.TournamentLeaderbordUserStatistic(tournamentId);

            return result;
        }
    }
}
