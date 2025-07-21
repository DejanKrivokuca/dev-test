using Csla;
using Ignyte.MOTB.DataAccess.Games;

namespace Ignyte.MOTB.BusinessLayer.Games;

public partial class ReadOnlyGameInfo
{
    [FetchChild]
    private void Fetch(GameDTO data)
    {
        Key = data.Key;
        TBracketKey = data.TBracketKey;
        Team1TTeamKey = data.Team1TTeamKey;
        Team1PreviousTGameKey = data.Team1PreviousTGameKey;
        Team2TTeamKey = data.Team2TTeamKey;
        Team2PreviousTGameKey = data.Team2PreviousTGameKey;
        WinnerTTeamKey = data.WinnerTTeamKey;
        Team1Score = data.Team1Score ?? 0;
        Team2Score = data.Team2Score ?? 0;
        DateTimeStart = data.DateTimeStart;
        RoundNumber = data.RoundNumber;
        GameNumber = data.GameNumber;
        Team1Name = data.Team1Name;
        Team2Name = data.Team2Name;
        DateLastUpdated = data.DateLastUpdated;

    }
}
