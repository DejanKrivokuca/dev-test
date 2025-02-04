using Ignyte.MOTB.Blazor.Client.Services;
using Ignyte.MOTB.BusinessLayer.Entries;
using Ignyte.MOTB.BusinessLayer.FantasyDraftedTeams;
using Ignyte.MOTB.BusinessLayer.GroupLeaderboardUsers;
using Ignyte.MOTB.BusinessLayer.Groups;
using Ignyte.MOTB.BusinessLayer.GroupToTournaments;
using Ignyte.MOTB.BusinessLayer.Tournaments;
using Ignyte.MOTB.DataAccess.Entries.Query;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.QuickGrid;

using Newtonsoft.Json;

using Telerik.Blazor;
using Telerik.Blazor.Components;

namespace Ignyte.MOTB.Blazor.Client.Pages.Customer.Groups
{
    public partial class EditGroup : CustomComponentBase
    {
        [Parameter]
        public Guid? Key { get; set; }

        [Parameter]
        [SupplyParameterFromQuery]
        public string? success { get; set; }

        [Parameter]
        [SupplyParameterFromQuery]
        public bool successSave { get; set; } = false;

        int LeaderboardUsersNumber = 5;
        private const int TimerValue = 300;

        public List<Group> listGroupsAll = new List<Group>();
        public List<Group> listGroupsForCurrentUser = new List<Group>();
        public List<Tournament> listTournaments = new List<Tournament>();
        public List<GroupToTournament> listGroupToTournament = new List<GroupToTournament>();
        public List<GroupLeaderboardUser> listGroupLeadeboardUser = new List<GroupLeaderboardUser>();
        public int numberOfMembers = 0;
        private string? originalShortName;

        private string _errorMessage = string.Empty;
        readonly PaginationState _pagination = new() { ItemsPerPage = 10 };
        QuickGrid<Entry> _entryListGrid = new();
        GridItemsProvider<Entry>? _entryListProvider;
        private int _totalCount = 0;

        private readonly DebounceFilter _nameOrTournamentNameDebounce = new DebounceFilter();

        private string _renderMode = "unknown";

        private bool _isLeader = false;

        private PageOperation _currentOperation = PageOperation.Edit;
        private string BracketName => string.IsNullOrEmpty(_nameOrTournamentNameDebounce.Filter) ? "Bracket name" : "Bracket name (F)";

        private string TournamentName => string.IsNullOrEmpty(_nameOrTournamentNameDebounce.Filter) ? "Tournament name" : "Tournament name (F)";
        public string WarningMessage { get; set; } = "";

        public bool IsInteractive { get; set; }
        public TelerikNotification? NotificationReference { get; set; }

        public Group? CurrentGroup { get; set; }


        private void NameOrTournamentClicked(ChangeEventArgs e)
        {
            if (e.Value == null) return;
            if (_nameOrTournamentNameDebounce.Filter == (string)e.Value) return;

            _nameOrTournamentNameDebounce.Timer?.Dispose();
            _nameOrTournamentNameDebounce.Timer = new Timer(async _ =>
            {
                await InvokeAsync(async () =>
                {
                    _nameOrTournamentNameDebounce.Filter = (string)e.Value;
                    await (_entryListGrid.RefreshDataAsync()).ConfigureAwait(false);
                });
            }, null, TimerValue, Timeout.Infinite); // 300ms delay
        }

