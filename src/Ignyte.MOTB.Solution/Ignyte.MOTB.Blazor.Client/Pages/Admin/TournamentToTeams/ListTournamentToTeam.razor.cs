using Ignyte.MOTB.BusinessLayer.TournamentToTeams;
using Ignyte.MOTB.DataAccess.TournamentToTeams.Query;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.QuickGrid;
using Newtonsoft.Json;

namespace Ignyte.MOTB.Blazor.Client.Pages.Admin.TournamentToTeams
{
    public partial class ListTournamentToTeam : ComponentBase
    {
        [Parameter] public bool AsComponent { get; set; } = false;

        [Parameter]
        [SupplyParameterFromQuery(Name = "successSave")]
        public bool SuccessSave { get; set; } = false;

        [Parameter]
        [SupplyParameterFromQuery(Name = "successDelete")]
        public bool SuccessDelete { get; set; } = false;

        private const int TimerValue = 300;
        private Timer? _timerConference;

        // Paging
        readonly PaginationState _pagination = new() { ItemsPerPage = 10 };
        QuickGrid<TournamentToTeam> _tournamentToTeamListGrid = new();
        private bool IsInteractive { get; set; }

        private string _conferenceFilter = string.Empty;
        private string _renderMode = "unknown";
        private int _totalCount = 0;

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
            if (key == null) return;
            try
            {
                await vmTournamentToTeam.RefreshAsync(() => tournamentToTeamPortal.FetchAsync(key));
                if (vmTournamentToTeam.Exception == null)
                {
                    vmTournamentToTeam.Model.Delete();
                    await vmTournamentToTeam.SaveAsync();
                    if (vm.Exception == null)
                    {
                        await _tournamentToTeamListGrid.RefreshDataAsync();
                        TNS.ShowError($"TournamentToTeam deleted");
                    }
                    else
                    {
                        Logger.LogError("TournamentToTeam delete failed: {ExceptionObject}", vm.Exception.Message);
                        TNS.ShowError($"TournamentToTeam delete failed: {vm.ViewModelErrorText}");
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError("TournamentToTeam delete failed: {ExceptionObject}", ex.Message);
                TNS.ShowError($"TournamentToTeam delete failed: {ex.Message}");
            }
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

                if (localRenderMode is RenderModes.WasmInteractive or RenderModes.ServerInteractive)
                {
                    IsInteractive = true;

                    var mainTournamentToTeamListQueryPageObject = new TournamentToTeamListQueryPageObject();
                    string mainJsonData = JsonConvert.SerializeObject(mainTournamentToTeamListQueryPageObject);
                    await vm.RefreshAsync(() => tournamentToTeamListPortal.FetchAsync(mainJsonData, ""));

                    if (SuccessSave)
                    {
                        TNS.ShowSuccess("Successfully saved Tournament to Team");
                    }

                    if (SuccessDelete)
                    {
                        TNS.ShowSuccess("Successfully deleted Tournament to Team");
                    }
                    
                    DefineItemsProviderLambda();
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Initialization failed.");
                TNS.ShowError($"Initialization failed: {ex.Message}");
                // Optionally log the error
            }
        }

        private void DefineItemsProviderLambda()
        {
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
                    _totalCount = (await readOnlyTournamentToTeamListTotalCount.FetchAsync(jsonData))
                        .TotalCount;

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
                            items: (List<TournamentToTeam>)[],
                            totalItemCount: 0);
                    }
                }
                catch (Exception ex)
                {
                    Logger.LogError(ex, "Data fetch failed.");
                    TNS.ShowError($"Data fetch failed: {ex.Message}");
                    // Optionally log the error
                    return GridItemsProviderResult.From<TournamentToTeam>(
                        items: (List<TournamentToTeam>)[],
                        totalItemCount: 0);
                }
            };
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="newPageSize"></param>
        /// <returns></returns>
        private async Task NewPageSize(int newPageSize)
        {
            await _pagination.SetCurrentPageIndexAsync(0);
            _pagination.ItemsPerPage = newPageSize;
        }
    }
}

