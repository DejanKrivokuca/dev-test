using Ignyte.MOTB.Blazor.Client.Services;
using Ignyte.MOTB.BusinessLayer.Tournaments;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.QuickGrid;

namespace Ignyte.MOTB.Blazor.Client.Pages.Customer.Tournaments.Sections
{
    public partial class PastTournaments() : ComponentBase
    {
        [Parameter] public string TournamentRedirectionRoute { get; set; } = UrlService.Customer.BracketViewTemplate;

        [Parameter] public List<Tournament> FilteredTournaments { get; set; } = [];


        // Paging
        readonly PaginationState _pagination = new() { ItemsPerPage = 10 };
        private bool IsInteractive { get; set; }
        private string _renderMode = "unknown";
        private int tournamestTotalCount = 0;

        protected override async Task OnInitializedAsync()
        {
            try
            {
                await base.OnInitializedAsync();
                // Every page _must_ initialize the state manager
                await StateManagerInstance.InitializeAsync();
                _pagination.TotalItemCountChanged += (sender, eventArgs) => StateHasChanged();

                var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
                _renderMode = localRenderMode.ToString();
                if (localRenderMode is RenderModes.WasmInteractive or RenderModes.ServerInteractive)
                {
                    IsInteractive = true;
                }

            }
            catch (Exception ex)
            {
                TNS.ShowError($"Initialization failed: {ex.Message}");
                Logger.LogError("Initialization failed: {ExceptionObject}", ex);
            }
        }

        protected override async Task OnParametersSetAsync()
        {
            try
            {
                await base.OnParametersSetAsync();
                tournamestTotalCount = FilteredTournaments.Count;
            }
            catch (Exception ex)
            {
                TNS.ShowError($"Error setting parameters: {ex.Message}");
                Logger.LogError("Error setting parameters: {ExceptionObject}", ex);
            }
        }

        private string TimeRemainingUntilStart(DateTime startTime)
        {
            var remainingTime = startTime - DateTime.Now;
            if (remainingTime < TimeSpan.Zero)
            {
                return "";
            }

            return
                $"{remainingTime.Days:D2}:{remainingTime.Hours:D2}:{remainingTime.Minutes:D2}:{remainingTime.Seconds:D2}";
        }

        private int GetPercenatageFinished(Tournament tournament)
        {
            var result = 0;
            if (tournament.GamesTotalCount > 0)
            {
                result = (int)((double)tournament.GamesFinishedCount / tournament.GamesTotalCount * 100);
            }
            return result;
        }

        private string GetSportImage(Tournament tournament)
        {
            var imageName = "tournament-card-image-default.jpg";
            if (!string.IsNullOrWhiteSpace(tournament.SportName))
            {
                imageName = string.Format("tournament-card-image-{0}.jpg", tournament.SportName.ToLower());
            }
            return imageName;
        }
    }
}