        private async Task DeleteGroup(Guid? key)
        {
            if (key == null) return;
            vm.Model.Delete();
            await vm.SaveAsync();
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

                var mainEntryListQueryPageObject = new EntryListQueryPageObject()
                {
                    UserIdSearchTerm = await GetUserId(),
                    GroupKeySearchTerm = Key,
                    NameOrTournamentName = _nameOrTournamentNameDebounce.Filter,
                    UseNameOrTournamentName = true
                };
                string mainJsonData = JsonConvert.SerializeObject(mainEntryListQueryPageObject);
                await vmEntryList.RefreshAsync(() => entryListPortal.FetchAsync(mainJsonData, ""));

                vmEntryList.ModelPropertyChanged += async (s, e) => await InvokeAsync(() => StateHasChanged());
                vm.ModelPropertyChanged += async (s, e) => await InvokeAsync(() => StateHasChanged());
                listGroupsAll = (await groupListPortal.FetchAsync()).ToList();
                listTournaments = (await tournamentListForGroupPortal.FetchAsync(Key)).ToList();

                var currentUserId = await GetUserId();
                listGroupsForCurrentUser = (await groupListPortal.FetchAsync(currentUserId)).ToList();
                ShowNotifications();

                var targetGroup = listGroupsForCurrentUser.FirstOrDefault(group => group.Key == Key);
                var groupLeaderboardUsersAll = (await groupLeaderboardUserListPortal.FetchAsync(Key)).ToList();
                listGroupLeadeboardUser = groupLeaderboardUsersAll.Take(LeaderboardUsersNumber).ToList();

                if (targetGroup != null)
                {
                    numberOfMembers = targetGroup.NumberOfMembers;
                    CurrentGroup = targetGroup;
                }

                await vm.RefreshAsync(() => groupEditPortal.FetchAsync(Key));
                originalShortName = vm.Model.ShortName;


                if (vm.Model.LeaderTIdentityUserId.Equals(await GetUserId()) && vm.Model != null)
                {
                    _isLeader = true;
                }

                DefineItemsProviderLambda();
            }
            catch (Exception ex)
            {
                NotificationReference?.ShowError($"Failed to load group: {ex.Message}");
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
                        GroupKeySearchTerm = Key,
                        UserIdSearchTerm = await GetUserId(),
                        NameOrTournamentName = _nameOrTournamentNameDebounce.Filter,
                        UseNameOrTournamentName = true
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
                            items: (List<Entry>)[],
                            totalItemCount: 0);
                    }
                }
                catch (Exception ex)
                {
                    Logger.LogError(ex, "Data fetch failed.");
                    NotificationReference?.ShowError($"Data fetch failed: {ex.Message}");
                    _errorMessage = $"Data fetch failed: {ex.Message}";
                    // Optionally log the error
                    return GridItemsProviderResult.From<Entry>(
                        items: (List<Entry>)[],
                        totalItemCount: 0);
                }
            };
        }

        private void ShowNotifications()
        {
            if (successSave)
            {
                NotificationReference?.Show(NotificationService.GetSuccessNotificationModel("Successfully joined group"));
            }
            if (success == "true")
            {
                NotificationReference?.Show(NotificationService.GetSuccessNotificationModel("Successfully joined the group"));
            }
            else if (success == "alreadyjoined")
            {
                NotificationReference?.Show(NotificationService.GetInfoNotificationModel("Group is already joined"));
            }
        }

        public async Task clickSave()
        {

            if (originalShortName != vm.Model.ShortName)
            {
                if (listGroupsAll.Any(group => group.ShortName == vm.Model.ShortName))
                {
                    WarningMessage = $"The ShortName '{vm.Model.ShortName}' already exists.";
                    AddNotification("error");
                    return;
                }
                else
                {
                    WarningMessage = string.Empty;

                    try
                    {
                        switch (_currentOperation)
                        {
                            case PageOperation.Add:
                                vm.Model.CreatedBy = await GetUserName();
                                await vm.SaveAsync();
                                break;
                            case PageOperation.Edit:
                                vm.Model.LastUpdatedBy = await GetUserName();
                                await vm.SaveAsync();
                                break;
                            default:
                                break;
                        }

                        if (vm.Exception == null)
                        {
                            NavigationManagerInstance
                            .NavigateTo(
                                NavigationManagerInstance
                                    .GetUriWithQueryParameters($"/customer/dashboard",
                                        new Dictionary<string, object?>
                                        {
                                            ["successSave"] = true
                                        }));
                        }
                        else
                        {
                            NotificationReference?.ShowError($"Group edit failed: {vm.ViewModelErrorText}");
                        }
                    }
                    catch
                    {
                        NotificationReference?.ShowError($"Country save failed: {vm.ViewModelErrorText}");
                    }
                }
            }
            else
            {
                try
                {
                    WarningMessage = string.Empty;

                    switch (_currentOperation)
                    {
                        case PageOperation.Add:
                            vm.Model.CreatedBy = await GetUserName();
                            await vm.SaveAsync();
                            break;
                        case PageOperation.Edit:
                            vm.Model.LastUpdatedBy = await GetUserName();
                            await vm.SaveAsync();
                            break;
                        default:
                            break;
                    }

                    if (vm.Exception != null)
                    {
                        NotificationReference?.ShowError($"Country save failed: {vm.ViewModelErrorText}");
                    }
                }
                catch
                {
                    NotificationReference?.ShowError($"Country save failed: {vm.ViewModelErrorText}");
                }

            }
        }

        public void AddNotification(string state)
        {
            switch (state)
            {
                case "error":
                    NotificationReference?.Show(new NotificationModel()
                    {
                        Text = "Failed to save group",
                        ThemeColor = ThemeConstants.Notification.ThemeColor.Error
                    });
                    break;
                case "success":
                    NotificationReference?.Show(new NotificationModel()
                    {
                        Text = "Successfully saved group",
                        ThemeColor = ThemeConstants.Notification.ThemeColor.Success
                    });
                    break;
                default:
                    break;
            }
        }

        public async void ActiveTournamentsRowClicked(Guid? tournamentKey, string gameType)
        {
            // Validate
            listGroupToTournament = (await groupToTournamentListForGroupPortal.FetchAsync(Key)).ToList();
            var groupTournaments = listGroupToTournament.Where(gt => gt.TTournamentKey == tournamentKey && gt.GameTypeName == gameType).ToList();
            if (groupTournaments.Count() != 1)
            {
                throw new Exception($"Group id:{Key} and tournament id: {tournamentKey} can have only 1 connection.Database shows that there are {groupTournaments.Count()} connecitons");
            }
            var groupTournamentKey = groupTournaments.First().Key;

            // Navigate
            NavigationManagerInstance.NavigateTo($"/customer/grouptournamentedit/{groupTournamentKey}");
        }

        public async void NewEntryButtonClicked(Guid? tournamentKey, string gameType)
        {
            // Validate
            listGroupToTournament = (await groupToTournamentListForGroupPortal.FetchAsync(Key)).ToList();
            var groupTournaments = listGroupToTournament.Where(gt => gt.TTournamentKey == tournamentKey && gt.GameTypeName == gameType).ToList();
            if (groupTournaments.Count() != 1)
            {
                throw new Exception($"Group id:{Key} and tournament id: {tournamentKey} can have only 1 connection.Database shows that there are {groupTournaments.Count()} connecitons");
            }
            var groupTournamentKey = groupTournaments.First().Key;

            // Navigate
            switch (gameType)
            {
                case GameTypes.Traditional:
                    NavigationManagerInstance.NavigateTo($"/customer/traditionalEntry?groupToTournamentId={groupTournamentKey}");
                    break;
                case GameTypes.Fantasy:
                    NavigationManagerInstance.NavigateTo($"/customer/fantasyEntry?groupToTournamentId={groupTournamentKey}");
                    break;
                case GameTypes.RandomPick:
                    NavigationManagerInstance.NavigateTo($"/customer/randomPickEntry?groupToTournamentId={groupTournamentKey}");
                    break;
                default:
                    throw new Exception($"Group id:{Key} and tournament id: {tournamentKey} not allowed game type {gameType}");
            }
        }

        private struct GameTypes 
        {
            public const string Traditional = "Traditional";
            public const string Fantasy = "Fantasy";
            public const string RandomPick = "Random pick";
        };
    }
}
