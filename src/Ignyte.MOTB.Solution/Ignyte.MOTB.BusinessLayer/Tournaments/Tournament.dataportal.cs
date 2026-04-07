using Csla;
using Csla.Data;
using Csla.Rules.CommonRules;
using Ignyte.MOTB.BusinessLayer.Rules;
using Ignyte.MOTB.BusinessLayer.Service;
using Ignyte.MOTB.BusinessLayer.TournamentToTeams;
using Ignyte.MOTB.DataAccess.Entries;
using Ignyte.MOTB.DataAccess.Caching;
using Ignyte.MOTB.DataAccess.OfficialTournamentToGameTypes;
using Ignyte.MOTB.DataAccess.SharedConstants;
using Ignyte.MOTB.DataAccess.Tournaments;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Ignyte.MOTB.BusinessLayer.Tournaments
{
    public partial class Tournament
    {
        protected override void AddBusinessRules()
        {
            base.AddBusinessRules();

            BusinessRules.AddRule(new Required(NameProperty) { MessageText = $"{NameProperty.FriendlyName} required" });
            BusinessRules.AddRule(new MaxLength(NameProperty, 100) { Priority = 1, MessageText = "{0} cannot be longer than {1} chars" });

            BusinessRules.AddRule(new ValidDateRule(DateTimeStartProperty) { Priority = 1 });
            BusinessRules.AddRule(new ValidObjectKeyRule(TSportKeyProperty));
            BusinessRules.AddRule(new ValidObjectKeyRule(TBracketSizeKeyProperty));
        }

        [FetchChild]
        private void FetchChild
            (TournamentDTO data, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            var childDataPortal = childPortalFactory.GetPortal<TournamentToTeamList>();

            Key = data.Key;
            Name = data.Name;
            DateTimeStart = data.DateTimeStart;
            DateTimeEnd = data.DateTimeEnd;
            Year = data.Year;
            TSportKey = data.TSportKey;
            SportName = data.SportName;
            MasterTBracketKey = data.MasterTBracketKey;
            TBracketSizeKey = data.TBracketSizeKey;
            BracketSize = data.BracketSize;
            MaxEntriesPerPlayer = data.MaxEntriesPerPlayer;
            EntryStartDateTime = data.EntryStartDateTime;
            EntryEndDateTime = data.EntryEndDateTime;
            IsPublished = data.IsPublished;
            LoadProperty(TournamentToTeamItemsProperty, childDataPortal.FetchChild(data.Key));
            GameType = data.GameType;
            TotalEntryCount = data.TotalEntryCount;
            DistinctUserCount = data.DistinctUserCount;
            IsStarted = data.IsStarted;
            IsFinished = data.IsFinished;
            GamesFinishedCount = data.GamesFinishedCount;
            GamesTotalCount = data.GamesTotalCount;
            LoadOfficialAndGroupProperites(data);
        }

        [Fetch]
        private void Fetch(Guid key, [Inject] ITournamentDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            var data = dal.Fetch(key);
            using (BypassPropertyChecks)
            {
                DataMapper.Map(data, this, ignoreList: ["TournamentToTeamList", "OfficialTournamentToGameTypeDTOList"]);

                var childDataPortal = childPortalFactory.GetPortal<TournamentToTeamList>();
                LoadProperty(TournamentToTeamItemsProperty, childDataPortal.FetchChild(data.Key));
                LoadOfficialAndGroupProperites(data);
            }
        }

        private void LoadOfficialAndGroupProperites(TournamentDTO data)
        {
            var traditionalGameType = data.OfficialTournamentToGameTypeDTOList.FirstOrDefault(a => a.TGameTypeKey == EntityConstants.GameTypes.Traditional);
            if (traditionalGameType != null)
            {
                LoadProperty(OfficialTraditionalTournamentProperty, traditionalGameType!.IsPlayableOfficially);
                LoadProperty(GroupTraditionalTournamentProperty, traditionalGameType!.IsPlayableByGroup);
                LoadProperty(OfficialTraditionalTournamentPrizepoolProperty, traditionalGameType!.Prizepool);
                LoadProperty(TraditionalGameTypeKeyProperty, traditionalGameType!.Key);
                LoadProperty(OfficialTraditionalTournamentShowTeamRecordsProperty, traditionalGameType!.ShowTeamRecords);
            }

            var fantasyGameType = data.OfficialTournamentToGameTypeDTOList.FirstOrDefault(a => a.TGameTypeKey == EntityConstants.GameTypes.Fantasy);
            if (fantasyGameType != null)
            {
                LoadProperty(OfficialFantasyTournamentProperty, fantasyGameType.IsPlayableOfficially);
                LoadProperty(GroupFantasyTournamentProperty, fantasyGameType!.IsPlayableByGroup);
                LoadProperty(OfficialFantasyTournamentPrizepoolProperty, fantasyGameType!.Prizepool);
                LoadProperty(OfficialFantasyTournamentSalaryCapProperty, fantasyGameType!.FantasySalaryCup);
                LoadProperty(FantasyGameTypeKeyProperty, fantasyGameType!.Key);
            }

            var randomPickGameType = data.OfficialTournamentToGameTypeDTOList.FirstOrDefault(a => a.TGameTypeKey == EntityConstants.GameTypes.RandomPick);
            if (randomPickGameType != null)
            {
                LoadProperty(OfficialRandomPickTournamentProperty, randomPickGameType!.IsPlayableOfficially);
                LoadProperty(GroupRandomPickTournamentProperty, randomPickGameType!.IsPlayableByGroup);
                LoadProperty(OfficialRandomPickTournamentPrizepoolProperty, randomPickGameType!.Prizepool);
                LoadProperty(RandomPickGameTypeKeyProperty, randomPickGameType!.Key);
                LoadProperty(OfficialRandomPickTournamentMaxSpinCountProperty, randomPickGameType!.MaxSpinCount);
            }
        }

        [Insert]
        private async Task Insert([Inject] ITournamentDal dal, [Inject] ICacheInvalidator cacheInvalidator)
        {
            using (BypassPropertyChecks)
            {
                List<OfficialTournamentToGameTypeDTO> officialTournamentToGameTypeDTOs = CreateGameTypeDTOs();
                var data = new TournamentDTO()
                {
                    Name = Name,
                    DateTimeStart = DateTimeStart,
                    DateTimeEnd = DateTimeEnd,
                    EntryStartDateTime = EntryStartDateTime,
                    EntryEndDateTime = EntryEndDateTime,
                    Year = Year,
                    TSportKey = TSportKey,
                    TBracketSizeKey = TBracketSizeKey,
                    MaxEntriesPerPlayer = MaxEntriesPerPlayer,
                    IsPublished = IsPublished,
                    OfficialTournamentToGameTypeDTOList = officialTournamentToGameTypeDTOs,
                    CreatedBy = UserService.CurrentUserId(this.ApplicationContext).ToString()
                };

                var result = await dal.InsertAsync(data);
                MasterTBracketKey = result.MasterTBracketKey;
                Key = result.Key;
                await FieldManager.UpdateChildrenAsync(this);
            }
            await cacheInvalidator.InvalidateReferenceDataAsync();
        }

        private List<OfficialTournamentToGameTypeDTO> CreateGameTypeDTOs()
        {
            var officialTournamentToGameTypeDTOs = new List<OfficialTournamentToGameTypeDTO>();
            officialTournamentToGameTypeDTOs.Add(new OfficialTournamentToGameTypeDTO()
            {
                Prizepool = OfficialTraditionalTournamentPrizepool,
                IsPlayableOfficially = OfficialTraditionalTournament,
                IsPlayableByGroup = GroupTraditionalTournament,
                TGameTypeKey = EntityConstants.GameTypes.Traditional,
                Key = TraditionalGameTypeKey,
                ShowTeamRecords = OfficialTraditionalTournamentShowTeamRecords
            });
            officialTournamentToGameTypeDTOs.Add(new OfficialTournamentToGameTypeDTO()
            {
                Prizepool = OfficialFantasyTournamentPrizepool,
                IsPlayableOfficially = OfficialFantasyTournament,
                IsPlayableByGroup = GroupFantasyTournament,
                TGameTypeKey = EntityConstants.GameTypes.Fantasy,
                FantasySalaryCup = OfficialFantasyTournamentSalaryCap,
                Key = FantasyGameTypeKey,
                ShowTeamRecords = false
            });
            officialTournamentToGameTypeDTOs.Add(new OfficialTournamentToGameTypeDTO()
            {
                Prizepool = OfficialRandomPickTournamentPrizepool,
                IsPlayableOfficially = OfficialRandomPickTournament,
                IsPlayableByGroup = GroupRandomPickTournament,
                TGameTypeKey = EntityConstants.GameTypes.RandomPick,
                Key = RandomPickGameTypeKey,
                ShowTeamRecords = false,
                MaxSpinCount = OfficialRandomPickTournamentMaxSpinCount
            });
            return officialTournamentToGameTypeDTOs;
        }

        [Update]
        private async Task Update([Inject] ITournamentDal dal, [Inject] ICacheInvalidator cacheInvalidator)
        {
            using (BypassPropertyChecks)
            {
                List<OfficialTournamentToGameTypeDTO> officialTournamentToGameTypeDTOs = CreateGameTypeDTOs();

                var data = new TournamentDTO()
                {
                    Key = Key,
                    Name = Name,
                    DateTimeStart = DateTimeStart,
                    DateTimeEnd = DateTimeEnd,
                    EntryStartDateTime = EntryStartDateTime,
                    EntryEndDateTime = EntryEndDateTime,
                    Year = Year,
                    TSportKey = TSportKey,
                    MasterTBracketKey = MasterTBracketKey,
                    TBracketSizeKey = TBracketSizeKey,
                    MaxEntriesPerPlayer = MaxEntriesPerPlayer,
                    IsPublished = IsPublished,
                    OfficialTournamentToGameTypeDTOList = officialTournamentToGameTypeDTOs,
                    LastUpdatedBy = UserService.CurrentUserId(this.ApplicationContext).ToString()
                };
                await dal.UpdateAsync(data);

                await FieldManager.UpdateChildrenAsync(this);
            }
            await cacheInvalidator.InvalidateReferenceDataAsync();
        }

        [DeleteSelf]
        private async Task DeleteSelf([Inject] ITournamentDal dal, [Inject] ICacheInvalidator cacheInvalidator)
        {
            await Delete(ReadProperty(KeyProperty), dal, cacheInvalidator);
        }

        [Delete]
        private async Task Delete(Guid key, [Inject] ITournamentDal dal, [Inject] ICacheInvalidator cacheInvalidator)
        {
            await FieldManager.UpdateChildrenAsync(this);
            await dal.DeleteAsync(key);
            await cacheInvalidator.InvalidateReferenceDataAsync();
        }

        [DeleteSelfChild]
        private async Task DeleteSelfChild([Inject] ITournamentDal dal)
        {
            using (BypassPropertyChecks)
            {
                if (Key is not null)
                {
                    TournamentToTeamItems.Clear();
                    await FieldManager.UpdateChildrenAsync(this);
                    await dal.DeleteAsync(Key.Value);
                }
            }
        }

        [UpdateChild]
        private async Task UpdateChild([Inject] ITournamentDal dal)
        {
            using (BypassPropertyChecks)
            {
                var item = new TournamentDTO()
                {
                    Key = Key,
                    Name = Name,
                    DateTimeStart = DateTimeStart,
                    DateTimeEnd = DateTimeEnd,
                    EntryStartDateTime = EntryStartDateTime,
                    EntryEndDateTime = EntryEndDateTime,
                    Year = Year,
                    TSportKey = TSportKey,
                    MasterTBracketKey = MasterTBracketKey,
                    TBracketSizeKey = TBracketSizeKey,
                    MaxEntriesPerPlayer = MaxEntriesPerPlayer,
                    IsPublished = IsPublished,
                    LastUpdatedBy = UserService.CurrentUserId(this.ApplicationContext).ToString()
                    //TournamentToTeamList = TournamentToTeamList
                };
                await dal.UpdateAsync(item);
                Key = item.Key;
            }
        }
    }
}
