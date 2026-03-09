using Csla;
using Ignyte.MOTB.DataAccess.DataSync;

namespace Ignyte.MOTB.BusinessLayer.DataSync;

public partial class DataSyncGamePreview
{
    [FetchChild]
    private void Fetch(GameSyncItemDTO data)
    {
        TournamentName = data.TournamentName;
        SourceHomeTeam = data.SourceHomeTeam;
        SourceAwayTeam = data.SourceAwayTeam;
        SourceHomeScore = data.SourceHomeScore;
        SourceAwayScore = data.SourceAwayScore;
        SourceEspnGameId = data.SourceEspnGameId;
        SourceDate = data.SourceDate;
        MotbRoundNumber = data.MotbRoundNumber;
        MotbGameNumber = data.MotbGameNumber;
        MotbTeam1 = data.MotbTeam1;
        MotbTeam2 = data.MotbTeam2;
        MotbTeam1Score = data.MotbTeam1Score;
        MotbTeam2Score = data.MotbTeam2Score;
        MotbWinner = data.MotbWinner ?? "";
        SyncStatus = data.Status.ToString();
    }
}
