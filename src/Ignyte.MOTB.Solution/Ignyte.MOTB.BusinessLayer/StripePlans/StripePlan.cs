using System.ComponentModel.DataAnnotations;
using Csla;

namespace Ignyte.MOTB.BusinessLayer.StripePlans
{
    [Serializable]
    public partial class StripePlan : BusinessBase<StripePlan>
    {
        public static readonly PropertyInfo<Guid> KeyProperty = RegisterProperty<Guid>(c => c.Key);
        public Guid Key
        {
            get => GetProperty(KeyProperty);
            set => SetProperty(KeyProperty, value);
        }

        public static readonly PropertyInfo<string> NameProperty = RegisterProperty<string>(c => c.Name);
        [Required]
        public string Name
        {
            get => GetProperty(NameProperty);
            set => SetProperty(NameProperty, value);
        }

        public static readonly PropertyInfo<string> DescriptionProperty = RegisterProperty<string>(c => c.Description);
        public string Description
        {
            get => GetProperty(DescriptionProperty);
            set => SetProperty(DescriptionProperty, value);
        }

        public static readonly PropertyInfo<string> StripeKeyProperty = RegisterProperty<string>(c => c.StripeKey);
        [Required]
        public string StripeKey
        {
            get => GetProperty(StripeKeyProperty);
            set => SetProperty(StripeKeyProperty, value);
        }

        public static readonly PropertyInfo<bool> IsSubscriptionProperty = RegisterProperty<bool>(c => c.IsSubscription);
        [Required]
        public bool IsSubscription
        {
            get => GetProperty(IsSubscriptionProperty);
            set => SetProperty(IsSubscriptionProperty, value);
        }

        public static readonly PropertyInfo<bool> IsSinglePaymentProperty = RegisterProperty<bool>(c => c.IsSinglePayment);
        [Required]
        public bool IsSinglePayment
        {
            get => GetProperty(IsSinglePaymentProperty);
            set => SetProperty(IsSinglePaymentProperty, value);
        }

        public static readonly PropertyInfo<bool> IsActiveProperty = RegisterProperty<bool>(c => c.IsActive);
        public bool IsActive
        {
            get => GetProperty(IsActiveProperty);
            set => SetProperty(IsActiveProperty, value);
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

