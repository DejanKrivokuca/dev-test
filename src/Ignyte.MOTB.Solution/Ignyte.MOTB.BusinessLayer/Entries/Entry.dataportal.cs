using Csla;

using Ignyte.MOTB.BusinessLayer.Rules;
using Ignyte.MOTB.BusinessLayer.Service;
using Ignyte.MOTB.DataAccess.Entries;
using Ignyte.MOTB.DataAccess.Entries.FantasyEntries;
using Ignyte.MOTB.DataAccess.Entries.TraditionalEntries;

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

    [DeleteSelf]
    private async Task DeleteSelfAsync([Inject] ITraditionalEntryDal dalTraditional,
        [Inject] IFantasyEntryDal dalFantasy)
    {
        //await DeleteAsync(ReadProperty(KeyProperty), dalTraditional, dalFantasy);
        await DeleteAsync(dalTraditional, dalFantasy);
    }

    [Delete]
    private async Task DeleteAsync(Guid key, [Inject] ITraditionalEntryDal dalTraditional,
        [Inject] IFantasyEntryDal dalFantasy)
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
                break;
        }
    }

    [Delete]
    private async Task DeleteAsync([Inject] ITraditionalEntryDal dalTraditional,
      [Inject] IFantasyEntryDal dalFantasy)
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
            LastUpdatedBy = UserService.CurrentUserName(this.ApplicationContext),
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
            LastUpdatedBy = UserService.CurrentUserName(this.ApplicationContext),
            AccessUserRole = UserService.CurrentUserRole(this.ApplicationContext)
          };
          await dalFantasy.DeleteAsync(itemFantasy);
        break;
        case "RandomPick":
          break;

      }
    }

    [DeleteSelfChild]
    private async Task DeleteSelfChild([Inject] ITraditionalEntryDal dalTraditional,
        [Inject] IFantasyEntryDal dalFantasy)
    {
        using (BypassPropertyChecks)
        {
            //await DeleteAsync(ReadProperty(KeyProperty), dalTraditional, dalFantasy);
            await DeleteAsync(dalTraditional, dalFantasy);
        }
    }

    [UpdateChild]
    private async Task UpdateChild([Inject] ITraditionalEntryDal dalTraditional,
        [Inject] IFantasyEntryDal dalFantasy)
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
                        LastUpdatedBy = UserService.CurrentUserName(this.ApplicationContext),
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
                        LastUpdatedBy = UserService.CurrentUserName(this.ApplicationContext), 
                        AccessUserRole = UserService.CurrentUserRole(this.ApplicationContext)
                    };
                    await dalFantasy.UpdateAsync(itemFantasy);
                    break;
                case "RandomPick":
                    break;

            }
        }
    }
}