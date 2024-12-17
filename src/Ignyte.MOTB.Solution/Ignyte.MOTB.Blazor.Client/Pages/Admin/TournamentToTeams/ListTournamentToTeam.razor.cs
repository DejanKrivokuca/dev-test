using Csla;
using Ignyte.MOTB.Blazor.Client.Services;
using Ignyte.MOTB.BusinessLayer.Criteria;
using Ignyte.MOTB.BusinessLayer.TournamentToTeams;
using Ignyte.MOTB.DataAccess.TournamentToTeams.Query;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.QuickGrid;
using Newtonsoft.Json;
using Telerik.Blazor.Components;

namespace Ignyte.MOTB.Blazor.Client.Pages.Admin.TournamentToTeams
{
    public partial class ListTournamentToTeam : ComponentBase
    {
        [Parameter] public bool AsComponent { get; set; } = false;
        private const int TimerValue = 300;
        private Timer? _timerConference;

        // Paging
        readonly PaginationState _pagination = new() { ItemsPerPage = 10 };
        QuickGrid<TournamentToTeam> _tournamentToTeamListGrid = new();
        private string _errorMessage = string.Empty;
        public bool IsInteractive { get; set; }

        //https://www.youtube.com/watch?v=fW-rx2ONPGM
        private string _conferenceFilter = string.Empty;
        private string _renderMode = "unknown";
        private int _totalCount = 0;

        public TelerikNotification? NotificationReference { get; set; }
        [Parameter]
        [SupplyParameterFromQuery]
        public bool successSave { get; set; } = false;

        private string Conference => string.IsNullOrEmpty(_conferenceFilter) ? "Conference" : "Conference (F)";

        GridItemsProvider<TournamentToTeam>? _tournamentToTeamListProvider;

        public ListTournamentToTeam()
        {

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="e"></param>
        private void ConferenceClicked(ChangeEventArgs e)
        {
            if (e.Value == null) return;
            if (_conferenceFilter == (string)e.Value) return;

            _timerConference?.Dispose();
            _timerConference = new Timer(async _ =>
            {
                await InvokeAsync(async () =>
                {
                    _conferenceFilter = (string)e.Value;
                    await (_tournamentToTeamListGrid.RefreshDataAsync()).ConfigureAwait(false);
                });
            }, null, TimerValue, Timeout.Infinite); // 300ms delay
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        private async Task DeleteTournamentToTeam(Guid? key)
        {
            try
            {
                if (key == null) return;
                vm.Model.Remove(vm.Model.First(p => p.Key == key));
                await vm.Model.SaveAndMergeAsync();
                StateHasChanged();
                await _tournamentToTeamListGrid.RefreshDataAsync();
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
                        _tournamentToTeamListGrid.RefreshDataAsync();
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

                var mainTournamentToTeamListQueryPageObject = new TournamentToTeamListQueryPageObject();
                string mainJsonData = JsonConvert.SerializeObject(mainTournamentToTeamListQueryPageObject);
                await vm.RefreshAsync(() => tournamentToTeamListPortal.FetchAsync(mainJsonData, ""));

                if (successSave)
                {
                    NotificationReference?.Show(NotificationService.GetSuccessNotificationModel("Successfully saved Tournament to Team"));
                }

                _tournamentToTeamListProvider = async req =>
                {
                    try
                    {
                        var tournamentToTeamListQueryPageObject = new TournamentToTeamListQueryPageObject()
                        {
                            Skip = req.StartIndex,
                            Take = req.Count,
                            SortBy = req.GetSortByProperties().FirstOrDefault().PropertyName,
                            SortDirection = req.GetSortByProperties().FirstOrDefault().Direction,
                            ConferenceSearchTerm = _conferenceFilter.Trim(),
                        };

                        string jsonData = JsonConvert.SerializeObject(tournamentToTeamListQueryPageObject);
                        await vm.RefreshAsync(() => tournamentToTeamListPortal.FetchAsync(jsonData, ""));
                        _totalCount = (await readOnlyTournamentToTeamListTotalCount.FetchAsync(jsonData)).TotalCount;

                        // var criteria = tournamentToTeamListQueryPageObject != null ? new TournamentToTeamListQueryPageObjectCriteria(tournamentToTeamListQueryPageObject) : new TournamentToTeamListQueryPageObjectCriteria(new TournamentToTeamListQueryPageObject());
                        // await vm.RefreshAsync(() => tournamentToTeamListPortal.FetchAsync(criteria));
                        // _totalCount = (await tournamentToTeamListTotalCountPortal.FetchAsync(criteria)).TotalCount;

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
                                items: (List<TournamentToTeam>) [],
                                totalItemCount: 0);
                        }
                    }
                    catch (Exception ex)
                    {
                        Logger.LogError(ex, "Data fetch failed.");
                        _errorMessage = $"Data fetch failed: {ex.Message}";
                        // Optionally log the error
                        return GridItemsProviderResult.From<TournamentToTeam>(
                            items: (List<TournamentToTeam>) [],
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

        /// <summary>
        /// 
        /// </summary>
        /// <param name="pageIndex"></param>
        /// <returns></returns>
        private async Task GoToPageAsync(int pageIndex)
        {
            await _pagination.SetCurrentPageIndexAsync(pageIndex);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="pageIndex"></param>
        /// <returns></returns>
        private string? PageButtonClass(int pageIndex)
            => _pagination.CurrentPageIndex == pageIndex ? "current" : null;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="pageIndex"></param>
        /// <returns></returns>
        private string? AriaCurrentValue(int pageIndex)
            => _pagination.CurrentPageIndex == pageIndex ? "page" : null;
    }
}

