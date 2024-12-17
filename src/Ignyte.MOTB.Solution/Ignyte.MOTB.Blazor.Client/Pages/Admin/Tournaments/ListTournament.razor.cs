using Ignyte.MOTB.Blazor.Client.Services;
using Ignyte.MOTB.BusinessLayer.Criteria;
using Ignyte.MOTB.BusinessLayer.Tournaments;
using Ignyte.MOTB.DataAccess.Tournaments.Query;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.QuickGrid;
using Newtonsoft.Json;
using Telerik.Blazor.Components;

namespace Ignyte.MOTB.Blazor.Client.Pages.Admin.Tournaments
{
    public partial class ListTournament() : ComponentBase
    {
        private const int TimerValue = 300;
        private Timer? _timerName;
        private Timer? _timerSport;
        private Timer? _timerBracketSize;

        // Paging
        readonly PaginationState _pagination = new() { ItemsPerPage = 10 };
        QuickGrid<Tournament> _tournamentListGrid = new();
        private string _errorMessage = string.Empty;
        public bool IsInteractive { get; set; }

        //https://www.youtube.com/watch?v=fW-rx2ONPGM
        string _nameFilter = string.Empty;
        string _sportFilter = string.Empty;
        int _bracketSizeFilter = -1;
        private string _renderMode = "unknown";
        private int _totalCount = 0;

        private string Name => string.IsNullOrEmpty(_nameFilter) ? "Name" : "Name (F)";
        private string Sport=> string.IsNullOrEmpty(_sportFilter) ? "Sport" : "Sport (F)";
        private string BracketSize => _bracketSizeFilter < 0 ? "Bracket size" : "Bracket size (F)";
        public string? Year => "Year";
        public string? DateTimeStart => "DateTime start";
        public string? DateTimeEnd => "DateTime end";

        public string? MaxEntriesPerPlayer => "Max entries per player";

        public TelerikNotification? NotificationReference { get; set; }
        [Parameter]
        [SupplyParameterFromQuery]
        public bool successSave { get; set; } = false;

        GridItemsProvider<Tournament>? _tournamentListProvider;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="e"></param>
        private void NameClicked(ChangeEventArgs e)
        {
            if (e.Value == null) return;
            if (_nameFilter == (string)e.Value) return;

            _timerName?.Dispose();
            _timerName = new Timer(async _ =>
            {
                await InvokeAsync(async () =>
                {
                    _nameFilter = (string)e.Value;
                    await _tournamentListGrid.RefreshDataAsync().ConfigureAwait(false);
                });
            }, null, TimerValue, Timeout.Infinite); // 300ms delay
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="e"></param>
        private void SportClicked(ChangeEventArgs e)
        {
            if (e.Value == null) return;
            if (_sportFilter == (string)e.Value) return;

            _timerSport?.Dispose();
            _timerSport = new Timer(async _ =>
            {
                await InvokeAsync(async () =>
                {
                    _sportFilter = (string)e.Value;
                    await _tournamentListGrid.RefreshDataAsync().ConfigureAwait(false);
                });
            }, null, TimerValue, Timeout.Infinite); // 300ms delay
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="e"></param>
        private void BracketSizeClicked(ChangeEventArgs e)
        {
            if (e.Value == null) return;

            int newValue = -1; // Default to -1

            // Check if e.Value is not empty or whitespace
            if (!string.IsNullOrWhiteSpace(e.Value.ToString()))
            {
                // Try to parse e.Value to an integer
                if (!int.TryParse(e.Value.ToString(), out newValue))
                {
                    // If parsing fails, set newValue to -1
                    newValue = -1;
                }
            }
            else
            {
                // If e.Value is empty or whitespace, set newValue to -1
                newValue = -1;
            }

            // If the new value is the same as the current filter, do nothing
            if (_bracketSizeFilter == newValue) return;

            _timerBracketSize?.Dispose();
            _timerBracketSize = new Timer(async _ =>
            {
                await InvokeAsync(async () =>
                {
                    _bracketSizeFilter = newValue;
                    await _tournamentListGrid.RefreshDataAsync().ConfigureAwait(false);
                });
            }, null, TimerValue, Timeout.Infinite); // 300ms delay
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        private async Task DeleteTournament(Guid? key)
        {
            try
            {
                if (key == null) return;
                vm.Model.Remove(vm.Model.First(p => p.Key == key));
                await vm.Model.SaveAndMergeAsync();
                StateHasChanged();
                await _tournamentListGrid.RefreshDataAsync();
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Delete failed.");
                _errorMessage = $"Delete failed: {ex.Message}";
                // Optionally log the error
            }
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
                if (localRenderMode is RenderModes.WasmInteractive or RenderModes.ServerInteractive)
                {
                    IsInteractive = true;

                    if (localRenderMode is RenderModes.ServerInteractive)
                    {
                        StateHasChanged();
                    }
                }
            }

            return Task.CompletedTask;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override async Task OnInitializedAsync()
        {
            try
            {
                // Every page _must_ initialize the state manager
                await StateManagerInstance.InitializeAsync();
                _pagination.TotalItemCountChanged += (sender, eventArgs) => StateHasChanged();

                var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
                _renderMode = localRenderMode.ToString();

                var mainTournamentListQueryPageObject = new TournamentListQueryPageObject();
                string mainJsonData = JsonConvert.SerializeObject(mainTournamentListQueryPageObject);
                await vm.RefreshAsync(() => tournamentListPortal.FetchAsync(mainJsonData, ""));

                if (successSave)
                {
                    NotificationReference?.Show(NotificationService.GetSuccessNotificationModel("Successfully saved tournament"));
                }


                _tournamentListProvider = async req =>
                {
                    try
                    {
                        var tournamentListQueryPageObject = new TournamentListQueryPageObject();
                        tournamentListQueryPageObject.Skip = req.StartIndex;
                        tournamentListQueryPageObject.Take = req.Count;
                        tournamentListQueryPageObject.SortBy = req.GetSortByProperties().FirstOrDefault().PropertyName;
                        tournamentListQueryPageObject.SortDirection = req.GetSortByProperties().FirstOrDefault().Direction;
                        tournamentListQueryPageObject.NameSearchTerm = _nameFilter.Trim();
                        tournamentListQueryPageObject.BracketSizeSearchTerm = _bracketSizeFilter;
                        tournamentListQueryPageObject.SportSearchTerm = _sportFilter.Trim();

                        string jsonData = JsonConvert.SerializeObject(tournamentListQueryPageObject);
                        await vm.RefreshAsync(() => tournamentListPortal.FetchAsync(jsonData, ""));
                        _totalCount = (await tournamentListTotalCountPortal.FetchAsync(jsonData)).TotalCount;

                        StateHasChanged();

                        if (vm.Model != null)
                        {
                            return GridItemsProviderResult.From(
                                items: vm.Model.ToList(),
                                totalItemCount: _totalCount);
                        }
                        else
                        {
                            return GridItemsProviderResult.From(
                                items: (List<Tournament>) [],
                                totalItemCount: 0);
                        }
                    }
                    catch (Exception ex)
                    {
                        Logger.LogError(ex, "Data fetch failed.");
                        _errorMessage = $"Data fetch failed: {ex.Message}";
                        // Optionally log the error
                        return GridItemsProviderResult.From<Tournament>(
                            items: (List<Tournament>) [],
                            totalItemCount: 0);
                    }
                };
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Initialization failed.");
                _errorMessage = $"Initialization failed: {ex.Message}";
                // Optionally log the error
            }
        }
    }
}
