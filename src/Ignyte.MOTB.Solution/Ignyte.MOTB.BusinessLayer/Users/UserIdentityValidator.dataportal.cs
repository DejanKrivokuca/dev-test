using System.ComponentModel.DataAnnotations;
using Csla;
using Csla.Rules.CommonRules;
using Ignyte.MOTB.BusinessLayer.Rules;
using Ignyte.MOTB.DataAccess.Users;

namespace Ignyte.MOTB.BusinessLayer.Users
{
    public partial class UserIdentityValidator
    {

        protected override void AddBusinessRules()
        {
            base.AddBusinessRules();

            BusinessRules.AddRule(new UserEmailRule(EmailProperty));
            BusinessRules.AddRule(new UserPhoneNumberRule(PhoneNumberProperty));

            BusinessRules.AddRule(new Required(UserNameProperty){MessageText = $"{UserNameProperty.FriendlyName} is required"});
            BusinessRules.AddRule(new UserUsernameRule(UserNameProperty){Priority = 1});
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
