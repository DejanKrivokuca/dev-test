using System.ComponentModel.DataAnnotations;
using Csla;
using Ignyte.MOTB.BusinessLayer.Rules;
using Ignyte.MOTB.DataAccess.Users;

namespace Ignyte.MOTB.BusinessLayer.Users
{
    [Serializable]
    public partial class UserSignUpIdentityValidator : BusinessBase<UserSignUpIdentityValidator>
    {

        public static readonly PropertyInfo<string> UsernameProperty = RegisterProperty<string>(c => c.Username);
        public string Username
        {
            get => GetProperty(UsernameProperty);
            set => SetProperty(UsernameProperty, value);
        }

        public static readonly PropertyInfo<string> EmailProperty = RegisterProperty<string>(c => c.Email);
        public string Email
        {
            get => GetProperty(EmailProperty);
            set => SetProperty(EmailProperty, value);
        }

        public static readonly PropertyInfo<string> PhoneNumberProperty = RegisterProperty<string>(c => c.PhoneNumber, friendlyName:"Phone number");
        public string PhoneNumber
        {
            get => GetProperty(PhoneNumberProperty);
            set => SetProperty(PhoneNumberProperty, value);
        }

        public static readonly PropertyInfo<bool> TermsAcceptedProperty = RegisterProperty<bool>(c => c.TermsAccepted, friendlyName: "Terms accepted");
        public bool TermsAccepted
        {
            get => GetProperty(TermsAcceptedProperty);
            set => SetProperty(TermsAcceptedProperty, value);
        }

        [RunLocal]
        [Create]
        internal void Create()
        {
            base.Child_Create();
        }
    }
}
