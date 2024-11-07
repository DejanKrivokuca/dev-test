using Csla.Rules;

namespace Ignyte.MOTB.BusinessLayer.Rules
{
    public class ErrorTextRule : BusinessRule
    {
        public string Text { get; set; }
        public ErrorTextRule(Csla.Core.IPropertyInfo primaryProperty, string text)
          : base(primaryProperty)
        {
            Text = text;
        }

        protected override void Execute(IRuleContext context)
        {
            context.AddErrorResult(Text);
        }
    }
}
