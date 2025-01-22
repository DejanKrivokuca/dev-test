using System.ComponentModel.DataAnnotations;
using Csla;

namespace Ignyte.MOTB.BusinessLayer.GroupUserInvites
{
    [Serializable]
    public partial class GroupUserInvite : BusinessBase<GroupUserInvite>
    {
        public static readonly PropertyInfo<Guid> KeyProperty = RegisterProperty<Guid>(c => c.Key);
        public Guid Key
        {
            get => GetProperty(KeyProperty);
            set => SetProperty(KeyProperty, value);
        }

        public static readonly PropertyInfo<string> EmailProperty = RegisterProperty<string>(c => c.Email);
        [Required]
        public string Email
        {
            get => GetProperty(EmailProperty);
            set => SetProperty(EmailProperty, value);
        }

        public static readonly PropertyInfo<Guid?> TIdentityUserIdProperty = RegisterProperty<Guid?>(c => c.TIdentityUserId);
        public Guid? TIdentityUserId
        {
            get => GetProperty(TIdentityUserIdProperty);
            set => SetProperty(TIdentityUserIdProperty, value);
        }

        public static readonly PropertyInfo<Guid> TGroupKeyProperty = RegisterProperty<Guid>(c => c.TGroupKey);
        [Required]
        public Guid TGroupKey
        {
            get => GetProperty(TGroupKeyProperty);
            set => SetProperty(TGroupKeyProperty, value);
        }

        public static readonly PropertyInfo<DateTime> InvitationDateProperty = RegisterProperty<DateTime>(c => c.InvitationDate);
        public DateTime InvitationDate
        {
            get => GetProperty(InvitationDateProperty);
            set => SetProperty(InvitationDateProperty, value);
        }

        public static readonly PropertyInfo<bool> IsAcceptedProperty = RegisterProperty<bool>(c => c.IsAccepted);
        public bool IsAccepted
        {
            get => GetProperty(IsAcceptedProperty);
            set => SetProperty(IsAcceptedProperty, value);
        }

        public static readonly PropertyInfo<DateTime?> DateAcceptedProperty = RegisterProperty<DateTime?>(c => c.DateAccepted);
        public DateTime? DateAccepted
        {
            get => GetProperty(DateAcceptedProperty);
            set => SetProperty(DateAcceptedProperty, value);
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

        public static readonly PropertyInfo<int> TotalNumberProperty = RegisterProperty<int>(c => c.TotalNumber);
        public int TotalNumber
        {
            get => GetProperty(TotalNumberProperty);
            set => SetProperty(TotalNumberProperty, value);
        }

        [Create, RunLocal]
        private void Create()
        {
            Key = Guid.Empty;
            base.Child_Create();
        }
    }
}

