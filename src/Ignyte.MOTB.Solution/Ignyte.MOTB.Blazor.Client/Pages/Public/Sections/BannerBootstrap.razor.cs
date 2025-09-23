using Ignyte.MOTB.DataAccess.Banners.Query;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Newtonsoft.Json;

namespace Ignyte.MOTB.Blazor.Client.Pages.Public.Sections
{
    public partial class BannerBootstrap : CustomComponentBase
    {
        private bool IsInteractive { get; set; }
        private string _renderMode = "unknown";
        private List<BannerModel> _banners = new List<BannerModel>();

        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();

            // Every page _must_ initialize the state manager
            await StateManagerInstance.InitializeAsync();

            var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
            _renderMode = localRenderMode.ToString();
            _banners = await LoadBanners();
            if (_banners.Count > 0)
            {
                _banners.First().IsActive = true;
            }
        }

        private async Task<List<BannerModel>> LoadBanners()
        {
            var mainBannerListQueryPageObject = new BannerListQueryPageObject() { IsActiveSearchTerm = true };
            var mainJsonData = JsonConvert.SerializeObject(mainBannerListQueryPageObject);
            await vmBannerList.RefreshAsync(() => bannerListPortal.FetchAsync(mainJsonData, ""));

            var activeBanners = new List<Ignyte.MOTB.BusinessLayer.Banners.Banner>();
            if (vmBannerList.Model != null)
            {
                activeBanners = vmBannerList.Model.OrderBy(b => b.ViewOrderIndex).ToList();
            }


            var restult = activeBanners.Select(b => new BannerModel
            {
                ImageUrl = $"/assets/{EnvironmentPath}images/tournaments/{ (!string.IsNullOrEmpty(b.ImageUrl) ? b.ImageUrl : Constants.Banners.DefaultBannerImage)}",
                Title = b.Title,
                DescriptionList =
                    b.Description?.Split('|').ToList() ??
                    new List<string>(), // Convert array to List<string> and handle null
                ButtonText = b.ButtonText ?? string.Empty,
                ButtonLink = b.ButtonUrl ?? string.Empty,
                CSSClass = (!string.IsNullOrEmpty(b.ImageUrl) ? b.CSSClass : Constants.Banners.DefaultBannerCSSClass),
                MainBannerBtnFadeInUpDelay = "1900ms",
                BannerBasketballTeamListFadeInUpDelay = "1700ms",
                FadeInUpDelay = "1500ms"
            }).ToList();

            return restult;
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
            public bool IsActive { get; set; } = false;
        }
    }
}
