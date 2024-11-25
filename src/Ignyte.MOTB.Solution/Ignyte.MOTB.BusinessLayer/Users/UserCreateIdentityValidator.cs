using System.ComponentModel.DataAnnotations;
using Csla;
using Ignyte.MOTB.BusinessLayer.Rules;
using Ignyte.MOTB.DataAccess.Users;

namespace Ignyte.MOTB.BusinessLayer.Users
{
    [Serializable]
    public partial class UserCreateIdentityValidator : BusinessBase<UserCreateIdentityValidator>
    {

        public static readonly PropertyInfo<string> UserNameProperty = RegisterProperty<string>(c => c.Username);
        public string Username
        {
            get => GetProperty(UserNameProperty);
            set => SetProperty(UserNameProperty, value);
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

        public static readonly PropertyInfo<string> FirstNameProperty = RegisterProperty<string>(c => c.FirstName, friendlyName: "First name");
        [Required]
        public string FirstName
        {
            get => GetProperty(FirstNameProperty);
            set => SetProperty(FirstNameProperty, value);
        }

        public static readonly PropertyInfo<string> LastNameProperty = RegisterProperty<string>(c => c.LastName, friendlyName: "Last name");
        [Required]
        public string LastName
        {
            get => GetProperty(LastNameProperty);
            set => SetProperty(LastNameProperty, value);
        }  

        public static readonly PropertyInfo<string> StreetAddress1Property = RegisterProperty<string>(c => c.StreetAddress1, friendlyName: "Street address 1");
        public string StreetAddress1
        {
            get => GetProperty(StreetAddress1Property);
            set => SetProperty(StreetAddress1Property, value);
        }        
        
        public static readonly PropertyInfo<string> StreetAddress2Property = RegisterProperty<string>(c => c.StreetAddress2, friendlyName: "Street address 2");
        public string StreetAddress2
        {
            get => GetProperty(StreetAddress2Property);
            set => SetProperty(StreetAddress2Property, value);
        }        
        
        public static readonly PropertyInfo<string> CityProperty = RegisterProperty<string>(c => c.City);
        public string City
        {
            get => GetProperty(CityProperty);
            set => SetProperty(CityProperty, value);
        }        
        
        public static readonly PropertyInfo<string> ZipPostalCodeProperty = RegisterProperty<string>(c => c.ZipPostalCode, friendlyName: "Zip postal code");
        public string ZipPostalCode
        {
            get => GetProperty(ZipPostalCodeProperty);
            set => SetProperty(ZipPostalCodeProperty, value);
        }
        
        [RunLocal]
        [Create]
        internal void Create()
        {
            base.Child_Create();
        }
    }
}
