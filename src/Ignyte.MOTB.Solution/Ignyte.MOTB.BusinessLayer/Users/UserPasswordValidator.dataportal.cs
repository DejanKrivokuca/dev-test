using Csla;
using Csla.Rules;
using Csla.Rules.CommonRules;
using Ignyte.MOTB.BusinessLayer.Rules;

namespace Ignyte.MOTB.BusinessLayer.Users
{
    public partial class UserPasswordValidator 
    {

        protected override void AddBusinessRules()
        {
            base.AddBusinessRules();

            BusinessRules.AddRule(new Required(PasswordProperty){MessageText = $"{PasswordProperty.FriendlyName} is required"});
            BusinessRules.AddRule(new Required(ConfirmPasswordProperty){MessageText = $"{ConfirmPasswordProperty.FriendlyName} is required"});
            BusinessRules.AddRule(new UserPasswordRule(PasswordProperty){Priority = 1});
            BusinessRules.AddRule(new CustomPasswordMatchRule(PasswordProperty, ConfirmPasswordProperty){Priority = 1});
        }

    }
}
