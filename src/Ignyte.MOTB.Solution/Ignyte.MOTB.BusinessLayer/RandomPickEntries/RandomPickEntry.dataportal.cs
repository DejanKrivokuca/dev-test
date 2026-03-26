using Csla;
using Ignyte.MOTB.BusinessLayer.Rules;
using Ignyte.MOTB.BusinessLayer.Service;
using Ignyte.MOTB.DataAccess.RandomPickEntries;

namespace Ignyte.MOTB.BusinessLayer.RandomPickEntries;

public partial class RandomPickEntry
{
    [FetchChild]
    private void FetchChild
        (RandomPickEntryDTO data)
    {
        Key = data.Key;
        TIdentityUserId = data.TIdentityUserId;
        TOfficialTournamentToGameTypeKey = data.TOfficialTournamentToGameTypeKey;
        TTeamKey = data.TTeamKey;
        TeamName = data.TeamName ?? string.Empty;
        DateTimeEntered = data.DateTimeEntered;
        DateTimeUpdated = data.DateTimeUpdated ?? DateTime.Now;
        CreatedBy = data.CreatedBy ?? string.Empty;
        LastUpdatedBy = data.LastUpdatedBy;
        Name = data.Name;
        TGroupToTournamentKey = data.TGroupToTournamentKey;
    }

    [Fetch]
    private void Fetch(Guid key, [Inject] IRandomPickEntryDal dal)
    {
        var data = dal.Fetch(key);
        using (BypassPropertyChecks)
        {
            Csla.Data.DataMapper.Map(data, this, ignoreList: ["AccessUserId", "AccessUserRole"]);
        }

        BusinessRules.CheckRules();
    }

    [Insert]
    private async Task Insert([Inject] IRandomPickEntryDal dal)
    {
        using (BypassPropertyChecks)
        {
            var data = new RandomPickEntryDTO()
            {
                TIdentityUserId = TIdentityUserId,
                TOfficialTournamentToGameTypeKey = TOfficialTournamentToGameTypeKey,
                TTeamKey = TTeamKey,
                DateTimeEntered = DateTime.Now,
                DateTimeUpdated = DateTime.Now,
                CreatedBy = UserService.CurrentUserId(this.ApplicationContext).ToString(),
                Name = Name,
                TGroupToTournamentKey = TGroupToTournamentKey,
                AccessUserId = UserService.CurrentUserId(this.ApplicationContext),
                AccessUserRole = UserService.CurrentUserRole(this.ApplicationContext),
                AllowAdminOverride = AllowAdminOverride,
            };
            var result = await dal.InsertAsync(data);
            Key = result.Key;
        }
    }

    [Update]
    private void Update([Inject] IRandomPickEntryDal dal)
    {
        using (BypassPropertyChecks)
        {
            var data = new RandomPickEntryDTO()
            {
                Key = Key,
                TIdentityUserId = TIdentityUserId,
                TOfficialTournamentToGameTypeKey = TOfficialTournamentToGameTypeKey,
                TTeamKey = TTeamKey,
                DateTimeEntered = DateTimeEntered,
                DateTimeUpdated = DateTimeUpdated,
                Name = Name,
                TGroupToTournamentKey = TGroupToTournamentKey,
                LastUpdatedBy = UserService.CurrentUserId(this.ApplicationContext).ToString(),
                AccessUserId = UserService.CurrentUserId(this.ApplicationContext),
                AccessUserRole = UserService.CurrentUserRole(this.ApplicationContext),
                AllowAdminOverride = AllowAdminOverride
            };
            dal.UpdateAsync(data);
        }
    }

    [DeleteSelf]
    private void DeleteSelf([Inject] IRandomPickEntryDal dal)
    {
        Delete(ReadProperty(KeyProperty), dal);
    }

    [Delete]
    private void Delete(Guid key, [Inject] IRandomPickEntryDal dal)
    {
        dal.DeleteAsync(key);
    }

    [DeleteSelfChild]
    private async Task DeleteSelfChild([Inject] IRandomPickEntryDal dal)
    {
        using (BypassPropertyChecks)
        {
            if (Key is not null) await dal.DeleteAsync(Key.Value);
        }
    }

    [UpdateChild]
    private async Task UpdateChild([Inject] IRandomPickEntryDal dal)
    {
        using (BypassPropertyChecks)
        {
            var item = new RandomPickEntryDTO()
            {
                Key = Key,
                TIdentityUserId = TIdentityUserId,
                TOfficialTournamentToGameTypeKey = TOfficialTournamentToGameTypeKey,
                TTeamKey = TTeamKey,
                DateTimeEntered = DateTimeEntered,
                DateTimeUpdated = DateTimeUpdated,
                TGroupToTournamentKey = TGroupToTournamentKey,
                Name = Name,
                LastUpdatedBy = UserService.CurrentUserId(this.ApplicationContext).ToString(),
                AccessUserId = UserService.CurrentUserId(this.ApplicationContext),
                AccessUserRole = UserService.CurrentUserRole(this.ApplicationContext),
                AllowAdminOverride = AllowAdminOverride
            };
            await dal.UpdateAsync(item);
            Key = item.Key;
        }
    }
}
