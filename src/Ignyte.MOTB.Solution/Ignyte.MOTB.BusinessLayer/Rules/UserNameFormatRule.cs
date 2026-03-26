using System.Text.RegularExpressions;
using Csla.Rules;

namespace Ignyte.MOTB.BusinessLayer.Rules;

public class UserNameFormatRule : BusinessRule
{
    public UserNameFormatRule(Csla.Core.IPropertyInfo primaryProperty) : base(primaryProperty)
    {
        InputProperties = new List<Csla.Core.IPropertyInfo> { primaryProperty };
    }

    protected override void Execute(IRuleContext context)
    {
        var value = (string)context.InputPropertyValues[PrimaryProperty];

        if (string.IsNullOrWhiteSpace(value))
            return;

        string pattern = @"^[\p{L}\s'\-]+$";

        if (!Regex.IsMatch(value, pattern))
        {
            context.AddErrorResult($"{PrimaryProperty.FriendlyName} can only contain letters, spaces, hyphens, and apostrophes");
        }
    }
}
