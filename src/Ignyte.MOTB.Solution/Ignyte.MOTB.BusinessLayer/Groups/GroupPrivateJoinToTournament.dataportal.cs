using Csla;
using Ignyte.MOTB.DataAccess.Groups;
using Ignyte.MOTB.BusinessLayer.Rules;
using Ignyte.MOTB.BusinessLayer.Service;

namespace Ignyte.MOTB.BusinessLayer.Groups
{
    public partial class GroupPrivateJoinToTournament
    {
        protected override void AddBusinessRules()
        {
            base.AddBusinessRules();
            //BusinessRules.AddRule(new InfoText(NameProperty, "Group name (required)"));
            //BusinessRules.AddRule(new CheckCase(NameProperty));
            //BusinessRules.AddRule(new NoZAllowed(NameProperty));
            BusinessRules.AddRule(new LetterCountRule(NameProperty, NameLengthProperty));
        }

        [Create]
        private void Create()
        {
            Key = Guid.Empty;
            base.Child_Create();
        }

        [Insert]
        private async Task InsertPrivateGroupJoinToTournament([Inject] IGroupDal dal)
        {
            using (BypassPropertyChecks)
            {
                var data = new GroupDTO()
                {
                    Name = Name,
                    IsPublic = IsPublic ?? false,
                    IsOfficial = IsOfficial,
                    IsSystem = IsSystem,
                    ShortName = ShortName ?? string.Empty,
                    CreatedBy = CreatedBy,
                    IsSubscriptionActive = IsSubscriptionActive,
                    IsExtendedSubscriptionActive = IsExtendedSubscriptionActive,
                    IsSubscriptionExpireNotificationActive = IsSubscriptionExpireNotificationActive,
                    LeaderTIdentityUserId = LeaderTIdentityUserId.Equals(Guid.Empty) ? 
                        UserService.CurrentUserId(this.ApplicationContext) : LeaderTIdentityUserId,
                    SubscriptionTStripePlanKey = SubscriptionTStripePlanKey,
                    TTournamentKey = TTournamentKey,
                    TGameTypeKey = TGameTypeKey,
                    MaxEntriesPerPlayer = MaxEntriesPerPlayer,

                };
                var result = await dal.InsertPrivateGroupJoinToTournamentAsync(data);
                Key = result.Key;
            }
        }
    }
}
