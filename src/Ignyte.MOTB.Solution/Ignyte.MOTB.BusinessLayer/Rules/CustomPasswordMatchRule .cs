using Csla.Core;
using Csla.Rules;

namespace Ignyte.MOTB.BusinessLayer.Rules
{
    public class CustomPasswordMatchRule : BusinessRule
    {
        private readonly IPropertyInfo _passwordProperty;
        private readonly IPropertyInfo _confirmPasswordProperty;

        public CustomPasswordMatchRule(IPropertyInfo passwordProperty, IPropertyInfo confirmPasswordProperty)
            : base(confirmPasswordProperty)
        {
            _passwordProperty = passwordProperty;
            _confirmPasswordProperty = confirmPasswordProperty;
            InputProperties = new List<IPropertyInfo> { _passwordProperty,  _confirmPasswordProperty };
        }

        protected override void Execute(IRuleContext context)
        {
            var password = context.InputPropertyValues[_passwordProperty] as string;
            var confirmPassword = context.InputPropertyValues[_confirmPasswordProperty] as string;

            if (!string.Equals(password, confirmPassword, StringComparison.Ordinal))
            {
                context.AddErrorResult("Password and confirm not identical.");
            }
        }
    }
}
