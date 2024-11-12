using System.ComponentModel.DataAnnotations;
using Csla;

namespace Ignyte.MOTB.BusinessLayer.Users
{
    [Serializable]
    public partial class ReadOnlyUserInfo : ReadOnlyBase<ReadOnlyUserInfo>
    {
        public static readonly PropertyInfo<Guid?> IdProperty = RegisterProperty<Guid?>(c => c.Id);
        public Guid? Id
        {
            get => GetProperty(IdProperty);
            private set => LoadProperty(IdProperty, value);
        }

        public static readonly PropertyInfo<string> UsernameProperty = RegisterProperty<string>(c => c.Username);
        [Required]
        public string Username
        {
            get => GetProperty(UsernameProperty);
            private set => LoadProperty(UsernameProperty, value);
        }

        public static readonly PropertyInfo<string> EmailProperty = RegisterProperty<string>(c => c.Email);
        [Required]
        public string Email
        {
            get => GetProperty(EmailProperty);
            private set => LoadProperty(EmailProperty, value);
        }
    }
}
