using Csla;
using Ignyte.MOTB.DataAccess.Leaderboards;

namespace Ignyte.MOTB.BusinessLayer.Leaderboards;

public partial class ReadOnlyLeaderboardInfo
{
    [FetchChild]
    private void Fetch(LeaderboardDTO data)
    {
        Key = data.Key;
        EntryName = data.EntryName;
        TournamentName = data.TournamentName;
        Year = data.Year;
        Username = data.Username;
        Points = data.Points;
        Position = data.Position;
        PossiblePoints = data.PossiblePoints;
        GameType = data.GameType;
        Sport = data.Sport;
    }
}