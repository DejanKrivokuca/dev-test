using Csla.Rules;

namespace Ignyte.MOTB.BusinessLayer.Rules
{
    public class InfoTextRule : BusinessRule
    {
        public string Text { get; set; }
        public InfoTextRule(Csla.Core.IPropertyInfo primaryProperty, string text)
          : base(primaryProperty)
        {
            Text = text;
        }

        protected override void Execute(IRuleContext context)
        {
            context.AddInformationResult(Text);
        }
    }
}
