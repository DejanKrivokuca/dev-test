using System.ComponentModel.DataAnnotations;
using Csla;

namespace Ignyte.MOTB.BusinessLayer.StripePlans
{
    [Serializable]
    public partial class ReadOnlyStripePlanInfo : ReadOnlyBase<ReadOnlyStripePlanInfo>
    {
        public static readonly PropertyInfo<Guid> KeyProperty = RegisterProperty<Guid>(c => c.Key);
        public Guid Key
        {
            get => GetProperty(KeyProperty);
            private set => LoadProperty(KeyProperty, value);
        }

        public static readonly PropertyInfo<string> NameProperty = RegisterProperty<string>(c => c.Name);
        [Required]
        public string Name
        {
            get => GetProperty(NameProperty);
            private set => LoadProperty(NameProperty, value);
        }

        public static readonly PropertyInfo<string> DescriptionProperty = RegisterProperty<string>(c => c.Description);
        public string Description
        {
            get => GetProperty(DescriptionProperty);
            private set => LoadProperty(DescriptionProperty, value);
        }

        public static readonly PropertyInfo<string> StripeKeyProperty = RegisterProperty<string>(c => c.StripeKey);
        [Required]
        public string StripeKey
        {
            get => GetProperty(StripeKeyProperty);
            private set => LoadProperty(StripeKeyProperty, value);
        }

        public static readonly PropertyInfo<bool> IsSubscriptionProperty = RegisterProperty<bool>(c => c.IsSubscription);
        [Required]
        public bool IsSubscription
        {
            get => GetProperty(IsSubscriptionProperty);
            private set => LoadProperty(IsSubscriptionProperty, value);
        }

        public static readonly PropertyInfo<bool> IsSinglePaymentProperty = RegisterProperty<bool>(c => c.IsSinglePayment);
        [Required]
        public bool IsSinglePayment
        {
            get => GetProperty(IsSinglePaymentProperty);
            private set => LoadProperty(IsSinglePaymentProperty, value);
        }

        public static readonly PropertyInfo<bool> IsActiveProperty = RegisterProperty<bool>(c => c.IsActive);
        public bool IsActive
        {
            get => GetProperty(IsActiveProperty);
            private set => LoadProperty(IsActiveProperty, value);
        }
    }
}

