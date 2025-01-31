using Csla;
using Ignyte.MOTB.DataAccess.TournamentGameScores;

namespace Ignyte.MOTB.BusinessLayer.TournamentGameScores
{
    public partial class TournamentGameScore
    {
        protected override void AddBusinessRules()
        {
            base.AddBusinessRules();
        }

        [FetchChild]
        private void Fetch(TournamentGameScoreDTO data)
        {
            Key = data.Key;
            Team1Name = data.Team1Name;
            Team2Name = data.Team2Name;
            Team1Score = data.Team1Score;
            Team2Score = data.Team2Score;
            TournamentKey = data.TournamentKey;
            TournamentName = data.TournamentName;
            DateLastUpdated = data.DateLastUpdated;
        }

    }
}
