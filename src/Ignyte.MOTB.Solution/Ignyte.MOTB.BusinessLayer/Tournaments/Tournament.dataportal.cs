using Csla;
using Csla.Data;
using Csla.Rules.CommonRules;
using Ignyte.MOTB.BusinessLayer.Rules;
using Ignyte.MOTB.BusinessLayer.TournamentToTeams;
using Ignyte.MOTB.DataAccess.Tournaments;

namespace Ignyte.MOTB.BusinessLayer.Tournaments
{
    public partial class Tournament
    {
        protected override void AddBusinessRules()
        {
            base.AddBusinessRules();

            BusinessRules.AddRule(new Required(NameProperty) {MessageText = $"{NameProperty.FriendlyName} required"});
            BusinessRules.AddRule(new MaxLength(NameProperty,100) {Priority = 1, MessageText = "{0} cannot be longer than {1} chars"});

            BusinessRules.AddRule(new  ValidDateRule(DateTimeStartProperty) {Priority = 1});
            BusinessRules.AddRule(new  ValidObjectKeyRule(TSportKeyProperty));
            BusinessRules.AddRule(new  ValidObjectKeyRule(TBracketSizeKeyProperty));
        }

        [FetchChild]
        private void FetchChild
            (TournamentDTO data,  [Inject] IChildDataPortalFactory childPortalFactory)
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
            LoadProperty(TournamentToTeamItemsProperty, childDataPortal.FetchChild(data.Key));
            GameType = data.GameType;
            TotalEntryCount = data.TotalEntryCount;
            DistinctUserCount = data.DistinctUserCount;
    }

        [Fetch]
        private void Fetch(Guid key, [Inject] ITournamentDal dal,  [Inject] IChildDataPortalFactory childPortalFactory)
        {
            var data = dal.Fetch(key);
            using (BypassPropertyChecks)
            {
                DataMapper.Map(data, this, ignoreList: "TournamentToTeamList");

                var childDataPortal = childPortalFactory.GetPortal<TournamentToTeamList>();
                LoadProperty(TournamentToTeamItemsProperty, childDataPortal.FetchChild(data.Key));
            }
        }

        [Insert]
        private async Task Insert([Inject] ITournamentDal dal)
        {
            using (BypassPropertyChecks)
            {
                        var data = new TournamentDTO()
                        {
                            Name = Name,
                            DateTimeStart = DateTimeStart,
                            DateTimeEnd = DateTimeEnd,
                            Year = Year,
                            TSportKey = TSportKey,
                            TBracketSizeKey = TBracketSizeKey,
                            MaxEntriesPerPlayer = MaxEntriesPerPlayer,
                        };
                        var result = await dal.InsertAsync(data);
                MasterTBracketKey = result.MasterTBracketKey;
                Key = result.Key;
                await FieldManager.UpdateChildrenAsync(this);
            }
        }

        [Update]
        private void Update([Inject] ITournamentDal dal)
        {
            using (BypassPropertyChecks)
            {
                var data = new TournamentDTO()
                {
                    Key = Key,
                    Name = Name,
                    DateTimeStart = DateTimeStart,
                    DateTimeEnd = DateTimeEnd,
                    Year = Year,
                    TSportKey = TSportKey,
                    MasterTBracketKey = MasterTBracketKey,
                    TBracketSizeKey = TBracketSizeKey,
                    MaxEntriesPerPlayer = MaxEntriesPerPlayer,
                };
                dal.UpdateAsync(data);

                FieldManager.UpdateChildren(this);
            }
        }

        [DeleteSelf]
        private void DeleteSelf([Inject] ITournamentDal dal)
        {
            Delete(ReadProperty(KeyProperty), dal);
        }

        [Delete]
        private void Delete(Guid key, [Inject] ITournamentDal dal)
        {
            FieldManager.UpdateChildren(this);
            dal.DeleteAsync(key);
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
                    Year = Year,
                    TSportKey = TSportKey,
                    MasterTBracketKey = MasterTBracketKey,
                    TBracketSizeKey = TBracketSizeKey,
                    MaxEntriesPerPlayer = MaxEntriesPerPlayer,
                    //TournamentToTeamList = TournamentToTeamList
                };
                await dal.UpdateAsync(item);
                Key = item.Key;
            }
        }
    }
}
