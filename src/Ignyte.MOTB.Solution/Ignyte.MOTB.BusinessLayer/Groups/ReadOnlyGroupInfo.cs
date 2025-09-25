using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography.X509Certificates;
using Csla;
using Ignyte.MOTB.DataAccess.Groups;

namespace Ignyte.MOTB.BusinessLayer.Groups
{
    [Serializable]
    public partial class ReadOnlyGroupInfo : ReadOnlyBase<ReadOnlyGroupInfo>
    {
        public static readonly PropertyInfo<Guid> KeyProperty = RegisterProperty<Guid>(c => c.Key);

        public Guid? Key
        {
            get => GetProperty(KeyProperty);
            private set => LoadProperty(KeyProperty, value);
        }

        public static readonly PropertyInfo<Guid> SubscrptionTStripePlanKeyProperty = RegisterProperty<Guid>(c => c.SubscrptionTStripePlanKey);

        public Guid? SubscrptionTStripePlanKey
        {
            get => GetProperty(SubscrptionTStripePlanKeyProperty);
            private set => LoadProperty(SubscrptionTStripePlanKeyProperty, value);
        }

        public static readonly PropertyInfo<string> NameProperty = RegisterProperty<string>(c => c.Name);

        public string Name
        {
            get => GetProperty(NameProperty);
            private set => LoadProperty(NameProperty, value);
        }

        public static readonly PropertyInfo<bool> IsPublicProperty = RegisterProperty<bool>(c => c.IsPublic);

        public bool? IsPublic
        {
            get => GetProperty(IsPublicProperty);
            private set => LoadProperty(IsPublicProperty, value);
        }

        public static readonly PropertyInfo<bool> IsOfficialProperty = RegisterProperty<bool>(c => c.IsOfficial);

        public bool? IsOfficial
        {
            get => GetProperty(IsOfficialProperty);
            private set => LoadProperty(IsOfficialProperty, value);
        }

        public static readonly PropertyInfo<bool> IsSystemProperty = RegisterProperty<bool>(c => c.IsSystem);

        public bool? IsSystem
        {
            get => GetProperty(IsSystemProperty);
            private set => LoadProperty(IsSystemProperty, value);
        }

        public static readonly PropertyInfo<string?> ShortNameProperty = RegisterProperty<string?>(c => c.ShortName);

        public string? ShortName
        {
            get => GetProperty(ShortNameProperty);
            private set => LoadProperty(ShortNameProperty, value);
        }

        public static readonly PropertyInfo<bool> IsSubscriptionActiveProperty = RegisterProperty<bool>(c => c.IsSubscriptionActive);
        public bool IsSubscriptionActive
        {
            get => GetProperty(IsSubscriptionActiveProperty);
            private set => LoadProperty(IsSubscriptionActiveProperty, value);
        }

        public static readonly PropertyInfo<bool> IsExtendedSubscriptionActiveProperty = RegisterProperty<bool>(c => c.IsExtendedSubscriptionActive);
        public bool IsExtendedSubscriptionActive
        {
            get => GetProperty(IsExtendedSubscriptionActiveProperty);
            private set => LoadProperty(IsExtendedSubscriptionActiveProperty, value);
        }

        public static readonly PropertyInfo<bool> IsSubscriptionExpireNotificationActiveProperty = RegisterProperty<bool>(c => c.IsSubscriptionExpireNotificationActive);
        public bool IsSubscriptionExpireNotificationActive
        {
            get => GetProperty(IsSubscriptionExpireNotificationActiveProperty);
            private set => LoadProperty(IsSubscriptionExpireNotificationActiveProperty, value);
        }

        public static readonly PropertyInfo<bool> AllActiveTournamentsPaidProperty = RegisterProperty<bool>(c => c.AllActiveTournamentsPaid);
        public bool AllActiveTournamentsPaid
        {
            get => GetProperty(AllActiveTournamentsPaidProperty);
            private set => LoadProperty(AllActiveTournamentsPaidProperty, value);
        }

        public static readonly PropertyInfo<int> NumberOfActiveTournamentsProperty = RegisterProperty<int>(c => c.NumberOfActiveTournaments);

        public int NumberOfActiveTournaments
        {
            get => GetProperty(NumberOfActiveTournamentsProperty);
            private set => LoadProperty(NumberOfActiveTournamentsProperty, value);
        }
    }
}
