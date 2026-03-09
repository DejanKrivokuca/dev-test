using Ignyte.MOTB.BusinessLayer.Tournaments;
using Ignyte.MOTB.DataAccess.Tournaments.Query;
using Ignyte.MOTB.RazorComponents.RenderModeElements;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.QuickGrid;
using Microsoft.JSInterop;
using Newtonsoft.Json;
using Telerik.Blazor.Components;

namespace Ignyte.MOTB.Blazor.Client.Pages.Admin.Tournaments
{
    public partial class ListTournament() : ComponentBase
    {
        [Parameter]
        [SupplyParameterFromQuery(Name = "successSave")]
        public bool SuccessSave { get; set; } = false;

        [Parameter]
        [SupplyParameterFromQuery(Name = "successDelete")]
        public bool SuccessDelete { get; set; } = false;

        private const int TimerValue = 300;
        private Timer? _timerName;
        private Timer? _timerSport;
        private Timer? _timerBracketSize;

        // Paging
        private readonly PaginationState _pagination = new() { ItemsPerPage = 10 };
        private QuickGrid<Tournament> _tournamentListGrid = new();
        private bool IsInteractive { get; set; }

        private string _nameFilter = string.Empty;
        private string _sportFilter = string.Empty;
        private int _bracketSizeFilter = -1;
        private bool? _publishedFilter = null;
        private string _renderMode = "unknown";
        private int _totalCount = 0;

        private string Name => string.IsNullOrEmpty(_nameFilter) ? Localizer["Table_Name"] : $"{Localizer["Table_Name"]} (F)";
        private string Sport => string.IsNullOrEmpty(_sportFilter) ? Localizer["Table_Sport"] : $"{Localizer["Table_Sport"]} (F)";
        private string BracketSize => _bracketSizeFilter < 0 ? Localizer["Table_BracketSize"] : $"{Localizer["Table_BracketSize"]} (F)";

        public string? Year => Localizer["Table_Year"];
        public string? DateTimeStart => Localizer["Table_DateTimeStart"];
        public string? DateTimeEnd => Localizer["Table_DateTimeEnd"];
        public string? EntryStartDateTime => Localizer["Table_EntryStartDateTime"];
        public string? EntryEndDateTime => Localizer["Table_EntryEndDateTime"];
        public string? MaxEntriesPerPlayer => Localizer["Table_MaxEntriesPerPlayer"];

        private GridItemsProvider<Tournament>? _tournamentListProvider;
        private string _tournamentNameForDelete = string.Empty;
        private Guid? _tournamentKeyForDelete;

        private bool _deleteDisabled = true;
        private bool _confirmDelete = false;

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

        private async Task PublishedChanged(ChangeEventArgs e)
        {
            var value = e.Value?.ToString();
            _publishedFilter = string.IsNullOrEmpty(value) ? null : bool.Parse(value);
            await _tournamentListGrid.RefreshDataAsync();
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
                await vmTournament.RefreshAsync(() => tournamentPortal.FetchAsync(key));
                if (vmTournament.Model != null)
                {
                    vmTournament.Model.Delete();
                    await vmTournament.SaveAsync();

                    if (vmTournament.Exception == null)
                    {
                        TNS.ShowSuccess($"Successfully deleted tournament");
                        await _tournamentListGrid.RefreshDataAsync();
                    }
                    else
                    {
                        Logger.LogError("Delete failed. {ExceptionObject}", vmTournament.ViewModelErrorText);
                        TNS.ShowError($"Delete failed. {vmTournament.ViewModelErrorText}");
                    }
                }
                else
                {
                    Logger.LogError("Delete failed. Element not in list");
                    TNS.ShowError($"Delete failed. Element not in list");
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Delete failed.");
                TNS.ShowError("Delete failed");
            }

            _deleteDisabled = true;
            _confirmDelete = false;
        }

        private async Task TogglePublished(Tournament tournament)
        {
            try
            {
                await vmTournament.RefreshAsync(() => tournamentPortal.FetchAsync(tournament.Key));
                vmTournament.Model.IsPublished = !vmTournament.Model.IsPublished;
                await vmTournament.SaveAsync();

                if (vmTournament.Exception == null)
                {
                    TNS.ShowSuccess($"Tournament '{tournament.Name}' {(tournament.IsPublished ? "published" : "unpublished")} successfully.");
                    await _tournamentListGrid.RefreshDataAsync();
                }
                else
                {
                    Logger.LogError("Tournament publish switch failed. {ExceptionObject}", vmTournament.ViewModelErrorText);
                    TNS.ShowError($"Tournament publish switch failed. {vmTournament.ViewModelErrorText}");
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Toggle published failed.");
                TNS.ShowError("Toggle published failed.");
            }
        }

        /// <summary>
        /// 
        /// </summary>
        private async Task NotifyWithNavigate()
        {
            // Check all relevant flags at once
            if (SuccessSave || SuccessDelete)
            {
                ShowNotifications();

                await JSRuntime.InvokeVoidAsync(
                    "window.history.replaceState", null, "",
                    NavigationManagerInstance.Uri.Split('?')[0]);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        private void ShowNotifications()
        {
            if (SuccessSave)
            {
                TNS.ShowSuccess("Successfully saved tournament");
            }

            if (SuccessDelete)
            {
                TNS.ShowSuccess("Successfully deleted tournament");
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="e"></param>
        private void OnRadioChange(ChangeEventArgs e)
        {
            if (bool.TryParse(e.Value?.ToString(), out bool value))
            {
                _confirmDelete = value;
                _deleteDisabled = !_confirmDelete;
                StateHasChanged(); // Eksplicitno osvežavanje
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

                    var mainTournamentListQueryPageObject = new TournamentListQueryPageObject() { IsPublishedSearchTerm = _publishedFilter };
                    string mainJsonData = JsonConvert.SerializeObject(mainTournamentListQueryPageObject);
                    await vm.RefreshAsync(() => tournamentListPortal.FetchAsync(mainJsonData, ""));

                    await NotifyWithNavigate();

                    DefineItemsProviderLambda();
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Initialization failed.");
                TNS.ShowError("Initialization failed.");
            }
        }

        private void DefineItemsProviderLambda()
        {
            _tournamentListProvider = async req =>
            {
                try
                {
                    var tournamentListQueryPageObject = new TournamentListQueryPageObject() { IsPublishedSearchTerm = _publishedFilter };
                    tournamentListQueryPageObject.Skip = req.StartIndex;
                    tournamentListQueryPageObject.Take = req.Count;
                    tournamentListQueryPageObject.SortBy =
                        req.GetSortByProperties().FirstOrDefault().PropertyName;
                    tournamentListQueryPageObject.SortDirection =
                        req.GetSortByProperties().FirstOrDefault().Direction;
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
                            items: (List<Tournament>)[],
                            totalItemCount: 0);
                    }
                }
                catch (Exception ex)
                {
                    Logger.LogError(ex, "Data fetch failed.");
                    TNS.ShowError("Data fetch failed");
                    return GridItemsProviderResult.From<Tournament>(
                        items: (List<Tournament>)[],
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


        /// <summary>
        /// 
        /// </summary>
        /// <param name="tournamentName"></param>
        /// <param name="tournamentKey"></param>
        private void ConfirmForDelete(string tournamentName, Guid? tournamentKey)
        {
            _tournamentNameForDelete = tournamentName;
            _tournamentKeyForDelete = tournamentKey;
        }
    }
}
