using System.ComponentModel.DataAnnotations;
using Csla;
using Csla.Rules.CommonRules;
using Ignyte.MOTB.BusinessLayer.Rules;
using Ignyte.MOTB.DataAccess.Users;

namespace Ignyte.MOTB.BusinessLayer.Users
{
    public partial class UserCreateIdentityValidator
    {

        protected override void AddBusinessRules()
        {
            base.AddBusinessRules();

            BusinessRules.AddRule(new Required(EmailProperty) { MessageText = $"{EmailProperty.FriendlyName} is required" });
            BusinessRules.AddRule(new UserEmailRule(EmailProperty) { Priority = 1 });

            BusinessRules.AddRule(new Required(PhoneNumberProperty) { MessageText = $"{PhoneNumberProperty.FriendlyName} is required" });
            BusinessRules.AddRule(new UserPhoneNumberRule(PhoneNumberProperty) { Priority = 1 });

            BusinessRules.AddRule(new Required(UserNameProperty){MessageText = $"{UserNameProperty.FriendlyName} is required"});
            BusinessRules.AddRule(new UserUsernameRule(UserNameProperty){Priority = 1});

            BusinessRules.AddRule(new Required(FirstNameProperty){MessageText = $"{FirstNameProperty.FriendlyName} is required"});
            BusinessRules.AddRule(new UserNameFormatRule(FirstNameProperty) { Priority = 1 });
            BusinessRules.AddRule(new Required(LastNameProperty){MessageText = $"{LastNameProperty.FriendlyName} is required"});
            BusinessRules.AddRule(new UserNameFormatRule(LastNameProperty) { Priority = 1 });
        }


        [Fetch]
        internal async Task FetchAsync(Guid id, [Inject] IUserDal dal)
        {
            UserDTO data = await dal.FetchAsync(id);

            if (data != null)
            {
                using (BypassPropertyChecks)
                {
                    Username = data.Username;
                    Email = data.Email;
                    PhoneNumber = data.PhoneNumber;
                    FirstName = data.FirstName;
                    LastName = data.LastName;
                    StreetAddress1 = data.StreetAddress1;
                    StreetAddress2 = data.StreetAddress2;
                    City = data.City;
                    ZipPostalCode = data.ZipPostalCode;
                }
                BusinessRules.CheckRules();
            }
            else
            {
                throw new Exception("User not found");
            }
        }
    }
}
