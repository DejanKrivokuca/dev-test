using Csla;

namespace Ignyte.MOTB.BusinessLayer.Users
{
    [Serializable]
    public partial class ReadOnlyUserUsernameEmail() : ReadOnlyBase<ReadOnlyUserUsernameEmail>
    {
        public static readonly PropertyInfo<string> UsernameProperty = RegisterProperty<string>(c => c.Username);
        public string Username
        {
            get => GetProperty(UsernameProperty);
            private set => LoadProperty(UsernameProperty, value);
        }

        public static readonly PropertyInfo<string> EmailProperty = RegisterProperty<string>(c => c.Email);
        public string Email
        {
            get => GetProperty(EmailProperty);
            private set => LoadProperty(EmailProperty, value);
        }
    }
}
