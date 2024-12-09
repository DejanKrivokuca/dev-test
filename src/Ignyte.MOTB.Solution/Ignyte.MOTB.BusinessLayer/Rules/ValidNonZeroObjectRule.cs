using Csla.Core;
using Csla.Rules;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ignyte.MOTB.BusinessLayer.Rules
{
    public class ValidNonZeroObjectRule : BusinessRule
    {
        public ValidNonZeroObjectRule(IPropertyInfo primaryProperty) : base(primaryProperty)
        {
            InputProperties = new List<IPropertyInfo> { primaryProperty };
        }

        protected override void Execute(IRuleContext context)
        {
            var objectKey = (int?)context.InputPropertyValues[PrimaryProperty];
            if (!objectKey.HasValue || objectKey <= 0)
                context.AddErrorResult(string.Format($"{PrimaryProperty.FriendlyName} is not valid"));
        }
    }
}
