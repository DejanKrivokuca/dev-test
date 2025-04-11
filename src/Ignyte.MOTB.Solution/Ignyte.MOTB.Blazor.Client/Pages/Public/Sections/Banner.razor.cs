using Ignyte.MOTB.RazorComponents.SharedClasses;

namespace Ignyte.MOTB.Blazor.Client.Pages.Public.Sections
{
    public partial class Banner : CustomComponentBase
    {
        const string carouselName = "carouselExampleIndicators"; // NOTE: the ID of the carousel

        private List<BannerModel> _banners = new List<BannerModel>();

        private string _renderMode = "unknown";

        protected override async Task OnInitializedAsync()
        {
            // Every page _must_ initialize the state manager
            await StateManagerInstance.InitializeAsync();

            var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
            _renderMode = localRenderMode.ToString();
            await base.OnInitializedAsync();

            _banners =
        [
            new BannerModel
        {
            ImageUrl = $"/assets/{EnvironmentPath}images/home-page-banner.jpg",
            Title = "Basketball Tournament 01",
            TeamList = ["Men’s Basketball", "NCAA 2024", "10/10 Team"],
            ButtonText = "More Details",
            ButtonLink = "#",
            MainBannerBtnFadeInUpDelay = "1900ms",
            BannerBasketballTeamListFadeInUpDelay = "1700ms",
            FadeInUpDelay = "1500ms"
        },

        new BannerModel
        {
            ImageUrl = $"/assets/{EnvironmentPath}images/home-page-banner.jpg",
            Title = "Basketball Tournament 02",
            TeamList = ["Men’s Basketball", "NCAA 2024", "10/10 Team"],
            ButtonText = "More Details",
            ButtonLink = "#",
            MainBannerBtnFadeInUpDelay = "1900ms",
            BannerBasketballTeamListFadeInUpDelay = "1700ms",
            FadeInUpDelay = "1500ms"
        }
        ];
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="firstRender"></param>
        /// <returns></returns>
        protected override Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
                _renderMode = localRenderMode.ToString();
            }

            return Task.CompletedTask;
        }

        public class BannerModel
        {
            public required string ImageUrl { get; set; }
            public required string Title { get; set; }
            public required List<string> TeamList { get; set; }
            public required string ButtonText { get; set; }
            public required string ButtonLink { get; set; }

            public required string MainBannerBtnFadeInUpDelay { get; set; }
            public required string BannerBasketballTeamListFadeInUpDelay { get; set; }
            public required string FadeInUpDelay { get; set; }
        }
    }
}
