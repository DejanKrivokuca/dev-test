using System.ComponentModel.DataAnnotations;
using Csla;
using Ignyte.MOTB.DataAccess.PaymentRecords;

namespace Ignyte.MOTB.BusinessLayer.PaymentRecords
{
    [Serializable]
    public partial class PaymentRecord : BusinessBase<PaymentRecord>
    {
        public static readonly PropertyInfo<Guid> KeyProperty = RegisterProperty<Guid>(c => c.Key);
        public Guid? Key
        {
            get => GetProperty(KeyProperty);
            set => SetProperty(KeyProperty, value);
        }

        public static readonly PropertyInfo<Guid> TIdentityUserIdProperty = RegisterProperty<Guid>(c => c.TIdentityUserId, friendlyName:"User id");
        [Required]
        public Guid TIdentityUserId
        {
            get => GetProperty(TIdentityUserIdProperty);
            set => SetProperty(TIdentityUserIdProperty, value);
        }

        public static readonly PropertyInfo<Guid> TGroupKeyProperty = RegisterProperty<Guid>(c => c.TGroupKey, friendlyName:"Group key");
        [Required]
        public Guid TGroupKey
        {
            get => GetProperty(TGroupKeyProperty);
            set => SetProperty(TGroupKeyProperty, value);
        }

        public static readonly PropertyInfo<Guid?> TTournamentKeyProperty = RegisterProperty<Guid?>(c => c.TTournamentKey, friendlyName:"Tournament key");

        public Guid? TTournamentKey
        {
            get => GetProperty(TTournamentKeyProperty);
            set => SetProperty(TTournamentKeyProperty, value);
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
            set => SetProperty(TGroupToTournamentKeyProperty, value);
        }

        // NEW: GTT Tournament Key (from JOIN)
        public static readonly PropertyInfo<Guid?> GTT_TTournamentKeyProperty =
            RegisterProperty<Guid?>(c => c.GTT_TTournamentKey);
        public Guid? GTT_TTournamentKey
        {
            get => GetProperty(GTT_TTournamentKeyProperty);
            set => SetProperty(GTT_TTournamentKeyProperty, value);
        }

        // NEW: GTT GameType Key (from JOIN)
        public static readonly PropertyInfo<Guid?> GTT_TGameTypeKeyProperty =
            RegisterProperty<Guid?>(c => c.GTT_TGameTypeKey);
        public Guid? GTT_TGameTypeKey
        {
            get => GetProperty(GTT_TGameTypeKeyProperty);
            set => SetProperty(GTT_TGameTypeKeyProperty, value);
        }

        public static readonly PropertyInfo<Guid> TStripePlanKeyProperty = RegisterProperty<Guid>(c => c.TStripePlanKey, friendlyName:"Stripe plan key");
        [Required]
        public Guid TStripePlanKey
        {
            get => GetProperty(TStripePlanKeyProperty);
            set => SetProperty(TStripePlanKeyProperty, value);
        }

        public static readonly PropertyInfo<PaymentType> PaymentTypeProperty = RegisterProperty<PaymentType>(c => c.PaymentType, friendlyName:"Payment type");
        [Required]
        public PaymentType PaymentType
        {
            get => GetProperty(PaymentTypeProperty);
            set => SetProperty(PaymentTypeProperty, value);
        }

        public static readonly PropertyInfo<string> StripeIdProperty = RegisterProperty<string>(c => c.StripeId, friendlyName:"Stripe id");
        [Required]
        public string StripeId
        {
            get => GetProperty(StripeIdProperty);
            set => SetProperty(StripeIdProperty, value);
        }

        public static readonly PropertyInfo<string> StripeStatusProperty = RegisterProperty<string>(c => c.StripeStatus, friendlyName:"Stripe status");
        [Required]
        public string StripeStatus
        {
            get => GetProperty(StripeStatusProperty);
            set => SetProperty(StripeStatusProperty, value);
        }

        public static readonly PropertyInfo<decimal> StripeAmountProperty = RegisterProperty<decimal>(c => c.StripeAmount, friendlyName: "Stripe amount");

        public decimal StripeAmount
        {
            get => GetProperty(StripeAmountProperty);
            set => SetProperty(StripeAmountProperty, value);
        }

        public static readonly PropertyInfo<bool> WasSuccessProperty = RegisterProperty<bool>(c => c.WasSuccess, friendlyName:"Was success");
        [Required]
        public bool WasSuccess
        {
            get => GetProperty(WasSuccessProperty);
            set => SetProperty(WasSuccessProperty, value);
        }

        public static readonly PropertyInfo<DateTime> DateTimePurchasedProperty = RegisterProperty<DateTime>(c => c.DateTimePurchased, friendlyName:"Timestamp of purchase");
        public DateTime DateTimePurchased
        {
            get => GetProperty(DateTimePurchasedProperty);
            set => SetProperty(DateTimePurchasedProperty, value);
        }

        public static readonly PropertyInfo<DateTime?> SubscriptionValidToProperty = RegisterProperty<DateTime?>(c => c.SubscriptionValidTo);
        public DateTime? SubscriptionValidTo
        {
            get => GetProperty(SubscriptionValidToProperty);
            set => SetProperty(SubscriptionValidToProperty, value);
        }

        public static readonly PropertyInfo<string> FullUserNameProperty = RegisterProperty<string>(c => c.FullUserName, friendlyName: "Full user name");
        public string FullUserName
        {
            get => GetProperty(FullUserNameProperty);
            set => SetProperty(FullUserNameProperty, value);
        }

        public static readonly PropertyInfo<string> GroupNameProperty = RegisterProperty<string>(c => c.GroupName, friendlyName: "Group name");
        public string GroupName
        {
            get => GetProperty(GroupNameProperty);
            set => SetProperty(GroupNameProperty, value);
        }

        public static readonly PropertyInfo<string> TournamentNameProperty = RegisterProperty<string>(c => c.TournamentName, friendlyName: "Tournament name");
        public string TournamentName
        {
            get => GetProperty(TournamentNameProperty);
            set => SetProperty(TournamentNameProperty, value);
        }

        public static readonly PropertyInfo<string> CreatedByProperty = RegisterProperty<string>(c => c.CreatedBy, friendlyName: "Created by");
        [StringLength(50, ErrorMessage = "CreatedBy must not exceed 50 characters.")]
        public string CreatedBy
        {
            get => GetProperty(CreatedByProperty);
            set => SetProperty(CreatedByProperty, value);
        }

        public static readonly PropertyInfo<string?> LastUpdatedByProperty =
            RegisterProperty<string?>(c => c.LastUpdatedBy, friendlyName: "Last updated by");
        [StringLength(50, ErrorMessage = "LastUpdatedBy must not exceed 50 characters.")]
        public string? LastUpdatedBy
        {
            get => GetProperty(LastUpdatedByProperty);
            set => SetProperty(LastUpdatedByProperty, value);
        }



        [Create, RunLocal]
        private void Create()
        {
            Key = Guid.Empty;
            base.Child_Create();
        }
    }
}

