using System.ComponentModel.DataAnnotations;
using Csla;

namespace Ignyte.MOTB.BusinessLayer.FakeUsers
{
    [Serializable]
    public partial class ReadOnlyFakeUserInfo : ReadOnlyBase<ReadOnlyFakeUserInfo>
    {
        public static readonly PropertyInfo<Guid> KeyProperty = RegisterProperty<Guid>(c => c.Key);
        public Guid Key
        {
            get => GetProperty(KeyProperty);
            private set => LoadProperty(KeyProperty, value);
        }

        public static readonly PropertyInfo<string> FirstNameProperty = RegisterProperty<string>(c => c.FirstName);
        [Required]
        public string FirstName
        {
            get => GetProperty(FirstNameProperty);
            private set => LoadProperty(FirstNameProperty, value);
        }

        public static readonly PropertyInfo<string> LastNameProperty = RegisterProperty<string>(c => c.LastName);
        [Required]
        public string LastName
        {
            get => GetProperty(LastNameProperty);
            private set => LoadProperty(LastNameProperty, value);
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

        public static readonly PropertyInfo<string> StreetAddress1Property = RegisterProperty<string>(c => c.StreetAddress1);
        [Required]
        public string StreetAddress1
        {
            get => GetProperty(StreetAddress1Property);
            private set => LoadProperty(StreetAddress1Property, value);
        }

        public static readonly PropertyInfo<string> StreetAddress2Property = RegisterProperty<string>(c => c.StreetAddress2);
        [Required]
        public string StreetAddress2
        {
            get => GetProperty(StreetAddress2Property);
            private set => LoadProperty(StreetAddress2Property, value);
        }

        public static readonly PropertyInfo<string> CityProperty = RegisterProperty<string>(c => c.City);
        [Required]
        public string City
        {
            get => GetProperty(CityProperty);
            private set => LoadProperty(CityProperty, value);
        }

        public static readonly PropertyInfo<string> ZipPostalCodeProperty = RegisterProperty<string>(c => c.ZipPostalCode);
        [Required]
        public string ZipPostalCode
        {
            get => GetProperty(ZipPostalCodeProperty);
            private set => LoadProperty(ZipPostalCodeProperty, value);
        }
    }
}

