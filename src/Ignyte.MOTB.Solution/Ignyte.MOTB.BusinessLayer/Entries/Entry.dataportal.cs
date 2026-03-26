using Csla;

using Ignyte.MOTB.BusinessLayer.Rules;
using Ignyte.MOTB.BusinessLayer.Service;
using Ignyte.MOTB.DataAccess.Entries;
using Ignyte.MOTB.DataAccess.Entries.FantasyEntries;
using Ignyte.MOTB.DataAccess.Entries.TraditionalEntries;
using Ignyte.MOTB.DataAccess.RandomPickEntries;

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
        PackedWinnerList = data.PackedWinnerList;
    }

    [Fetch]
    private void Fetch(Guid key, [Inject] IEntryDal dal)
    {
        var data = dal.Fetch(key);
        using (BypassPropertyChecks)
            Csla.Data.DataMapper.Map(data, this);
        BusinessRules.CheckRules();
    }

    [DeleteSelf]
    private async Task DeleteSelfAsync([Inject] ITraditionalEntryDal dalTraditional,
        [Inject] IFantasyEntryDal dalFantasy, [Inject] IRandomPickEntryDal dalRandomPick)
    {
        //await DeleteAsync(ReadProperty(KeyProperty), dalTraditional, dalFantasy);
        await DeleteAsync(dalTraditional, dalFantasy, dalRandomPick);
    }

    [Delete]
    private async Task DeleteAsync(Guid key, [Inject] ITraditionalEntryDal dalTraditional,
        [Inject] IFantasyEntryDal dalFantasy, [Inject] IRandomPickEntryDal dalRandomPick)
    {
        switch (Type)
        {
            case "Traditional":
                await dalTraditional.DeleteAsync(Key);

                break;
            case "Fantasy":
                await dalFantasy.DeleteAsync(Key);
                break;
            case "RandomPick":
                await dalRandomPick.DeleteAsync(Key);
                break;
        }
    }

    [Delete]
    private async Task DeleteAsync([Inject] ITraditionalEntryDal dalTraditional,
      [Inject] IFantasyEntryDal dalFantasy, [Inject] IRandomPickEntryDal dalRandomPick)
    {
        switch (Type)
        {
            case "Traditional":
                var itemTraditional = new TraditionalEntryDTO()
                {
                    Key = Key,
                    TIdentityUserId = TIdentityUserId,
                    AccessUserId = UserService.CurrentUserId(this.ApplicationContext),
                    TBracketKey = TBracketKey ?? Guid.Empty,
                    TOfficialTournamentToGameTypeKey = TOfficialTournamentToGameTypeKey,
                    TGroupToTournamentKey = TGroupToTournamentKey,
                    Name = Name ?? string.Empty,
                    DateTimeEntered = DateTimeEntered,
                    DateTimeUpdated = DateTimeUpdated,
                    LastUpdatedBy = UserService.CurrentUserId(this.ApplicationContext).ToString(),
                    AccessUserRole = UserService.CurrentUserRole(this.ApplicationContext)
                };
                await dalTraditional.DeleteAsync(itemTraditional);
                break;
            case "Fantasy":
                var itemFantasy = new FantasyEntryDTO()
                {
                    Key = Key,
                    TIdentityUserId = TIdentityUserId,
                    AccessUserId = UserService.CurrentUserId(this.ApplicationContext),
                    TOfficialTournamentToGameTypeKey = TOfficialTournamentToGameTypeKey,
                    TGroupToTournamentKey = TGroupToTournamentKey,
                    Name = Name ?? string.Empty,
                    DateTimeEntered = DateTimeEntered,
                    DateTimeUpdated = DateTimeUpdated,
                    LastUpdatedBy = UserService.CurrentUserId(this.ApplicationContext).ToString(),
                    AccessUserRole = UserService.CurrentUserRole(this.ApplicationContext)
                };
                await dalFantasy.DeleteAsync(itemFantasy);
                break;
            case "RandomPick":
                var itemRandomPick = new RandomPickEntryDTO()
                {
                    Key = Key,
                    TIdentityUserId = TIdentityUserId,
                    AccessUserId = UserService.CurrentUserId(this.ApplicationContext),
                    TOfficialTournamentToGameTypeKey = TOfficialTournamentToGameTypeKey ?? Guid.Empty,
                    TGroupToTournamentKey = TGroupToTournamentKey,
                    Name = Name ?? string.Empty,
                    TTeamKey = TTeamKey ?? Guid.Empty,
                    DateTimeEntered = DateTimeEntered,
                    DateTimeUpdated = DateTimeUpdated,
                    LastUpdatedBy = UserService.CurrentUserId(this.ApplicationContext).ToString(),
                    AccessUserRole = UserService.CurrentUserRole(this.ApplicationContext)
                };
                await dalRandomPick.DeleteAsync(itemRandomPick);
                break;

        }
    }

    [DeleteSelfChild]
    private async Task DeleteSelfChild([Inject] ITraditionalEntryDal dalTraditional,
        [Inject] IFantasyEntryDal dalFantasy, [Inject] IRandomPickEntryDal dalRandomPick)
    {
        using (BypassPropertyChecks)
        {
            //await DeleteAsync(ReadProperty(KeyProperty), dalTraditional, dalFantasy);
            await DeleteAsync(dalTraditional, dalFantasy, dalRandomPick);
        }
    }

    [UpdateChild]
    private async Task UpdateChild([Inject] ITraditionalEntryDal dalTraditional,
        [Inject] IFantasyEntryDal dalFantasy, [Inject] IRandomPickEntryDal dalRandomPick)
    {
        using (BypassPropertyChecks)
        {
            switch (Type)
            {
                case "Traditional":
                    var itemTraditional = new TraditionalEntryDTO()
                    {
                        Key = Key,
                        TIdentityUserId = TIdentityUserId,
                        AccessUserId = UserService.CurrentUserId(this.ApplicationContext),
                        TBracketKey = TBracketKey ?? Guid.Empty,
                        TOfficialTournamentToGameTypeKey = TOfficialTournamentToGameTypeKey,
                        TGroupToTournamentKey = TGroupToTournamentKey,
                        Name = Name ?? string.Empty,
                        DateTimeEntered = DateTimeEntered,
                        DateTimeUpdated = DateTimeUpdated,
                        LastUpdatedBy = UserService.CurrentUserId(this.ApplicationContext).ToString(),
                        AccessUserRole = UserService.CurrentUserRole(this.ApplicationContext),
                    };
                    await dalTraditional.UpdateAsync(itemTraditional);
                    break;
                case "Fantasy":
                    var itemFantasy = new FantasyEntryDTO()
                    {
                        Key = Key,
                        TIdentityUserId = TIdentityUserId,
                        AccessUserId = UserService.CurrentUserId(this.ApplicationContext),
                        TOfficialTournamentToGameTypeKey = TOfficialTournamentToGameTypeKey,
                        TGroupToTournamentKey = TGroupToTournamentKey,
                        Name = Name ?? string.Empty,
                        DateTimeEntered = DateTimeEntered,
                        DateTimeUpdated = DateTimeUpdated,
                        LastUpdatedBy = UserService.CurrentUserId(this.ApplicationContext).ToString(),
                        AccessUserRole = UserService.CurrentUserRole(this.ApplicationContext)
                    };
                    await dalFantasy.UpdateAsync(itemFantasy);
                    break;
                case "RandomPick":
                    var itemRandomPick = new RandomPickEntryDTO()
                    {
                        Key = Key,
                        TIdentityUserId = TIdentityUserId,
                        AccessUserId = UserService.CurrentUserId(this.ApplicationContext),
                        TOfficialTournamentToGameTypeKey = TOfficialTournamentToGameTypeKey ?? Guid.Empty,
                        TGroupToTournamentKey = TGroupToTournamentKey,
                        TTeamKey = TTeamKey ?? Guid.Empty,
                        Name = Name ?? string.Empty,
                        DateTimeEntered = DateTimeEntered,
                        DateTimeUpdated = DateTimeUpdated,
                        LastUpdatedBy = UserService.CurrentUserId(this.ApplicationContext).ToString(),
                        AccessUserRole = UserService.CurrentUserRole(this.ApplicationContext)
                    };
                    await dalRandomPick.UpdateAsync(itemRandomPick);
                    break;

            }
        }
    }
}