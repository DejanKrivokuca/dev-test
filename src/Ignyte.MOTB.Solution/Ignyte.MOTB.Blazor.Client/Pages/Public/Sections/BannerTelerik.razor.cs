using Csla.State;

using Ignyte.MOTB.DataAccess.Banners.Query;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;

using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

using Newtonsoft.Json;

namespace Ignyte.MOTB.Blazor.Client.Pages.Public.Sections
{
    public partial class BannerTelerik : CustomComponentBase, IDisposable
    {
        private string _bannerHeight = "497px";
        private int _width;
        private int _height;
        private DotNetObjectReference<BannerTelerik>? _objRef;

        private List<BannerModel> _banners = new List<BannerModel>();
        
        private bool IsInteractive { get; set; }
        private string _renderMode = "unknown";
        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();

            // Every page _must_ initialize the state manager
            await StateManagerInstance.InitializeAsync();

            var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
            _renderMode = localRenderMode.ToString();

            if (localRenderMode is RenderModes.WasmInteractive or RenderModes.ServerInteractive)
            {
                IsInteractive = true;

                var mainBannerListQueryPageObject = new BannerListQueryPageObject() { IsActiveSearchTerm = true };
                var mainJsonData = JsonConvert.SerializeObject(mainBannerListQueryPageObject);
                await vmBannerList.RefreshAsync(() => bannerListPortal.FetchAsync(mainJsonData, ""));

                var activeBanners = new List<Ignyte.MOTB.BusinessLayer.Banners.Banner>();
                if (vmBannerList.Model != null)
                {
                    activeBanners = vmBannerList.Model.OrderBy(b => b.ViewOrderIndex).ToList();
                }

                _banners = activeBanners.Select(b => new BannerModel
                {
                    ImageUrl = $"/assets/{EnvironmentPath}images/tournaments/{b.ImageUrl ?? string.Empty}",
                    Title = b.Title,
                    DescriptionList =
                        b.Description?.Split('|').ToList() ??
                        new List<string>(), // Convert array to List<string> and handle null
                    ButtonText = b.ButtonText ?? string.Empty,
                    ButtonLink = b.ButtonUrl ?? string.Empty,
                    CSSClass = b.CSSClass,
                    MainBannerBtnFadeInUpDelay = "1900ms",
                    BannerBasketballTeamListFadeInUpDelay = "1700ms",
                    FadeInUpDelay = "1500ms"
                }).ToList();
            }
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
            public required List<string> DescriptionList { get; set; }
            public required string ButtonText { get; set; }
            public required string ButtonLink { get; set; }
            public string? CSSClass { get; set; }
            public required string MainBannerBtnFadeInUpDelay { get; set; }
            public required string BannerBasketballTeamListFadeInUpDelay { get; set; }
            public required string FadeInUpDelay { get; set; }
        }
    }
}
