using System.ComponentModel.DataAnnotations;
using Csla;
using Csla.Rules.CommonRules;
using Ignyte.MOTB.BusinessLayer.Rules;
using Ignyte.MOTB.DataAccess.Users;

namespace Ignyte.MOTB.BusinessLayer.Users
{
    public partial class UserSignUpIdentityValidator
    {

        protected override void AddBusinessRules()
        {
            base.AddBusinessRules();

            BusinessRules.AddRule(new Required(EmailProperty) { MessageText = $"{EmailProperty.FriendlyName} is required" });
            BusinessRules.AddRule(new UserEmailRule(EmailProperty) { Priority = 1 });

            BusinessRules.AddRule(new PhoneNumberWarningRule(PhoneNumberProperty));
            BusinessRules.AddRule(new UserPhoneNumberRule(PhoneNumberProperty) { Priority = 1 });

            BusinessRules.AddRule(new Required(UsernameProperty){MessageText = $"{UsernameProperty.FriendlyName} is required"});
            BusinessRules.AddRule(new UserUsernameRule(UsernameProperty){Priority = 1});

            BusinessRules.AddRule(new UserTermsAcceptedRule(TermsAcceptedProperty) { Priority = 1 });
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
