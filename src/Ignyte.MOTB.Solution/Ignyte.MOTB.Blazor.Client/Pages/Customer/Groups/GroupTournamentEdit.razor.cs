using Ignyte.MOTB.BusinessLayer.Groups;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Telerik.Blazor.Components;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.Blazor.Client.Services;
using Ignyte.MOTB.BusinessLayer.Entries;
using Ignyte.MOTB.BusinessLayer.Users;
using Microsoft.AspNetCore.Components.QuickGrid;
using Ignyte.MOTB.DataAccess.Entries.Query;
using Newtonsoft.Json;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Ignyte.MOTB.BusinessLayer.GroupToTournaments;

namespace Ignyte.MOTB.Blazor.Client.Pages.Customer.Groups
{
    public partial class GroupTournamentEdit : CustomComponentBase
    {

        private const int TimerValue = 300;
        private string groupToTournamentTitle = String.Empty;
   
    // Paging
    readonly PaginationState _pagination = new() { ItemsPerPage = 10 };
        QuickGrid<BusinessLayer.Entries.Entry> _entryListGrid = new();
        private string _errorMessage = string.Empty;
        public bool IsInteractive { get; set; }
        public bool UserOnly { get; set; }

        public GroupToTournament? CurrentGroupToTournament { get; set; }

        private string _typeFilter = string.Empty;
        private string _renderMode = "unknown";
        private int _totalCount = 0;

        private readonly DebounceFilter _nameOrUsernameDebounce = new DebounceFilter();

        private string Name => string.IsNullOrEmpty(_nameOrUsernameDebounce.Filter) ? "Name" : "Name (F)";
        private string Type => string.IsNullOrEmpty(_typeFilter) ? "Game type" : "Game type (F)";
        private string Username => string.IsNullOrEmpty(_nameOrUsernameDebounce.Filter) ? "Username" : "Username (F)";

        GridItemsProvider<Entry>? _entryListProvider;

        public TelerikNotification? NotificationReference { get; set; }
        public List<Group> listGroups = new List<Group>();

        public Guid? gameTypeKey { get; set; }
        public string? gameTypeName { get; set; }
        public Guid? tournamentKey { get; set; }

        [Parameter]
        public Guid? Key { get; set; }

        [CascadingParameter]
        private Task<AuthenticationState>? AuthenticationState { get; set; }

        [Parameter]
        [SupplyParameterFromQuery]
        public string? success { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="e"></param>
        private void NameOrUsernameClicked(ChangeEventArgs e)
        {
            if (e.Value == null) return;
            if (_nameOrUsernameDebounce.Filter == (string)e.Value) return;

            _nameOrUsernameDebounce.Timer?.Dispose();
            _nameOrUsernameDebounce.Timer = new Timer(async _ =>
            {
                await InvokeAsync(async () =>
                {
                    _nameOrUsernameDebounce.Filter = (string)e.Value;
                    await (_entryListGrid.RefreshDataAsync()).ConfigureAwait(false);
                });
            }, null, TimerValue, Timeout.Infinite); // 300ms delay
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
                }
            }

            return Task.CompletedTask;
        }

