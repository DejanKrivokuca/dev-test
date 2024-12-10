using System.ComponentModel.DataAnnotations;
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

        public static readonly PropertyInfo<string> ConfirmPasswordProperty = RegisterProperty<string>(c => c.ConfirmPassword, friendlyName: "Confirm password");
        public string ConfirmPassword
        {
            get => GetProperty(ConfirmPasswordProperty);
            set => SetProperty(ConfirmPasswordProperty, value);
        }

        [RunLocal]
        [Create]
        internal void Create()
        {
            //BusinessRules.CheckRules();
            base.Child_Create();   
        }
    }
}
