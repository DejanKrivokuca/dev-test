using Csla;
using Ignyte.MOTB.BusinessLayer.Rules;
using Ignyte.MOTB.DataAccess.Leaderboards;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Ignyte.MOTB.BusinessLayer.Leaderboards;

public partial class Leaderboard
{

    protected override void AddBusinessRules()
    {
        base.AddBusinessRules();
    }

    [FetchChild]
    private void FetchChild
        (LeaderboardDTO data)
    {
        Key = data.Key;
        EntryName = data.EntryName;
        TournamentName = data.TournamentName;
        TournamentKey = data.TournamentKey;
        Year = data.Year;
        Username = data.Username;
        Points = data.Points;
        Position = data.Position;
        PossiblePoints = data.PossiblePoints;
        GameType = data.GameType;
        Sport = data.Sport;
        TraditionalEntryKey = data.TraditionalEntryKey;
        FantasyEntryKey = data.FantasyEntryKey;
        RandomPickEntryKey = data.RandomPickEntryKey;
        EntryEndDateTime = data.EntryEndDateTime;
    }

    [Fetch]
    private void Fetch(Guid key, [Inject] ILeaderboardDal dal)
    {
        var data = dal.Fetch(key);
        using (BypassPropertyChecks)
            Csla.Data.DataMapper.Map(data, this);
        BusinessRules.CheckRules();
    }
}
