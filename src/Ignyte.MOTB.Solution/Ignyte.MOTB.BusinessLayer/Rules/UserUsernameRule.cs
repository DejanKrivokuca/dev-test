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
        string pattern = @"^(?:[A-Za-z](?:[A-Za-z0-9.]*[A-Za-z0-9])?|[A-Za-z](?:[A-Za-z0-9._%+-]*[A-Za-z0-9])?@(?:[A-Za-z0-9](?:[A-Za-z0-9-]*[A-Za-z0-9])?\.)+[A-Za-z]{2,})$";

        if (!Regex.IsMatch(value, pattern))
        {
            context.AddErrorResult($"{PrimaryProperty.FriendlyName} does not correspond to the standard form (only letters and numbers starting with letters or email)");
        }
    }
}