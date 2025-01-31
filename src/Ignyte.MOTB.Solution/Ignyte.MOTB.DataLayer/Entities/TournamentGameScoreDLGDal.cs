using Ignyte.MOTB.DataAccess.TournamentGameScores;
using Microsoft.Extensions.Logging;

namespace Ignyte.MOTB.DataLayer.Entities
{
    public class TournamentGameScoreDLGDal : ITournamentGameScoreDal
    {
        private ILogger<TournamentGameScoreDLGDal> _logger;

        public TournamentGameScoreDLGDal(ILogger<TournamentGameScoreDLGDal> logger)
        {
            _logger = logger;
        }

        public List<TournamentGameScoreDTO> FetchTournamentGameScores(Guid tournamentId)
        {
            var result = TTournament.TournamentGameScoreStatistic(tournamentId);

            return result;
        }
    }
}
