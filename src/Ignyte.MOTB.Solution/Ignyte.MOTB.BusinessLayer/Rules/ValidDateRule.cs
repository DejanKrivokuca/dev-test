using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Csla.Core;
using Csla.Core.TypeConverters;
using Csla.Rules;

namespace Ignyte.MOTB.BusinessLayer.Rules
{
    public class ValidDateRule : BusinessRule
    {
        public ValidDateRule(IPropertyInfo primaryProperty) : base(primaryProperty)
        {
            InputProperties = new List<IPropertyInfo> { PrimaryProperty };
        }

        protected override void Execute(IRuleContext context)
        {
            var isDateValid = (DateTime?)context.InputPropertyValues[PrimaryProperty];
            if (!isDateValid.HasValue || isDateValid == DateTime.MinValue)
                context.AddErrorResult(string.Format($"{PrimaryProperty.FriendlyName} not valid"));
        }
    }
}
