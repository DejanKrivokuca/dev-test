using Csla.Rules;

namespace Ignyte.MOTB.BusinessLayer.Rules
{
    public class LetterCountRule : BusinessRule
    {
        public LetterCountRule(Csla.Core.IPropertyInfo primaryProperty, Csla.Core.IPropertyInfo outputProperty)
          : base(primaryProperty)
        {
            AffectedProperties.Add(outputProperty);
        }

        protected override void Execute(IRuleContext context)
        {
            var text = (string)ReadProperty(context.Target, PrimaryProperty);
            var count = text.Length;
            context.AddOutValue(AffectedProperties[1], count);
        }
    }
}
