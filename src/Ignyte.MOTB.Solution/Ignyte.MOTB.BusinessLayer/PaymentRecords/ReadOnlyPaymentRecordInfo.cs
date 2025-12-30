using Csla;

using Ignyte.MOTB.DataAccess.PaymentRecords;

using System.ComponentModel.DataAnnotations;

namespace Ignyte.MOTB.BusinessLayer.PaymentRecords
{
    [Serializable]
    public partial class ReadOnlyPaymentRecordInfo : ReadOnlyBase<ReadOnlyPaymentRecordInfo>
    {
        public static readonly PropertyInfo<Guid> KeyProperty = RegisterProperty<Guid>(c => c.Key);
        public Guid? Key
        {
            get => GetProperty(KeyProperty);
            private set => LoadProperty(KeyProperty, value);
        }

        public static readonly PropertyInfo<Guid> TIdentityUserIdProperty = RegisterProperty<Guid>(c => c.TIdentityUserId, friendlyName: "User id");
        [Required]
        public Guid TIdentityUserId
        {
            get => GetProperty(TIdentityUserIdProperty);
            private set => LoadProperty(TIdentityUserIdProperty, value);
        }

        public static readonly PropertyInfo<Guid> TGroupKeyProperty = RegisterProperty<Guid>(c => c.TGroupKey, friendlyName: "Group key");
        [Required]
        public Guid TGroupKey
        {
            get => GetProperty(TGroupKeyProperty);
            private set => LoadProperty(TGroupKeyProperty, value);
        }

        public static readonly PropertyInfo<Guid?> TTournamentKeyProperty = RegisterProperty<Guid?>(c => c.TTournamentKey, friendlyName: "Tournament key");

        public Guid? TTournamentKey
        {
            get => GetProperty(TTournamentKeyProperty);
            private set => LoadProperty(TTournamentKeyProperty, value);
        }

        // NEW: Direct link to TGroupToTournament
        public static readonly PropertyInfo<Guid?> TGroupToTournamentKeyProperty =
            RegisterProperty<Guid?>(c => c.TGroupToTournamentKey);
        /// <summary>
        /// Direct link to TGroupToTournament.
        /// </summary>
        public Guid? TGroupToTournamentKey
        {
            get => GetProperty(TGroupToTournamentKeyProperty);
            private set => LoadProperty(TGroupToTournamentKeyProperty, value);
        }

        // NEW: GTT Tournament Key (from JOIN)
        public static readonly PropertyInfo<Guid?> GTT_TTournamentKeyProperty =
            RegisterProperty<Guid?>(c => c.GTT_TTournamentKey);
        public Guid? GTT_TTournamentKey
        {
            get => GetProperty(GTT_TTournamentKeyProperty);
            private set => LoadProperty(GTT_TTournamentKeyProperty, value);
        }

        // NEW: GTT GameType Key (from JOIN)
        public static readonly PropertyInfo<Guid?> GTT_TGameTypeKeyProperty =
            RegisterProperty<Guid?>(c => c.GTT_TGameTypeKey);
        public Guid? GTT_TGameTypeKey
        {
            get => GetProperty(GTT_TGameTypeKeyProperty);
            private set => LoadProperty(GTT_TGameTypeKeyProperty, value);
        }

        public static readonly PropertyInfo<Guid> TStripePlanKeyProperty = RegisterProperty<Guid>(c => c.TStripePlanKey, friendlyName: "Stripe plan key");
        [Required]
        public Guid TStripePlanKey
        {
            get => GetProperty(TStripePlanKeyProperty);
            private set => LoadProperty(TStripePlanKeyProperty, value);
        }

        public static readonly PropertyInfo<PaymentType> PaymentTypeProperty = RegisterProperty<PaymentType>(c => c.PaymentType, friendlyName: "Payment type");
        [Required]
        public PaymentType PaymentType
        {
            get => GetProperty(PaymentTypeProperty);
            private set => LoadProperty(PaymentTypeProperty, value);
        }

        public static readonly PropertyInfo<string> StripeIdProperty = RegisterProperty<string>(c => c.StripeId, friendlyName: "Stripe id");
        [Required]
        public string StripeId
        {
            get => GetProperty(StripeIdProperty);
            private set => LoadProperty(StripeIdProperty, value);
        }

        public static readonly PropertyInfo<string> StripeStatusProperty = RegisterProperty<string>(c => c.StripeStatus, friendlyName: "Stripe status");
        [Required]
        public string StripeStatus
        {
            get => GetProperty(StripeStatusProperty);
            private set => LoadProperty(StripeStatusProperty, value);
        }

        public static readonly PropertyInfo<decimal> StripeAmountProperty = RegisterProperty<decimal>(c => c.StripeAmount, friendlyName: "Stripe amount");

        public decimal StripeAmount
        {
            get => GetProperty(StripeAmountProperty);
            private set => LoadProperty(StripeAmountProperty, value);
        }

        public static readonly PropertyInfo<bool> WasSuccessProperty = RegisterProperty<bool>(c => c.WasSuccess, friendlyName: "Was success");
        [Required]
        public bool WasSuccess
        {
            get => GetProperty(WasSuccessProperty);
            private set => LoadProperty(WasSuccessProperty, value);
        }

        public static readonly PropertyInfo<DateTime> DateTimePurchasedProperty = RegisterProperty<DateTime>(c => c.DateTimePurchased, friendlyName: "Timestamp of purchase");
        public DateTime DateTimePurchased
        {
            get => GetProperty(DateTimePurchasedProperty);
            private set => LoadProperty(DateTimePurchasedProperty, value);
        }

        public static readonly PropertyInfo<DateTime?> SubscriptionValidToProperty = RegisterProperty<DateTime?>(c => c.SubscriptionValidTo);
        public DateTime? SubscriptionValidTo
        {
            get => GetProperty(SubscriptionValidToProperty);
            private set => LoadProperty(SubscriptionValidToProperty, value);
        }

        public static readonly PropertyInfo<string> FullUserNameProperty = RegisterProperty<string>(c => c.FullUserName, friendlyName: "Full user name");
        public string FullUserName
        {
            get => GetProperty(FullUserNameProperty);
            private set => LoadProperty(FullUserNameProperty, value);
        }

        public static readonly PropertyInfo<string> GroupNameProperty = RegisterProperty<string>(c => c.GroupName, friendlyName: "Group name");
        public string GroupName
        {
            get => GetProperty(GroupNameProperty);
            private set => LoadProperty(GroupNameProperty, value);
        }

        public static readonly PropertyInfo<string> TournamentNameProperty = RegisterProperty<string>(c => c.TournamentName, friendlyName: "Tournament name");
        public string TournamentName
        {
            get => GetProperty(TournamentNameProperty);
            private set => LoadProperty(TournamentNameProperty, value);
        }
    }
}

