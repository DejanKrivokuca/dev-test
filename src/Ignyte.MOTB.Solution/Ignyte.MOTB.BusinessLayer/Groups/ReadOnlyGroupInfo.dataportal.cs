using Csla;
using Ignyte.MOTB.DataAccess.Groups;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ignyte.MOTB.BusinessLayer.Groups
{
    public partial class ReadOnlyGroupInfo
    {
        [FetchChild]
        private void Fetch(GroupDTO data)
        {
            Key = data.Key;
            Name = data.Name;
            IsPublic = data.IsPublic;
            IsOfficial = data.IsOfficial;
            IsSystem = data.IsSystem;
            ShortName = data.ShortName;
            SubscrptionTStripePlanKey = data.SubscriptionTStripePlanKey;
            IsSubscriptionActive = data.IsSubscriptionActive;
            IsExtendedSubscriptionActive = data.IsExtendedSubscriptionActive;
            IsSubscriptionExpireNotificationActive = data.IsSubscriptionExpireNotificationActive;
            AllActiveTournamentsPaid = data.AllActiveTournamentsPaid;
            NumberOfActiveTournaments = data.NumberOfActiveTournaments;
        }
    }
}
