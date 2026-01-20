using Csla;
using Ignyte.MOTB.BusinessLayer.Rules;
using Ignyte.MOTB.DataAccess.GroupToTournamentViews;

namespace Ignyte.MOTB.BusinessLayer.GroupToTournamentViews;

public partial class GroupToTournamentView
{

    protected override void AddBusinessRules()
    {
        base.AddBusinessRules();
        
    }

    [FetchChild]
    private void FetchChild
        (GroupToTournamentViewDTO data)
    {
        Key = data.Key;
        TGroupKey = data.TGroupKey;
        TTournamentKey = data.TTournamentKey;
        TGameTypeKey = data.TGameTypeKey;
        TMessageBoard = data.TMessageBoard;
        MaxEntriesPerPlayer = data.MaxEntriesPerPlayer;
        IncludesPrizePool = data.IncludesPrizePool;
        EntryPaymentMethod = data.EntryPaymentMethod;
        EntryPrice = data.EntryPrice;
        GroupName = data.GroupName;
        TournamentName = data.TournamentName;
        Players = data.Players;
        TotalEntries = data.TotalEntries;
        IsOfficial = data.IsOfficial;
        IsSystem = data.IsSystem;
        IsPublic = data.IsPublic;
        TournamentDateTimeStart = data.TournamentDateTimeStart;
        LeaderTIdentityUserId = data.LeaderTIdentityUserId;
        IsTournamentStarted = data.IsTournamentStarted;
        GameTypeName = data.GameTypeName;
    }

    [Fetch]
    private void Fetch(Guid key, [Inject] IGroupToTournamentViewDal dal)
    {
        var data = dal.Fetch(key);
        using (BypassPropertyChecks)
            Csla.Data.DataMapper.Map(data, this);
        BusinessRules.CheckRules();
    }
}
