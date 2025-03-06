using Csla.Core;
using Csla.Rules;

public class PhoneNumberWarningRule : BusinessRule
{
    public PhoneNumberWarningRule(IPropertyInfo primaryProperty) : base(primaryProperty)
    {
        InputProperties = new List<IPropertyInfo> { primaryProperty };
    }

    protected override void Execute(IRuleContext context)
    {
        var value = (string)context.InputPropertyValues[PrimaryProperty];

        if (string.IsNullOrEmpty(value))
        {
            context.AddInformationResult("Phone number is Required To Prize Site Pool");
        }
    }
}
