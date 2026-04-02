using System.ComponentModel.DataAnnotations;
using Csla;

namespace Ignyte.MOTB.BusinessLayer.Users
{
    [Serializable]
    public partial class User : BusinessBase<User>
    {
        #region Property's

        #region Identity

        public static readonly PropertyInfo<Guid> IdProperty = RegisterProperty<Guid>(c => c.Id);
        public Guid Id
        {
            get => GetProperty(IdProperty);
            set => SetProperty(IdProperty, value);
        }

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

        public static readonly PropertyInfo<bool> EmailConfirmedProperty = RegisterProperty<bool>(c => c.EmailConfirmed, friendlyName: "Email confirmed");
        public bool EmailConfirmed
        {
            get => GetProperty(EmailConfirmedProperty);
            set => SetProperty(EmailConfirmedProperty, value);
        }

        public static readonly PropertyInfo<string> PhoneNumberProperty = RegisterProperty<string>(c => c.PhoneNumber, friendlyName: "Phone number");
        public string PhoneNumber
        {
            get => GetProperty(PhoneNumberProperty); 
            set => SetProperty(PhoneNumberProperty, value);
        }

        public static readonly PropertyInfo<bool> PhoneNumberConfirmedProperty = RegisterProperty<bool>(c => c.PhoneNumberConfirmed, friendlyName: "Phone number confirmed");
        public bool PhoneNumberConfirmed
        {
            get => GetProperty(PhoneNumberConfirmedProperty);
            set => SetProperty(PhoneNumberConfirmedProperty, value);
        }
                
        public static readonly PropertyInfo<bool> TwoFactorEnabledProperty = RegisterProperty<bool>(c => c.TwoFactorEnabled, friendlyName: "TwoFactor enabled");
        public bool TwoFactorEnabled
        {
            get => GetProperty(TwoFactorEnabledProperty);
            set => SetProperty(TwoFactorEnabledProperty, value);
        }

        public static readonly PropertyInfo<string> ActiveRoleProperty = RegisterProperty<string>(c => c.ActiveRole, friendlyName: "Active role");
        public string ActiveRole
        {
            get => GetProperty(ActiveRoleProperty); 
            set => SetProperty(ActiveRoleProperty, value);
        }

        public static readonly PropertyInfo<bool> FakeUserProperty = RegisterProperty<bool>(c => c.FakeUser, friendlyName: "Fake user");
        public bool FakeUser
        {
            get => GetProperty(FakeUserProperty);
            set => SetProperty(FakeUserProperty, value);
        }

        public static readonly PropertyInfo<bool> IsLockedOutProperty = RegisterProperty<bool>(c => c.IsLockedOut, friendlyName: "Is locked out");
        public bool IsLockedOut
        {
            get => GetProperty(IsLockedOutProperty);
            set => SetProperty(IsLockedOutProperty, value);
        }

        public static readonly PropertyInfo<bool> TermsAcceptedProperty = RegisterProperty<bool>(c => c.TermsAccepted, friendlyName: "Terms accepted");
        public bool TermsAccepted
        {
            get => GetProperty(TermsAcceptedProperty);
            set => SetProperty(TermsAcceptedProperty, value);
        }

        public static readonly PropertyInfo<string> TournamentsProperty = RegisterProperty<string>(c => c.Tournaments, friendlyName: "Tournaments");
        public string Tournaments
        {
            get => GetProperty(TournamentsProperty);
            set => SetProperty(TournamentsProperty, value);
        }

        #endregion

        public static readonly PropertyInfo<Guid> TStateProvinceKeyProperty = RegisterProperty<Guid>(c => c.TStateProvinceKey);
        public Guid TStateProvinceKey
        {
            get => GetProperty(TStateProvinceKeyProperty);
            set => SetProperty(TStateProvinceKeyProperty, value);
        }        
        
        public static readonly PropertyInfo<Guid> TCountryKeyProperty = RegisterProperty<Guid>(c => c.TCountryKey);
        public Guid TCountryKey
        {
            get => GetProperty(TCountryKeyProperty);
            set => SetProperty(TCountryKeyProperty, value);
        }

        public static readonly PropertyInfo<string> FirstNameProperty = RegisterProperty<string>(c => c.FirstName, friendlyName: "First name");
        public string FirstName
        {
            get => GetProperty(FirstNameProperty);
            set => SetProperty(FirstNameProperty, value);
        }

        public static readonly PropertyInfo<string> LastNameProperty = RegisterProperty<string>(c => c.LastName, friendlyName: "Last name");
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

        public static readonly PropertyInfo<DateTime?> DateLastAccessedProperty = RegisterProperty<DateTime?>(c => c.DateLastAccessed, friendlyName:"Last access date");
        public DateTime? DateLastAccessed
        {
            get => GetProperty(DateLastAccessedProperty);
            set => SetProperty(DateLastAccessedProperty, value);
        }        
        
        public static readonly PropertyInfo<DateTime?> DateJoinedProperty = RegisterProperty<DateTime?>(c => c.DateJoined, friendlyName: "Date joined");
        public DateTime? DateJoined
        {
            get => GetProperty(DateJoinedProperty);
            set => SetProperty(DateJoinedProperty, value);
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

        #endregion


        [RunLocal]
        [Create]
        internal void Create()
        {
            base.Child_Create();
        }
    }
}
