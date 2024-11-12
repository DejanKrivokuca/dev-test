using System.Text.RegularExpressions;
using Csla.Rules;

namespace Ignyte.MOTB.BusinessLayer.Rules;

public class UserPasswordRule : BusinessRule
{
    public UserPasswordRule(Csla.Core.IPropertyInfo passwordProperty) : base(passwordProperty)
    {
        InputProperties = new List<Csla.Core.IPropertyInfo> { passwordProperty };
    }

    protected override void Execute(IRuleContext context)
    {
        var value = (string)context.InputPropertyValues[PrimaryProperty];

        if (string.IsNullOrEmpty(value) || value.Length < 8)
        {
            context.AddErrorResult($"{PrimaryProperty.FriendlyName} should be not less than 8 characters");
        }

        if (!Regex.IsMatch(value, @"\d"))
        {
            context.AddErrorResult($"{PrimaryProperty.FriendlyName} must have at least 1 digit");
        }

        if (!Regex.IsMatch(value, @"\p{Lu}"))
        {
            context.AddErrorResult($"{PrimaryProperty.FriendlyName} must have at least 1 uppercase letter");
        }

        if (!Regex.IsMatch(value, @"\p{Ll}"))
        {
            context.AddErrorResult($"{PrimaryProperty.FriendlyName} must have at least 1 lowercase letter");
        }

        if (!Regex.IsMatch(value, @"[\W_]"))
        {
            context.AddErrorResult($"{PrimaryProperty.FriendlyName} must have at least 1 symbol");
        }
    }
}