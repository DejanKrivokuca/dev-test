using Csla;
using Ignyte.MOTB.DataAccess.LeaderboardRecordPerRounds;
using System.Text;

namespace Ignyte.MOTB.BusinessLayer.LeaderboardRecordPerRounds;

public partial class ReadOnlyLeaderboardRecordPerRoundInfo
{
    [FetchChild]
    private void Fetch(LeaderboardRecordPerRoundDTO data)
    {
        Key = data.Key;
        TLeaderboardRecordKey = data.LeaderboardKey ?? Guid.Empty;
        Round = data.Round;
        Points = data.Points;
        Position = data.Position;
        PossiblePoints = data.PossiblePoints;
    }
}
