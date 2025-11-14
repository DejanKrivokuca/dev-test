using Ignyte.MOTB.RazorComponents.SharedClasses;

namespace Ignyte.MOTB.Blazor.Server.Components.Pages.Public.PrivacyPolicy
{
    public partial class PrivacyPolicy : CustomComponentBase
    {
        private string CompanyName = string.Empty;
        private string CompanyPhone = string.Empty;

        protected override Task OnInitializedAsync()
        {
            switch (Environment)
            {
                case MOTBEnvironment.Motb:
                    CompanyName = "Ignyte Software";
                    CompanyPhone = "(859) 429-2846";
                    break;
                case MOTBEnvironment.BracketTeam:
                    CompanyName = "iSolutions";
                    CompanyPhone = "+381 69 412 60 71";
                    break;
                default:
                    CompanyName = "N/A";
                    CompanyPhone = "N/A";
                    break;
            }
            return base.OnInitializedAsync();
        }
    }
}
