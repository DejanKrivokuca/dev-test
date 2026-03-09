using Ignyte.MOTB.Blazor.Client.Services;
using Ignyte.MOTB.BusinessLayer.Teams;
using Ignyte.MOTB.DataAccess.Teams.Query;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.QuickGrid;
using Newtonsoft.Json;

namespace Ignyte.MOTB.Blazor.Client.Pages.Admin.Teams
{
    public partial class ListTeam : ComponentBase
    {
        [Parameter] public bool AsComponent { get; set; } = false;

        [Parameter]
        [SupplyParameterFromQuery]
        public bool successSave { get; set; } = false;

        [Parameter]
        [SupplyParameterFromQuery]
        public bool successDelete { get; set; } = false;

        private const int TimerValue = 300;
        private Timer? _timerName;
        private Timer? _timerShortName;
        private Timer? _timerDataCollectorId;

        // Paging
        readonly PaginationState _pagination = new() { ItemsPerPage = 10 };
        QuickGrid<Team> _teamListGrid = new();
        public bool IsInteractive { get; set; }

        private string _nameFilter = string.Empty;
        private string _shortNameFilter = string.Empty;
        private string _dataCollectorIdFilter = string.Empty;
        private string _renderMode = "unknown";
        private int _totalCount = 0;

        private string Name => string.IsNullOrEmpty(_nameFilter) ? Localizer["Table_Name"] : $"{Localizer["Table_Name"]} (F)";
        private string ShortName => string.IsNullOrEmpty(_shortNameFilter) ? Localizer["Table_ShortName"] : $"{Localizer["Table_ShortName"]} (F)";
        private string DataCollectorIdTitle => string.IsNullOrEmpty(_dataCollectorIdFilter) ? "DataCollectorId" : "DataCollectorId (F)";

        GridItemsProvider<Team>? _teamListProvider;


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
                    await (_teamListGrid.RefreshDataAsync()).ConfigureAwait(false);
                });
            }, null, TimerValue, Timeout.Infinite); // 300ms delay
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="e"></param>
        private void ShortNameClicked(ChangeEventArgs e)
        {
            if (e.Value == null) return;
            if (_shortNameFilter == (string)e.Value) return;

            _timerShortName?.Dispose();
            _timerShortName = new Timer(async _ =>
            {
                await InvokeAsync(async () =>
                {
                    _shortNameFilter = (string)e.Value;
                    await (_teamListGrid.RefreshDataAsync()).ConfigureAwait(false);
                });
            }, null, TimerValue, Timeout.Infinite); // 300ms delay
        }

        private void DataCollectorIdClicked(ChangeEventArgs e)
        {
            if (e.Value == null) return;
            if (_dataCollectorIdFilter == (string)e.Value) return;

            _timerDataCollectorId?.Dispose();
            _timerDataCollectorId = new Timer(async _ =>
            {
                await InvokeAsync(async () =>
                {
                    _dataCollectorIdFilter = (string)e.Value;
                    await (_teamListGrid.RefreshDataAsync()).ConfigureAwait(false);
                });
            }, null, TimerValue, Timeout.Infinite);
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="team"></param>
        /// <returns></returns>
        private async Task DeleteTeam(Team? team)
        {
            try
            {
                if (team == null) return;

                await vmTeam.RefreshAsync(() => teamPortal.FetchAsync(team.Key));

                if (vmTeam.Model != null)
                {
                    vmTeam.Model.Delete();
                    await vmTeam.SaveAsync();

                    if (vmTeam.Exception == null)
                    {
                        TNS.ShowSuccess(Localizer["Success_TeamDeleted"]);
                    }
                    else
                    {
                        Logger.LogError("Delete failed. {ExceptionObject}", vmTeam.ViewModelErrorText);
                        TNS.ShowError($"{Localizer["Error_TeamDeleteFailed"]}. {vmTeam.ViewModelErrorText}");
                    }
                }
                else
                {
                    Logger.LogError("Delete failed. Element not in list");
                    TNS.ShowError(Localizer["Error_TeamDeleteNotInList"]);
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Delete failed.");
                TNS.ShowError($"{Localizer["Error_DeleteFailed"]}: {ex.Message}");
            }
            finally
            {
                StateHasChanged();
                await _teamListGrid.RefreshDataAsync();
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
                    var mainTeamListQueryPageObject = new TeamListQueryPageObject();
                    string mainJsonData = JsonConvert.SerializeObject(mainTeamListQueryPageObject);
                    await vm.RefreshAsync(() => teamListPortal.FetchAsync(mainJsonData, ""));

                    DefineItemsProviderLambda();
                }

                if (successSave)
                {
                    TNS.ShowSuccess(Localizer["Success_TeamSaved"]);
                }

                if (successDelete)
                {
                    TNS.ShowSuccess(Localizer["Success_TeamDeleted"]);
                }

            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Initialization failed.");
                TNS.ShowError($"{Localizer["Error_InitializationFailed"]}: {ex.Message}");
                // Optionally log the error
            }
        }

        private void DefineItemsProviderLambda()
        {

            _teamListProvider = async req =>
            {
                try
                {
                    var teamListQueryPageObject = new TeamListQueryPageObject()
                    {
                        Skip = req.StartIndex,
                        Take = req.Count,
                        SortBy = req.GetSortByProperties().FirstOrDefault().PropertyName,
                        SortDirection = req.GetSortByProperties().FirstOrDefault().Direction,
                        NameSearchTerm = _nameFilter.Trim(),
                        ShortNameSearchTerm = _shortNameFilter.Trim(),
                        DataCollectorIdSearchTerm = _dataCollectorIdFilter.Trim(),
                    };

                    string jsonData = JsonConvert.SerializeObject(teamListQueryPageObject);
                    await vm.RefreshAsync(() => teamListPortal.FetchAsync(jsonData, ""));
                    _totalCount = (await readOnlyTeamListTotalCount.FetchAsync(jsonData)).TotalCount;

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
                            items: (List<Team>)[],
                            totalItemCount: 0);
                    }
                }
                catch (Exception ex)
                {
                    Logger.LogError(ex, "Data fetch failed.");
                    TNS.ShowError($"{Localizer["Error_DataFetchFailed"]}: {ex.Message}");

                    // Optionally log the error
                    return GridItemsProviderResult.From<Team>(
                        items: (List<Team>)[],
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
        
        private string Logo(Team t) => UrlService.GetTeamLogoUrl(t.Icon);
    }
}

