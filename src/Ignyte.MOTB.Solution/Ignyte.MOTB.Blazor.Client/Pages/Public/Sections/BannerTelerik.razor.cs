using Csla.State;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace Ignyte.MOTB.Blazor.Client.Pages.Public.Sections
{
    public partial class BannerTelerik : CustomComponentBase, IDisposable
    {
        private string _bannerHeight = "497px";
        private int _width;
        private int _height;
        private DotNetObjectReference<BannerTelerik>? _objRef;

        private List<BannerModel> _banners = new List<BannerModel>();


        private string _renderMode = "unknown";
        protected override async Task OnInitializedAsync()
        {
            // Every page _must_ initialize the state manager
            await StateManagerInstance.InitializeAsync();

            var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
            _renderMode = localRenderMode.ToString();

            await base.OnInitializedAsync();

            _banners = new List<BannerModel>()
            {
                new BannerModel
                {
                    ImageUrl = $"/assets/{EnvironmentPath}images/home-page-banner.jpg",
                    Title = Environment == MOTBEnvironment.Motb ? "Basketball 01"  : "UEFA Champions League",
                    TeamList =  Environment == MOTBEnvironment.Motb ? ["Men's Basketball", "NCAA 2025", "10/10 Team"] : ["Enter our Dream Final competition"],
                    ButtonText = "More Details",
                    ButtonLink = "#",
                    MainBannerBtnFadeInUpDelay = "1900ms",
                    BannerBasketballTeamListFadeInUpDelay = "1700ms",
                    FadeInUpDelay = "1500ms"
                },
                new BannerModel
                {
                    ImageUrl = $"/assets/{EnvironmentPath}images/home-page-banner-2.jpg",
                    Title =  Environment == MOTBEnvironment.Motb ? "Basketball Tournament 02" : "",
                    TeamList = Environment == MOTBEnvironment.Motb ?  ["Men’s Basketball", "NCAA 2024", "10/10 Team"] : ["EuroLeague 2024-25 Season"],
                    ButtonText = "More Details",
                    ButtonLink = "#",
                    MainBannerBtnFadeInUpDelay = "1900ms",
                    BannerBasketballTeamListFadeInUpDelay = "1700ms",
                    FadeInUpDelay = "1500ms"
                }
            };
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="firstRender"></param>
        /// <returns></returns>
        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                _width = await JS.InvokeAsync<int>("eval", "window.innerWidth");
                _height = await JS.InvokeAsync<int>("eval", "window.innerHeight");
                _objRef = DotNetObjectReference.Create(this);
                await JS.InvokeVoidAsync("registerResizeCallback", _objRef);

                var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
                _renderMode = localRenderMode.ToString();
            }
        }

        [JSInvokable]
        public void OnResize(int newWidth, int newHeight)
        {
            _width = newWidth;
            _height = newHeight;

            if (newWidth > 0)
            {
                if (newWidth >= 1440)
                {
                    _bannerHeight = "497px";
                }

                if (newWidth is <= 1440 and > 991)
                {
                    _bannerHeight = $"330px";
                }

                if (newWidth is <= 991)
                {
                    _bannerHeight = $"250px";
                }
            }
            InvokeAsync(StateHasChanged);
        }

        public void Dispose()
        {
            _objRef?.Dispose();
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
