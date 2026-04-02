using Csla;
using Csla.Rules.CommonRules;
using Ignyte.MOTB.BusinessLayer.Rules;
using Ignyte.MOTB.DataAccess.Users;
using Microsoft.AspNetCore.Identity;

namespace Ignyte.MOTB.BusinessLayer.Users
{
    partial class User
    {

        protected override void AddBusinessRules()
        {
            base.AddBusinessRules();

            BusinessRules.AddRule(new Required(EmailProperty) { MessageText = $"{EmailProperty.FriendlyName} is required" });
            BusinessRules.AddRule(new UserEmailRule(EmailProperty) { Priority = 1 });

            BusinessRules.AddRule(new PhoneNumberWarningRule(PhoneNumberProperty));
            BusinessRules.AddRule(new UserPhoneNumberRule(PhoneNumberProperty) { Priority = 1 });

            BusinessRules.AddRule(new Required(UsernameProperty) { MessageText = $"{UsernameProperty.FriendlyName} is required" });
            BusinessRules.AddRule(new UserUsernameRule(UsernameProperty) { Priority = 1 });

            BusinessRules.AddRule(new Required(FirstNameProperty) { MessageText = $"{FirstNameProperty.FriendlyName} is required" });
            BusinessRules.AddRule(new UserNameFormatRule(FirstNameProperty) { Priority = 1 });
            BusinessRules.AddRule(new Required(LastNameProperty) { MessageText = $"{LastNameProperty.FriendlyName} is required" });
            BusinessRules.AddRule(new UserNameFormatRule(LastNameProperty) { Priority = 1 });
        }

        [Fetch]
        private async Task FetchAsync(string? username, [Inject] IUserDal dal)
        {
            UserDTO user = await dal.FetchAsync(username);

            if (user != null)
            {
                using (BypassPropertyChecks)
                {
                    // Identity
                    Id = user.Id!.Value;
                    Username = user.Username;
                    Email = user.Email;
                    EmailConfirmed = user.EmailConfirmed;
                    PhoneNumber = user.PhoneNumber;
                    PhoneNumberConfirmed = user.PhoneNumberConfirmed;
                    TwoFactorEnabled = user.TwoFactorEnabled;
                    ActiveRole = user.ActiveRole;
                    FakeUser = user.FakeUser;
                    IsLockedOut = user.IsLockedOut;
                    TermsAccepted = user.TermsAccepted;

                    // General data
                    TStateProvinceKey = user.TStateProvinceKey;
                    TCountryKey = user.TCountryKey;
                    FirstName = user.FirstName;
                    LastName = user.LastName;
                    StreetAddress1 = user.StreetAddress1;
                    StreetAddress2 = user.StreetAddress2;
                    City = user.City;
                    ZipPostalCode = user.ZipPostalCode;
                    DateLastAccessed = user.DateLastAccessed;
                    DateJoined = user.DateJoined;
                    Tournaments = user.Tournaments;
                }
                BusinessRules.CheckRules();
            }
            else
            {
                throw new Exception("User not found");
            }
        }

        [Fetch]
        private void Fetch(Guid? id, [Inject] IUserDal dal)
        {
            UserDTO user = dal.Fetch(id);

            if (user != null)
            {
                using (BypassPropertyChecks)
                {
                    // Identity
                    Id = user.Id!.Value;
                    Username = user.Username;
                    Email = user.Email;
                    EmailConfirmed = user.EmailConfirmed;
                    PhoneNumber = user.PhoneNumber;
                    PhoneNumberConfirmed = user.PhoneNumberConfirmed;
                    TwoFactorEnabled = user.TwoFactorEnabled;
                    ActiveRole = user.ActiveRole;
                    FakeUser = user.FakeUser;
                    IsLockedOut = user.IsLockedOut;
                    TermsAccepted = user.TermsAccepted;

                    // General data
                    TStateProvinceKey = user.TStateProvinceKey;
                    TCountryKey = user.TCountryKey;
                    FirstName = user.FirstName;
                    LastName = user.LastName;
                    StreetAddress1 = user.StreetAddress1;
                    StreetAddress2 = user.StreetAddress2;
                    City = user.City;
                    ZipPostalCode = user.ZipPostalCode;
                    DateLastAccessed = user.DateLastAccessed;
                    DateJoined = user.DateJoined;
                    Tournaments = user.Tournaments;
                }

                BusinessRules.CheckRules();
            }
            else
            {
                throw new Exception("User not found");
            }
        }


        [FetchChild]
        private void FetchChild(UserDTO data)
        {
            Id = data.Id!.Value;
            Username = data.Username;
            Email = data.Email;
            FirstName = data.FirstName;
            LastName = data.LastName;
            EmailConfirmed = data.EmailConfirmed;
            PhoneNumber = data.PhoneNumber;
            PhoneNumberConfirmed = data.PhoneNumberConfirmed;
            TwoFactorEnabled = data.TwoFactorEnabled;
            FakeUser = data.FakeUser;
            IsLockedOut = data.IsLockedOut;
            TermsAccepted = data.TermsAccepted;
            TStateProvinceKey = data.TStateProvinceKey;
            TCountryKey = data.TCountryKey;
            StreetAddress1 = data.StreetAddress1;
            StreetAddress2 = data.StreetAddress2;
            City = data.City;
            ZipPostalCode = data.ZipPostalCode;
            DateLastAccessed = data.DateLastAccessed;
            ActiveRole = data.ActiveRole;
            DateJoined = data.DateJoined;
            Tournaments = data.Tournaments;
        }

        [Csla.Update]
        private void Update([Inject] IUserDal dal)
        {
            using (BypassPropertyChecks)
            {
                UserDTO user = new UserDTO
                {
                    // Identity
                    Id = this.Id,
                    Username = this.Username,
                    Email = this.Email,
                    EmailConfirmed = this.EmailConfirmed,
                    PhoneNumber = this.PhoneNumber,
                    PhoneNumberConfirmed = this.PhoneNumberConfirmed,
                    TwoFactorEnabled = this.TwoFactorEnabled,
                    LastUpdatedBy = this.LastUpdatedBy,

                    // General data
                    TStateProvinceKey = this.TStateProvinceKey,
                    TCountryKey = this.TCountryKey,
                    FirstName = this.FirstName,
                    LastName = this.LastName,
                    StreetAddress1 = this.StreetAddress1,
                    StreetAddress2 = this.StreetAddress2,
                    City = this.City,
                    ZipPostalCode = this.ZipPostalCode,
                    DateLastAccessed = this.DateLastAccessed,
                    DateJoined = this.DateJoined
                };
                dal.UpdateAsync(user);
            }
        }
        
        [DeleteSelf]
        private async Task DeleteSelf([Inject] IUserDal dal)
        {
            await Delete(ReadProperty(IdProperty), dal);
        }

        [Delete]
        private async Task Delete(Guid id, [Inject] IUserDal dal)
        {
            await FieldManager.UpdateChildrenAsync(this);
            await dal.DeleteAsync(id, deleteOwnedGroups: true, useUserManager: true);
        }

        [DeleteSelfChild]
        private async Task DeleteSelfChild([Inject] IUserDal dal)
        {
            using (BypassPropertyChecks)
            {
                // Perform deep deletion with all related data
                // deleteOwnedGroups: true will delete groups owned by this user
                await dal.DeleteAsync(Id, deleteOwnedGroups: true);
            }
        }
    }
}