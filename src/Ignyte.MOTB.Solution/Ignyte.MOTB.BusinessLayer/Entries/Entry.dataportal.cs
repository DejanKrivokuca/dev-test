using Csla;
using Ignyte.MOTB.BusinessLayer.Rules;
using Ignyte.MOTB.DataAccess.Entries;

namespace Ignyte.MOTB.BusinessLayer.Entries;

public partial class Entry
{

    protected override void AddBusinessRules()
    {
        base.AddBusinessRules();
    }

    [FetchChild]
    private void FetchChild
        (EntryDTO data)
    {
        Key = data.Key;
        Name = data.Name;
        Type = data.Type;
        TIdentityUserId = data.TIdentityUserId;
        Username = data.Username;
        TBracketKey = data.TBracketKey;
        TOfficialTournamentToGameTypeKey = data.TOfficialTournamentToGameTypeKey;
        TournamentName = data.TournamentName;
        TGroupToTournamentKey = data.TGroupToTournamentKey;
        GroupName = data.GroupName;
        GroupMembersCount = data.GroupMembersCount;
        IsGroupPublic = data.IsGroupPublic;
        TTeamKey = data.TTeamKey;
        TeamName = data.TeamName;
        DateTimeEntered = data.DateTimeEntered;
        DateTimeUpdated = data.DateTimeUpdated;
        Rank = data.Rank;
        Points = data.Points;
        PossiblePoints = data.PossiblePoints;
        IsCompleted = data.IsCompleted;
        IsEntryValidForEdit = data.IsEntryValidForEdit;
    }

    [Fetch]
    private void Fetch(Guid key, [Inject] IEntryDal dal)
    {
        var data = dal.Fetch(key);
        using (BypassPropertyChecks)
            Csla.Data.DataMapper.Map(data, this);
        BusinessRules.CheckRules();
    }
}