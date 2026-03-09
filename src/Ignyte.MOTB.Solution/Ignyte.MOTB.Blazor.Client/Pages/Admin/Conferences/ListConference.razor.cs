using Ignyte.MOTB.BusinessLayer.Conferences;
using Ignyte.MOTB.DataAccess.Conferences.Query;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.QuickGrid;
using Newtonsoft.Json;

namespace Ignyte.MOTB.Blazor.Client.Pages.Admin.Conferences
{
    public partial class ListConference : ComponentBase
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
        private Timer? _timerDataCollectorId;

        readonly PaginationState _pagination = new() { ItemsPerPage = 10 };
        QuickGrid<Conference> _conferenceListGrid = new();
        public bool IsInteractive { get; set; }

        private string _nameFilter = string.Empty;
        private string _dataCollectorIdFilter = string.Empty;
        private string _renderMode = "unknown";
        private int _totalCount = 0;

        private string Name => string.IsNullOrEmpty(_nameFilter) ? "Name" : "Name (F)";
        private string DataCollectorIdTitle => string.IsNullOrEmpty(_dataCollectorIdFilter) ? "DataCollectorId" : "DataCollectorId (F)";

        GridItemsProvider<Conference>? _conferenceListProvider;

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
                    await (_conferenceListGrid.RefreshDataAsync()).ConfigureAwait(false);
                });
            }, null, TimerValue, Timeout.Infinite);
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
                    await (_conferenceListGrid.RefreshDataAsync()).ConfigureAwait(false);
                });
            }, null, TimerValue, Timeout.Infinite);
        }

        private async Task DeleteConference(Conference? conference)
        {
            try
            {
                if (conference == null) return;

                await vmConference.RefreshAsync(() => conferencePortal.FetchAsync(conference.Key));

                if (vmConference.Model != null)
                {
                    vmConference.Model.Delete();
                    await vmConference.SaveAsync();

                    if (vmConference.Exception == null)
                    {
                        TNS.ShowSuccess("Conference deleted successfully.");
                    }
                    else
                    {
                        Logger.LogError("Delete failed. {ExceptionObject}", vmConference.ViewModelErrorText);
                        TNS.ShowError($"Delete failed. {vmConference.ViewModelErrorText}");
                    }
                }
                else
                {
                    Logger.LogError("Delete failed. Element not in list");
                    TNS.ShowError("Delete failed. Element not in list");
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Delete failed.");
                TNS.ShowError($"Delete failed: {ex.Message}");
            }
            finally
            {
                StateHasChanged();
                await _conferenceListGrid.RefreshDataAsync();
            }
        }

        protected override async Task OnInitializedAsync()
        {
            try
            {
                await StateManagerInstance.InitializeAsync();
                _pagination.TotalItemCountChanged += (sender, eventArgs) => StateHasChanged();

                var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
                _renderMode = localRenderMode.ToString();

                if (localRenderMode is RenderModes.WasmInteractive or RenderModes.ServerInteractive)
                {
                    IsInteractive = true;
                    var mainConferenceListQueryPageObject = new ConferenceListQueryPageObject();
                    string mainJsonData = JsonConvert.SerializeObject(mainConferenceListQueryPageObject);
                    await vm.RefreshAsync(() => conferenceListPortal.FetchAsync(mainJsonData, ""));

                    DefineItemsProviderLambda();
                }

                if (successSave)
                {
                    TNS.ShowSuccess("Conference saved successfully.");
                }

                if (successDelete)
                {
                    TNS.ShowSuccess("Conference deleted successfully.");
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Initialization failed.");
                TNS.ShowError($"Initialization failed: {ex.Message}");
            }
        }

        private void DefineItemsProviderLambda()
        {
            _conferenceListProvider = async req =>
            {
                try
                {
                    var conferenceListQueryPageObject = new ConferenceListQueryPageObject()
                    {
                        Skip = req.StartIndex,
                        Take = req.Count,
                        SortBy = req.GetSortByProperties().FirstOrDefault().PropertyName,
                        SortDirection = req.GetSortByProperties().FirstOrDefault().Direction,
                        NameSearchTerm = _nameFilter.Trim(),
                        DataCollectorIdSearchTerm = _dataCollectorIdFilter.Trim(),
                    };

                    string jsonData = JsonConvert.SerializeObject(conferenceListQueryPageObject);
                    await vm.RefreshAsync(() => conferenceListPortal.FetchAsync(jsonData, ""));
                    _totalCount = (await readOnlyConferenceListTotalCount.FetchAsync(jsonData)).TotalCount;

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
                            items: (List<Conference>)[],
                            totalItemCount: 0);
                    }
                }
                catch (Exception ex)
                {
                    Logger.LogError(ex, "Data fetch failed.");
                    TNS.ShowError($"Data fetch failed: {ex.Message}");

                    return GridItemsProviderResult.From<Conference>(
                        items: (List<Conference>)[],
                        totalItemCount: 0);
                }
            };
        }

        private async Task NewPageSize(int newPageSize)
        {
            await _pagination.SetCurrentPageIndexAsync(0);
            _pagination.ItemsPerPage = newPageSize;
        }
    }
}
