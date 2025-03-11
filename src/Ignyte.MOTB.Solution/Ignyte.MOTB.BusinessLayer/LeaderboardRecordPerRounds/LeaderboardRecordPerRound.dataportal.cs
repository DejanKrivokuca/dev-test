using Csla;
using Ignyte.MOTB.BusinessLayer.Rules;
using Ignyte.MOTB.DataAccess.LeaderboardRecordPerRounds;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Ignyte.MOTB.BusinessLayer.LeaderboardRecordPerRounds;

public partial class LeaderboardRecordPerRound
{

    protected override void AddBusinessRules()
    {
        base.AddBusinessRules();
    }

    [FetchChild]
    private void FetchChild
        (LeaderboardRecordPerRoundDTO data)
    {
        Key = data.Key;
        LeaderboardKey = data.LeaderboardKey;
        Round = data.Round;
        Points = data.Points;
        Position = data.Position;
        PossiblePoints = data.PossiblePoints;
    }

    [Fetch]
    private void Fetch(Guid key, [Inject] ILeaderboardRecordPerRoundDal dal)
    {
        var data = dal.Fetch(key);
        using (BypassPropertyChecks)
            Csla.Data.DataMapper.Map(data, this);
        BusinessRules.CheckRules();
    }
}
