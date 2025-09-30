using Csla;
using Csla.Data;
using Ignyte.MOTB.BusinessLayer.FantasyDraftedTeams;
using Ignyte.MOTB.BusinessLayer.Service;
using Ignyte.MOTB.DataAccess.Entries.FantasyEntries;
using Ignyte.MOTB.DataAccess.FantasyDraftedTeams;
using Microsoft.Extensions.Logging;

namespace Ignyte.MOTB.BusinessLayer.FantasyEntries
{
    public partial class FantasyEntry
    {
        [Create, RunLocal]
        private void Create()
        {
            Key = Guid.Empty;
            LoadProperty(AllowAdminOverrideProperty, false);
            base.Child_Create();
        }

        [FetchChild]
        private void Fetch(FantasyEntryDTO data, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            var childDataPortal = childPortalFactory.GetPortal<FantasyDraftedTeamList>();

            Key = data.Key;
            TIdentityUserId = data.TIdentityUserId;
            TOfficialTournamentToGameTypeKey = data.TOfficialTournamentToGameTypeKey;
            TGroupToTournamentKey = data.TGroupToTournamentKey;
            Name = data.Name;
            DateTimeEntered = data.DateTimeEntered;
            DateTimeUpdated = data.DateTimeUpdated ?? DateTime.Now;

            LoadProperty(FantasyDraftedTeamListProperty, childDataPortal.FetchChild(data.Key));
        }

        [Fetch]
        private void Fetch(Guid key, [Inject] IFantasyEntryDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            var data = dal.Fetch(key);
            using (BypassPropertyChecks)
            {
                DataMapper.Map(data, this, ignoreList: ["FantasyDraftedTeamList", "AccessUserId", "AccessUserRole"]);

                var childDataPortal = childPortalFactory.GetPortal<FantasyDraftedTeamList>();
                LoadProperty(FantasyDraftedTeamListProperty, childDataPortal.FetchChild(data.Key));
            }
            BusinessRules.CheckRules();
        }

        [Insert]
        private async Task Insert([Inject] IFantasyEntryDal dal)
        {
            using (BypassPropertyChecks)
            {
                var data = new FantasyEntryDTO()
                {
                    TIdentityUserId = TIdentityUserId,
                    AccessUserId = UserService.CurrentUserId(this.ApplicationContext),
                    AccessUserRole = UserService.CurrentUserRole(this.ApplicationContext),
                    AllowAdminOverride = AllowAdminOverride,
                    TOfficialTournamentToGameTypeKey = TOfficialTournamentToGameTypeKey,
                    TGroupToTournamentKey = TGroupToTournamentKey,
                    Name = Name,
                    DateTimeEntered = DateTime.Now,
                    DateTimeUpdated = DateTime.Now,
                    CreatedBy = CreatedBy,
                    FantasyDraftedTeamList = FantasyDraftedTeamList.Select(fdt =>
                        new DataAccess.FantasyDraftedTeams.FantasyDraftedTeamDTO()
                        {
                            TeamKey = fdt.TeamKey,
                            CreatedBy = UserService.CurrentUserName(ApplicationContext),
                        }).ToList()
                };

                var result = await dal.InsertAsync(data);
                Key = result.Key;
            }
        }

        [Update]
        private async Task Update([Inject] IFantasyEntryDal dal)
        {
            using (BypassPropertyChecks)
            {
                var data = new FantasyEntryDTO()
                {
                    Key = Key,
                    TIdentityUserId = TIdentityUserId,
                    AccessUserId = UserService.CurrentUserId(this.ApplicationContext),
                    AccessUserRole = UserService.CurrentUserRole(this.ApplicationContext),
                    AllowAdminOverride = AllowAdminOverride,
                    TOfficialTournamentToGameTypeKey = TOfficialTournamentToGameTypeKey,
                    TGroupToTournamentKey = TGroupToTournamentKey,
                    Name = Name,
                    DateTimeEntered = DateTimeEntered,
                    DateTimeUpdated = DateTimeUpdated,
                    LastUpdatedBy = LastUpdatedBy,
                    FantasyDraftedTeamList = GetFantasyDraftedTeamList()
                };

                await dal.UpdateAsync(data);
            }
        }

        [DeleteSelf]
        private async Task DeleteSelfAsync([Inject] IFantasyEntryDal dal)
        {
            await DeleteAsync(ReadProperty(KeyProperty), dal);
        }

        [Delete]
        private async Task DeleteAsync(Guid key, [Inject] IFantasyEntryDal dal)
        {
            await dal.DeleteAsync(key);
        }

        [DeleteSelfChild]
        private async Task DeleteSelfChild([Inject] IFantasyEntryDal dal)
        {
            using (BypassPropertyChecks)
            {
                if (Key is not null) await dal.DeleteAsync(Key.Value);
            }
        }

        [UpdateChild]
        private async Task UpdateChild([Inject] IFantasyEntryDal dal)
        {
            using (BypassPropertyChecks)
            {
                var item = new FantasyEntryDTO()
                {
                    Key = Key,
                    TIdentityUserId = TIdentityUserId,
                    AccessUserId = UserService.CurrentUserId(this.ApplicationContext),
                    AccessUserRole = UserService.CurrentUserRole(this.ApplicationContext),
                    AllowAdminOverride = AllowAdminOverride,
                    TOfficialTournamentToGameTypeKey = TOfficialTournamentToGameTypeKey,
                    TGroupToTournamentKey = TGroupToTournamentKey,
                    Name = Name,
                    DateTimeEntered = DateTimeEntered,
                    DateTimeUpdated = DateTimeUpdated,
                    LastUpdatedBy = LastUpdatedBy
                };
                await dal.UpdateAsync(item);
                Key = item.Key;
            }
        }

        private List<FantasyDraftedTeamDTO> GetFantasyDraftedTeamList()
        {
            return FantasyDraftedTeamList.Select(fdt => new FantasyDraftedTeamDTO()
            {
                Key = fdt.Key,
                FantasyEntryKey = fdt.FantasyEntryKey,
                TeamKey = fdt.TeamKey,
                LastUpdatedBy = UserService.CurrentUserName(ApplicationContext)
            }).ToList();
        }

    }
}
