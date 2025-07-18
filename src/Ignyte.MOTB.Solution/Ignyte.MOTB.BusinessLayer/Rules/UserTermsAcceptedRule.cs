using Csla.Rules;

namespace Ignyte.MOTB.BusinessLayer.Rules;

public class UserTermsAcceptedRule : BusinessRule
{
    public UserTermsAcceptedRule(Csla.Core.IPropertyInfo termsAcceptedProperty) : base(termsAcceptedProperty)
    {
        InputProperties = [termsAcceptedProperty];
    }

    protected override void Execute(IRuleContext context)
    {
        var value = (bool)context.InputPropertyValues[PrimaryProperty];

        if (value is false)
        {
            context.AddErrorResult($"User must accept Terms and Conditions, Privacy Policy");
        }
    }
}