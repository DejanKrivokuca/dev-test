using System.Text.RegularExpressions;
using Csla.Rules;

namespace Ignyte.MOTB.BusinessLayer.Rules;

public class UserEmailRule : BusinessRule
{
    public UserEmailRule(Csla.Core.IPropertyInfo passwordProperty) : base(passwordProperty)
    {
        InputProperties = new List<Csla.Core.IPropertyInfo> { passwordProperty };
    }

    protected override void Execute(IRuleContext context)
    {
        var value = (string)context.InputPropertyValues[PrimaryProperty];
        string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

        if (!Regex.IsMatch(value, pattern))
        {
            context.AddErrorResult($"{PrimaryProperty.FriendlyName} does not correspond to the standard form");
        }
    }
}