using Csla;
using Ignyte.MOTB.DataAccess.TournamentGameScores;

namespace Ignyte.MOTB.BusinessLayer.TournamentGameScores
{
    [Serializable]
    public class TournamentGameScoreList() : BusinessListBase<TournamentGameScoreList, TournamentGameScore>
    {
        [Fetch]
        private void Fetch(Guid tournamentId, [Inject] ITournamentGameScoreDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {

            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<TournamentGameScore>();
                var tournamentGameScores = dal.FetchTournamentGameScores(tournamentId);
                foreach (var item in tournamentGameScores)
                {
                    Add(portal.FetchChild(item));
                }
            }
        }
    }
}
