using Csla.Core;
using Csla.Rules;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ignyte.MOTB.BusinessLayer.Rules
{
    public class ValidObjectKeyRule : BusinessRule
    {
        public ValidObjectKeyRule(IPropertyInfo primaryProperty) : base(primaryProperty)
        {
            InputProperties = new List<IPropertyInfo> { primaryProperty };
        }

        protected override void Execute(IRuleContext context)
        {
            var objectKey = (Guid?)context.InputPropertyValues[PrimaryProperty];
            if (!objectKey.HasValue || objectKey == Guid.Empty)
            {
                context.AddErrorResult(string.Format($"Selected {PrimaryProperty.FriendlyName.ToLower()} is not valid"));

            }
        }
    }
}
