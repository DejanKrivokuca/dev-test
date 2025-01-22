using System.ComponentModel.DataAnnotations;
using Csla;

namespace Ignyte.MOTB.BusinessLayer.GroupUserInvites
{
    [Serializable]
    public partial class ReadOnlyGroupUserInviteInfo : ReadOnlyBase<ReadOnlyGroupUserInviteInfo>
    {
        public static readonly PropertyInfo<Guid> KeyProperty = RegisterProperty<Guid>(c => c.Key);
        public Guid Key
        {
            get => GetProperty(KeyProperty);
            private set => LoadProperty(KeyProperty, value);
        }

        public static readonly PropertyInfo<string> EmailProperty = RegisterProperty<string>(c => c.Email);
        [Required]
        public string Email
        {
            get => GetProperty(EmailProperty);
            private set => LoadProperty(EmailProperty, value);
        }

        public static readonly PropertyInfo<Guid?> TIdentityUserIdProperty = RegisterProperty<Guid?>(c => c.TIdentityUserId);
        public Guid? TIdentityUserId
        {
            get => GetProperty(TIdentityUserIdProperty);
            private set => LoadProperty(TIdentityUserIdProperty, value);
        }

        public static readonly PropertyInfo<Guid> TGroupKeyProperty = RegisterProperty<Guid>(c => c.TGroupKey);
        [Required]
        public Guid TGroupKey
        {
            get => GetProperty(TGroupKeyProperty);
            private set => LoadProperty(TGroupKeyProperty, value);
        }

        public static readonly PropertyInfo<DateTime> InvitationDateProperty = RegisterProperty<DateTime>(c => c.InvitationDate);
        public DateTime InvitationDate
        {
            get => GetProperty(InvitationDateProperty);
            private set => LoadProperty(InvitationDateProperty, value);
        }

        public static readonly PropertyInfo<int> TotalNumberProperty = RegisterProperty<int>(c => c.TotalNumber);
        public int TotalNumber
        {
            get => GetProperty(TotalNumberProperty);
            private set => LoadProperty(TotalNumberProperty, value);
        }

        public static readonly PropertyInfo<bool> IsAcceptedProperty = RegisterProperty<bool>(c => c.IsAccepted);
        public bool IsAccepted
        {
            get => GetProperty(IsAcceptedProperty);
            private set => LoadProperty(IsAcceptedProperty, value);
        }

        public static readonly PropertyInfo<DateTime?> DateAcceptedProperty = RegisterProperty<DateTime?>(c => c.DateAccepted);
        public DateTime? DateAccepted
        {
            get => GetProperty(DateAcceptedProperty);
            private set => LoadProperty(DateAcceptedProperty, value);
        }
    }
}

