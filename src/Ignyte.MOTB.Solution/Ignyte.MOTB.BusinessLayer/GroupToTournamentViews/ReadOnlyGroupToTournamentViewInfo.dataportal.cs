using Csla;
using Ignyte.MOTB.DataAccess.GroupToTournamentViews;

namespace Ignyte.MOTB.BusinessLayer.GroupToTournamentViews;

public partial class ReadOnlyGroupToTournamentViewInfo
{
    [FetchChild]
    private void Fetch(GroupToTournamentViewDTO data)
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
        IsTournamentStarted = data.IsTournamentStarted;
        GameTypeName = data.GameTypeName;
        LeaderTIdentityUserId = data.LeaderTIdentityUserId;
    }
}
