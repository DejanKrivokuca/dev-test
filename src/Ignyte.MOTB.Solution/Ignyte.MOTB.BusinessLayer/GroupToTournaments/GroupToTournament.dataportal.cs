using Csla;

using Ignyte.MOTB.BusinessLayer.Entries;
using Ignyte.MOTB.BusinessLayer.Rules;
using Ignyte.MOTB.BusinessLayer.Service;
using Ignyte.MOTB.DataAccess.Groups;
using Ignyte.MOTB.DataAccess.GroupToTournaments;
using Ignyte.MOTB.DataAccess.GroupToTournaments.Models;
using Ignyte.MOTB.DataAccess.GroupToTournaments.Query;
using Ignyte.MOTB.DataAccess.OfficialTournamentToGameTypes;
using Ignyte.MOTB.DataAccess.Tournaments;

using System.Text.Json;

namespace Ignyte.MOTB.BusinessLayer.GroupToTournaments
{
    public partial class GroupToTournament
    {
        protected override void AddBusinessRules()
        {
            base.AddBusinessRules();
            BusinessRules.AddRule(new ValidObjectKeyRule(TTournamentKeyProperty));
            BusinessRules.AddRule(new ValidObjectKeyRule(TGameTypeKeyProperty));
            BusinessRules.AddRule(new Csla.Rules.CommonRules.MaxLength(ShortNameProperty, 20));
            BusinessRules.AddRule(new ReservedShortNameRule(ShortNameProperty));
        }

        [Create]
        private void Create()
        {
            Key = Guid.Empty;
            base.Child_Create();
        }

        [FetchChild]
        private void Fetch(GroupToTournamentDTO data)
        {
            Key = data.Key;
            TGroupKey = data.TGroupKey;
            TTournamentKey = data.TTournamentKey;
            TGameTypeKey = data.TGameTypeKey;
            TMessageBoard = data.TMessageBoard;
            MaxEntriesPerPlayer = data.MaxEntriesPerPlayer;
            CreatedEntriesPerPlayer = data.CreatedEntriesPerPlayer;
            IncludesPrizePool = data.IncludesPrizePool;
            EntryPaymentMethod = data.EntryPaymentMethod;
            EntryPrice = data.EntryPrice;
            TStamp = data.TStamp;
            DateCreated = data.DateCreated;
            LastUpdatedBy = data.LastUpdatedBy;
            Source = data.Source;
            Name = data.Name;
            TournamentName = data.TournamentName;
            TournamentDateTimeStart = data.TournamentDateTimeStart;
            GameTypeName = data.GameTypeName;
            Players = data.Players;
            LeaderTIdentityUserId = data.LeaderTIdentityUserId;
            IsPublic = data.IsPublic;
            IsSystem = data.IsSystem;
            IsTournamentStarted = data.IsTournamentStarted;
            IsEntryInputActive = data.IsEntryInputActive;
            EntryDateTimeStart = data.EntryDateTimeStart;
            EntryDateTimeEnd = data.EntryDateTimeEnd;
            IsOfficial = data.IsOfficial;
            LeaderTIdentityUserId = data.LeaderTIdentityUserId;
            ShortName = data.ShortName;
            OfficialTournamentPrizePool = data.OfficialTournamentPrizePool;
            GroupLeaderId = data.GroupLeaderId;
        }

        [Fetch]
        private void Fetch(Guid key, [Inject] IGroupToTournamentDal dal)
        {
            var data = dal.Fetch(key);
            using (BypassPropertyChecks)
                Csla.Data.DataMapper.Map(data, this, GroupToTournamentDTO.PropertyIgnoreList);
            BusinessRules.CheckRules();
        }

        [Fetch]
        private void Fetch(Guid key, Guid currentUserId, [Inject] IGroupToTournamentDal dal, [Inject] IChildDataPortal<EntryAction> entryActionPortal, [Inject] IOfficialTournamentToGameTypeDal officialTournamentToGameTypeDal)
        {
            var data = dal.Fetch(key);
            using (BypassPropertyChecks)
            {
                Csla.Data.DataMapper.Map(data, this, GroupToTournamentDTO.PropertyIgnoreList);

                var officialTournamentToGameTypeKey =
                    officialTournamentToGameTypeDal.Fetch(data.TGameTypeKey, data.TTournamentKey).Key ?? Guid.Empty;
                var tournamentForGroup = new TournamentForGroupDTO()
                {
                    UserKey = currentUserId,
                    GroupToTournamentKey = data.Key ?? Guid.Empty,
                    GameTypeKey = data.TGameTypeKey,
                    OfficialTournamentToGameTypeKey = officialTournamentToGameTypeKey
                };
                var entryAction = entryActionPortal.CreateChild(tournamentForGroup);
                LoadProperty(CreatedEntriesPerPlayerProperty, entryAction.CreatedEntriesForUser);
            }

            BusinessRules.CheckRules();
        }
        [Insert]
        private async Task InsertPublicGroupToTournament([Inject] IGroupToTournamentDal dal)
        {
            using (BypassPropertyChecks)
            {
                var data = new GroupToTournamentDTO()
                {
                    TTournamentKey = TTournamentKey,
                    TGameTypeKey = TGameTypeKey,
                    Name = Name,
                    IsPublic = IsPublic,
                    EntryPaymentMethod = EntryPaymentMethod,
                    EntryPrice = EntryPrice,
                    MaxEntriesPerPlayer = MaxEntriesPerPlayer,
                    IncludesPrizePool = IncludesPrizePool,
                    ShortName = ShortName ?? string.Empty,
                    CreatedBy = UserService.CurrentUserId(this.ApplicationContext).ToString(),
                    GroupLeaderId = GroupLeaderId.Equals(Guid.Empty) ? UserService.CurrentUserId(this.ApplicationContext) : GroupLeaderId,
                    IsOfficial = IsOfficial ?? false,
                    IsSystem = IsSystem ?? false,
                    IsTournamentStarted = IsTournamentStarted
                };

                var result = await dal.InsertAsync(data);
                Key = result.Key;
            }
        }

        [Update]
        private void Update([Inject] IGroupToTournamentDal dal)
        {
            using (BypassPropertyChecks)
            {
                var data = new GroupToTournamentDTO()
                {
                    Key = Key,
                    MaxEntriesPerPlayer = MaxEntriesPerPlayer,
                    IncludesPrizePool = IncludesPrizePool,
                    EntryPrice = EntryPrice,
                    EntryPaymentMethod = EntryPaymentMethod,
                    LastUpdatedBy = UserService.CurrentUserId(this.ApplicationContext).ToString(),
                };
                dal.UpdateAsync(data);
            }
        }
    }
}
