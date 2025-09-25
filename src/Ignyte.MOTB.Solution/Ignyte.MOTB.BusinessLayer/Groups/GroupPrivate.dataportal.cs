using Csla;
using Ignyte.MOTB.DataAccess.Groups;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ignyte.MOTB.BusinessLayer.Rules;
using Ignyte.MOTB.BusinessLayer.Service;

namespace Ignyte.MOTB.BusinessLayer.Groups
{
    public partial class GroupPrivate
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
        private async Task InsertPrivateGroup([Inject] IGroupDal dal)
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
                    SubscriptionTStripePlanKey = SubscrptionTStripePlanKey,

                };
                var result = await dal.InsertPrivateGroupAsync(data);
                Key = result.Key;
            }
        }
    }
}
