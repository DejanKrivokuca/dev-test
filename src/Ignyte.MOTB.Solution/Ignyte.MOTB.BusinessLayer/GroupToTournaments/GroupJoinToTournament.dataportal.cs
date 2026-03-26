using Csla;
using Ignyte.MOTB.BusinessLayer.Rules;
using Ignyte.MOTB.BusinessLayer.Service;
using Ignyte.MOTB.DataAccess.GroupToTournaments;

namespace Ignyte.MOTB.BusinessLayer.GroupToTournaments
{
    public partial class GroupJoinToTournament
    {
        protected override void AddBusinessRules()
        {
            base.AddBusinessRules();
            BusinessRules.AddRule(new ValidObjectKeyRule(TTournamentKeyProperty));
            BusinessRules.AddRule(new ValidObjectKeyRule(TGameTypeKeyProperty));
            BusinessRules.AddRule(new ValidNonZeroObjectRule(MaxEntriesPerPlayerProperty));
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
            MaxEntriesPerPlayer = data.MaxEntriesPerPlayer;
            IncludesPrizePool = data.IncludesPrizePool;
            EntryPaymentMethod = data.EntryPaymentMethod;
            EntryPrice = data.EntryPrice;
            IncludesPrizePool = data.IncludesPrizePool;
            Name = data.Name;
            TournamentName = data.TournamentName;
            GameTypeName = data.GameTypeName;
        }

        [Fetch]
        private void Fetch(Guid key, [Inject] IGroupToTournamentDal dal)
        {
            var data = dal.Fetch(key);
            using (BypassPropertyChecks)
                Csla.Data.DataMapper.Map(data, this, GroupToTournamentDTO.PropertyIgnoreList);
            BusinessRules.CheckRules();
        }

        [Insert]
        private async Task Insert([Inject] IGroupToTournamentDal dal)
        {
            using (BypassPropertyChecks)
            {
                var data = new GroupToTournamentDTO()
                {
                    TGroupKey = TGroupKey,
                    TTournamentKey = TTournamentKey,
                    TGameTypeKey = TGameTypeKey,
                    MaxEntriesPerPlayer = MaxEntriesPerPlayer,
                    IncludesPrizePool = IncludesPrizePool,
                    EntryPrice = EntryPrice,
                    EntryPaymentMethod = EntryPaymentMethod,
                    GroupLeaderId = UserService.CurrentUserId(this.ApplicationContext),
                    CreatedBy = UserService.CurrentUserId(this.ApplicationContext).ToString()
                };
                var result = await dal.InsertGroupToTournamentAsync(data);
                Key = result.Key;
            }
        }
    }
}
