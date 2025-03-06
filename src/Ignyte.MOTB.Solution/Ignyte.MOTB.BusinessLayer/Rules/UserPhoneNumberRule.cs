using Csla.Rules;

namespace Ignyte.MOTB.BusinessLayer.Rules;

public class UserPhoneNumberRule : BusinessRule
{
    public UserPhoneNumberRule(Csla.Core.IPropertyInfo passwordProperty) : base(passwordProperty)
    {
        InputProperties = new List<Csla.Core.IPropertyInfo> { passwordProperty };
    }

    protected override void Execute(IRuleContext context)
    {
        var value = (string)context.InputPropertyValues[PrimaryProperty];

        if (string.IsNullOrEmpty(value))
            return;

        if (!value.All(char.IsDigit))
        {
            context.AddErrorResult($"{PrimaryProperty.FriendlyName} must contain only numbers");
        }

        if (value.Length < 8 || value.Length > 15)
        {
            context.AddErrorResult($"{PrimaryProperty.FriendlyName} must contain from 8 to 15 digits");
        }
    }
}