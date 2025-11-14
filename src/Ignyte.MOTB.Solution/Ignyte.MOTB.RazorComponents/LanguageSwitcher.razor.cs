using Ignyte.MOTB.RazorComponents.SharedClasses;

using System.Globalization;

namespace Ignyte.MOTB.RazorComponents
{
    public partial class LanguageSwitcher : CustomComponentBase
    {
        private string _currentCulture = "en-US";
        private string _redirectUri = "/";

        protected override void OnInitialized()
        {
            _currentCulture = CultureInfo.CurrentUICulture.Name;

            // Get current page path for redirect after culture change
            var currentUri = NavigationManagerInstance.Uri;
            _redirectUri = new Uri(currentUri).PathAndQuery;
        }

        private string GetLanguageCode(string culture)
        {
            return culture switch
            {
                "en-US" => "EN",
                "es-MX" => "ES",
                "fr-CA" => "FR",
                "sr-Latn" => "SR",
                _ => "EN"
            };
        }

        private string GetFlagImage(string culture)
        {
            return culture switch
            {
                "en-US" => "/assets/images/flag-usa-sm.png",
                "es-MX" => "/assets/images/flag-spain-sm.png",
                "fr-CA" => "/assets/images/flag-france-sm.png",
                "sr-Latn" => "/assets/images/flag-sr-sm.png",
                _ => "/assets/images/flag-uk-sm.png"
            };
        }

        private string GetLanguageName(string culture)
        {
            return culture switch
            {
                "en-US" => Localizer["Language_English"],
                "es-MX" => Localizer["Language_Spanish"],
                "fr-CA" => Localizer["Language_French"],
                "sr-Latn" => Localizer["Language_Serbian"],
                _ => Localizer["Language_English"]
            };
        }

        private string IsActive(string culture)
        {
            return _currentCulture == culture ? "active" : "";
        }
    }
}
