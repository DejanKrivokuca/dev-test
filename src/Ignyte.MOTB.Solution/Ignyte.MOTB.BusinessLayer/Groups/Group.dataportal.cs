using Csla;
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
        }

        [Create]
        private void Create()
        {
            Key = Guid.Empty;
            base.Child_Create();
        }

        [FetchChild]
        private void Fetch(GroupDTO data)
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
            IsExtendedSubscriptionActive = data.IsExtendedSubscriptionActive;
            IsSubscriptionExpireNotificationActive = data.IsSubscriptionExpireNotificationActive;
            DateCreated = data.DateCreated;
            Place = data.Place;
            AllActiveTournamentsPaid = data.AllActiveTournamentsPaid;
            NumberOfActiveTournaments = data.NumberOfActiveTournaments;
        }

        [Fetch]
        private void Fetch(Guid key, [Inject] IGroupDal dal)
        {
            var data = dal.Fetch(key);
            using (BypassPropertyChecks)
                Csla.Data.DataMapper.Map(data, this, ignoreList: ["TTournamentKey", "TGameTypeKey", "MaxEntriesPerPlayer"]);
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
                    IsExtendedSubscriptionActive = IsExtendedSubscriptionActive,
                    IsSubscriptionExpireNotificationActive = IsSubscriptionExpireNotificationActive,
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
                    IsExtendedSubscriptionActive = IsExtendedSubscriptionActive,
                    SubscriptionTStripePlanKey = SubscriptionTStripePlanKey,
                    IsSubscriptionExpireNotificationActive = IsSubscriptionExpireNotificationActive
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
                    IsExtendedSubscriptionActive = IsExtendedSubscriptionActive,
                    IsSubscriptionExpireNotificationActive = IsSubscriptionExpireNotificationActive,
                    SubscriptionTStripePlanKey = SubscriptionTStripePlanKey,
                    //GroupPricing = this.GroupPricing
                };
                await dal.UpdateAsync(item);
                Key = item.Key;
            }
        }
    }
}
