using Csla;
using Ignyte.MOTB.BusinessLayer.GroupToTournaments;
using Ignyte.MOTB.BusinessLayer.Rules;
using Ignyte.MOTB.BusinessLayer.Service;
using Ignyte.MOTB.DataAccess.Groups;

namespace Ignyte.MOTB.BusinessLayer.Groups
{
    public partial class Group
    {
        protected override void AddBusinessRules()
        {
            base.AddBusinessRules();
            BusinessRules.AddRule(new LetterCountRule(NameProperty, NameLengthProperty));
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
        private void Fetch(GroupDTO data, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            Key = data.Key;
            LeaderTIdentityUserId = data.LeaderTIdentityUserId;
            SubscriptionTStripePlanKey = data.SubscriptionTStripePlanKey;
            MessageBoardKey = data.MessageBoardKey;
            Name = data.Name;
            IsPublic = data.IsPublic;
            ShortName = data.ShortName;
            NumberOfMembers = data.NumberOfMembers;
            NumberOfTournaments = data.NumberOfTournaments;
            TournamentName = data.TournamentName;
            TournamentEntryPrice = data.TournamentEntryPrice;
            IsOfficial = data.IsOfficial;
            IsSystem = data.IsSystem;
            IsSubscriptionActive = data.IsSubscriptionActive;
            IsSubscriptionExpired = data.IsSubscriptionExpired;
            DateCreated = data.DateCreated;
            Place = data.Place;
            AllActiveTournamentsPaid = data.AllActiveTournamentsPaid;
            AllActiveTournamentsPerGameTypePaid = data.AllActiveTournamentsPerGameTypePaid;
            NumberOfActiveTournaments = data.NumberOfActiveTournaments;

            // Load child collection using CSLA pattern (like Tournament.dataportal.cs)
            if (data.Key.HasValue)
            {
                var childDataPortal = childPortalFactory.GetPortal<UnpaidGroupToTournamentList>();
                LoadProperty(UnpaidGroupToTournamentsProperty, childDataPortal.FetchChild(data.Key.Value));
            }
        }

        [Fetch]
        private void Fetch(Guid key, [Inject] IGroupDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            var data = dal.Fetch(key);
            using (BypassPropertyChecks)
            {
                Csla.Data.DataMapper.Map(data, this, ignoreList: ["TTournamentKey", "TGroupToTournamentKey", "TGameTypeKey", "MaxEntriesPerPlayer"]);

                // Load child collection using CSLA pattern (like Tournament.dataportal.cs)
                var childDataPortal = childPortalFactory.GetPortal<UnpaidGroupToTournamentList>();
                LoadProperty(UnpaidGroupToTournamentsProperty, childDataPortal.FetchChild(key));
            }
            BusinessRules.CheckRules();
        }

        [Insert]
        private async Task Insert([Inject] IGroupDal dal)
        {
            using (BypassPropertyChecks)
            {
                var data = new GroupDTO()
                {
                    Name = Name,
                    IsPublic = IsPublic,
                    ShortName = ShortName ?? string.Empty,
                    IsOfficial = IsOfficial,
                    IsSystem = IsSystem,
                    CreatedBy = CreatedBy,
                    IsSubscriptionActive = IsSubscriptionActive,
                    LeaderTIdentityUserId = UserService.CurrentUserId(this.ApplicationContext),
                    SubscriptionTStripePlanKey = Guid.Empty,
                };
                var result = await dal.InsertAsync(data);
                Key = result.Key;
            }
        }

        [Update]
        private void Update([Inject] IGroupDal dal)
        {
            using (BypassPropertyChecks)
            {
                var data = new GroupDTO()
                {
                    Key = Key,
                    Name = Name,
                    IsPublic = IsPublic,
                    ShortName = ShortName ?? string.Empty,
                    LastUpdatedBy = LastUpdatedBy,
                    IsOfficial = IsOfficial,
                    IsSystem = IsSystem,
                    IsSubscriptionActive = IsSubscriptionActive,
                    SubscriptionTStripePlanKey = SubscriptionTStripePlanKey
                };
                dal.UpdateAsync(data);
            }
        }

        [DeleteSelf]
        private void DeleteSelf([Inject] IGroupDal dal)
        {
            Delete(ReadProperty(KeyProperty), dal);
        }

        [Delete]
        private void Delete(Guid key, [Inject] IGroupDal dal)
        {
            dal.DeleteAsync(key);
        }

        [DeleteSelfChild]
        private async Task DeleteSelfChild([Inject] IGroupDal dal)
        {
            using (BypassPropertyChecks)
            {
                if (Key is not null) await dal.DeleteAsync(Key.Value);
            }
        }

        [UpdateChild]
        private async Task UpdateChild([Inject] IGroupDal dal)
        {
            using (BypassPropertyChecks)
            {
                var item = new GroupDTO()
                {
                    Key = Key,
                    Name = Name,
                    IsPublic = IsPublic,
                    ShortName = ShortName ?? string.Empty,
                    IsOfficial = IsOfficial,
                    IsSystem = IsSystem,
                    LastUpdatedBy = LastUpdatedBy,
                    IsSubscriptionActive = IsSubscriptionActive,
                    SubscriptionTStripePlanKey = SubscriptionTStripePlanKey,
                    //GroupPricing = this.GroupPricing
                };
                await dal.UpdateAsync(item);
                Key = item.Key;
            }
        }
    }
}
