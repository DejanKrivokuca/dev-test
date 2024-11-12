using Csla;
using Ignyte.MOTB.BusinessLayer.Rules;

namespace Ignyte.MOTB.BusinessLayer.Users
{
    [Serializable]
    public partial class UserPasswordValidator : BusinessBase<UserPasswordValidator>
    {
        public static readonly PropertyInfo<string> PasswordProperty = RegisterProperty<string>(c => c.Password);
        public string Password
        {
            get => GetProperty(PasswordProperty);
            set => SetProperty(PasswordProperty, value);
        }

        [RunLocal]
        [Create]
        internal void Create()
        {
            
        }
    }
}