        protected override async Task OnInitializedAsync()
        {
            try
            {
                // Every page _must_ initialize the state manager
                await StateManagerInstance.InitializeAsync();

                var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
                _renderMode = localRenderMode.ToString();

                var mainEntryListQueryPageObject = new EntryListQueryPageObject();
                string mainJsonData = JsonConvert.SerializeObject(mainEntryListQueryPageObject);
                await vmEntryList.RefreshAsync(() => entryListPortal.FetchAsync(mainJsonData, ""));

                var groupToTournament = await groupToTournamentEditPortal.FetchAsync(Key);
                tournamentKey = groupToTournament.TTournamentKey;
                gameTypeKey = groupToTournament.TGameTypeKey;

                if (groupToTournament != null)
                {
                    CurrentGroupToTournament = groupToTournament;
                    groupToTournamentTitle = $"{groupToTournament.Name} {groupToTournament.TournamentName}";
                }

                var gameTypeItem = await gameTypePortal.FetchAsync(gameTypeKey);
                gameTypeName = gameTypeItem.Name;

                groupToTournamentViewModel.ModelPropertyChanged +=
                    async (s, e) => await InvokeAsync(() => StateHasChanged());

                if (success == "true")
                {
                    NotificationReference?.ShowSuccess("Successfully added Group to Tournament");
                }

                UserOnly = false;

                await groupToTournamentViewModel.RefreshAsync(() => groupToTournamentEditPortal.FetchAsync(Key));

                DefineItemsProviderLambda();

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
        private void DefineItemsProviderLambda()
        {
            _entryListProvider = async req =>
            {
                try
                {
                    var entryListQueryPageObject = new EntryListQueryPageObject()
                    {
                        Skip = req.StartIndex,
                        Take = req.Count,
                        SortBy = req.GetSortByProperties().FirstOrDefault().PropertyName,
                        SortDirection = req.GetSortByProperties().FirstOrDefault().Direction,
                        NameSearchTerm = "",
                        TypeSearchTerm = _typeFilter.Trim(),
                        TGroupToTournamentKeySearchTerm = Key ?? Guid.Empty,
                        UserIdSearchTerm = UserOnly ? await GetUserId() : Guid.Empty,
                        NameOrUsername = _nameOrUsernameDebounce.Filter,
                        UseNameOrUsername = true
                    };

                    string jsonData = JsonConvert.SerializeObject(entryListQueryPageObject);
                    await vmEntryList.RefreshAsync(() => entryListPortal.FetchAsync(jsonData, ""));
                    _totalCount = (await readOnlyEntryListTotalCount.FetchAsync(jsonData)).TotalCount;

                    StateHasChanged();

                    if (vmEntryList.Model != null)
                    {
                        return GridItemsProviderResult.From(
                            items: vmEntryList.Model.ToList(),
                            totalItemCount: _totalCount);
                    }
                    else
                    {
                        return GridItemsProviderResult.From(
                            items: (List<Entry>) [],
                            totalItemCount: 0);
                    }
                }
                catch (Exception ex)
                {
                    Logger.LogError(ex, "Data fetch failed.");
                    _errorMessage = $"Data fetch failed: {ex.Message}";
                    // Optionally log the error
                    return GridItemsProviderResult.From<Entry>(
                        items: (List<Entry>) [],
                        totalItemCount: 0);
                }
            };
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entryKey"></param>
        /// <param name="entryType"></param>
        /// <returns></returns>
        private Task EditEntry(Guid entryKey, string entryType)
        {

            switch (entryType)
            {
                case "Traditional":
                    NavigationManagerInstance.NavigateTo($"/customer/traditionalEntry/{entryKey}");
                    break;
                case "Fantasy":
                    NavigationManagerInstance.NavigateTo($"/customer/fantasyEntry/{entryKey}");
                    break;
                case "RandomPick":
                    NavigationManagerInstance.NavigateTo($"/customer/randomPickEntry");
                    break;

            }
            return Task.CompletedTask;
        }

        public async Task clickSave()
        {
            try
            {
                await groupToTournamentViewModel.SaveAsync();

                if (groupToTournamentViewModel.Exception == null)
                {
                    NotificationReference?.ShowSuccess($"{groupToTournamentTitle} successfully saved");
                }
                else
                {
                    NotificationReference?.ShowError($"GroupToTournament edit failed: {groupToTournamentViewModel.ViewModelErrorText}");
                }
            }
            catch
            {
                NotificationReference?.ShowError($"GroupToTournament save failed: {groupToTournamentViewModel.ViewModelErrorText}");
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="state"></param>
        public void AddNotification(string state)
        {
            switch (state)
            {
                case "error":
                    NotificationReference?.ShowError("Failed to save group");
                    break;
                case "success":
                    NotificationReference?.ShowSuccess("Successfully saved group");
                    break;
                default:
                    break;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private async Task MyEntriesChecked()
        {
            UserOnly = true;
            await InvokeAsync(async () =>
            {
                await _entryListGrid.RefreshDataAsync();
                StateHasChanged();
            });

        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private async Task AllEntriesChecked()
        {
            UserOnly = false;
            await InvokeAsync(async () =>
            {
                await _entryListGrid.RefreshDataAsync();
                StateHasChanged();
            });
        }
    }
}
