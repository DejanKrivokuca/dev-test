using System.Text.RegularExpressions;
using Csla.Rules;

namespace Ignyte.MOTB.BusinessLayer.Rules;

public class UserUsernameRule : BusinessRule
{
    public UserUsernameRule(Csla.Core.IPropertyInfo primaryProperty) : base(primaryProperty)
    {
        InputProperties = new List<Csla.Core.IPropertyInfo> { primaryProperty };
    }

    protected override void Execute(IRuleContext context)
    {
        var value = (string)context.InputPropertyValues[PrimaryProperty];
        string pattern = @"^[a-zA-Z0-9]+$";

        if (!Regex.IsMatch(value, pattern))
        {
            context.AddErrorResult($"{PrimaryProperty.FriendlyName} must contain only letters and numbers");
        }
    }
}