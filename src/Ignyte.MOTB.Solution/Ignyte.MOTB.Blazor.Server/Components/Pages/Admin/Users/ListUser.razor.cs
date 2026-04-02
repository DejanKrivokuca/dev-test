using Csla;

using Ignyte.MOTB.Blazor.Client.Services;
using Ignyte.MOTB.BusinessLayer.Commands;
using Ignyte.MOTB.BusinessLayer.Users;
using Ignyte.MOTB.DataAccess.Users;
using Ignyte.MOTB.DataAccess.Users.Query;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.QuickGrid;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Localization;

using Newtonsoft.Json;

using System.Reflection;

using Telerik.Blazor;
using Telerik.Blazor.Components;
using Telerik.SvgIcons;

using Commands = Ignyte.MOTB.BusinessLayer.Commands;
using User = Ignyte.MOTB.BusinessLayer.Users.User;
using SharedResources = Ignyte.MOTB.Blazor.Server.Resources.SharedResources;

namespace Ignyte.MOTB.Blazor.Server.Components.Pages.Admin.Users
{
    public partial class ListUser : ComponentBase
    {
        [Parameter] public string OperationState { get; set; } = string.Empty;
        
        [SupplyParameterFromQuery(Name = "successSave")] public bool SuccessSave { get; set; } = false;
        [SupplyParameterFromQuery(Name = "successCreate")] public bool SuccessCreate { get; set; } = false;

        private const int TimerUsername = 300;
        private Timer? _timerUsername;
        private Timer? _timerEmail;
        private Timer? _timerFistName;
        private Timer? _timerLastName;

        // Paging
        private readonly PaginationState _pagination = new() { ItemsPerPage = 10 };
        private QuickGrid<User> _userListGrid = new();

        public bool IsInteractive { get; set; }
        private string _renderMode = "unknown";

        //https://www.youtube.com/watch?v=fW-rx2ONPGM
        private string _usernameFilter = string.Empty;
        private string _emailFilter = string.Empty;
        private string _firstNameFilter = string.Empty;
        private string _lastNameFilter = string.Empty;
        private string _userTypeFilter = string.Empty;
        private int _totalCount = 0;

        private string Username => string.IsNullOrEmpty(_usernameFilter) ? Localizer["Table_Username"] : $"{Localizer["Table_Username"]} (F)";
        private string Email => string.IsNullOrEmpty(_emailFilter) ? Localizer["Table_Email"] : $"{Localizer["Table_Email"]} (F)";
        private string FistName => string.IsNullOrEmpty(_firstNameFilter) ? Localizer["Table_FirstName"] : $"{Localizer["Table_FirstName"]} (F)";
        private string LastName => string.IsNullOrEmpty(_lastNameFilter) ? Localizer["Table_LastName"] : $"{Localizer["Table_LastName"]} (F)";
        private string ActiveRole => Localizer["Table_ActiveRole"];

        private GridItemsProvider<User>? _userListProvider;

        // Fake user deletion options
        private bool _showFakeUserDeleteOptions = false;
        private Guid? _selectedTournamentKey = null;
        private List<Commands.TournamentInfo> _tournamentsWithFakeUsers = [];

        private string _usernameForDelete = string.Empty;
        private Guid? _userIdForDelete;

        private bool _deleteDisabled = true;
        private bool _confirmDelete = false;
        
        private bool _deleteAllFakeUsersDisabled = true;
        private bool _confirmDeleteAllFakeUsers = false;


        private string _fakeUserTournamentNameForDelete = string.Empty;
        
        private bool _deleteFakeUsersForTournamentDisabled = true;
        private bool _confirmDeleteFakeUsersForTournament = false;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="e"></param>
        private void UsernameClicked(ChangeEventArgs e)
        {
            if (e.Value == null) return;
            if (_usernameFilter == (string)e.Value) return;

            _timerUsername?.Dispose();
            _timerUsername = new Timer(async _ =>
            {
                await InvokeAsync(async () =>
                {
                    _usernameFilter = (string)e.Value;
                    await (_userListGrid.RefreshDataAsync()).ConfigureAwait(false);
                });
            }, null, TimerUsername, Timeout.Infinite); // 300ms delay
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="e"></param>
        private void EmailClicked(ChangeEventArgs e)
        {
            if (e.Value == null) return;
            if (_emailFilter == (string)e.Value) return;

            _timerEmail?.Dispose();
            _timerEmail = new Timer(async _ =>
            {
                await InvokeAsync(async () =>
                {
                    _emailFilter = (string)e.Value;
                    await (_userListGrid.RefreshDataAsync()).ConfigureAwait(false);
                });
            }, null, TimerUsername, Timeout.Infinite); // 300ms delay
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="e"></param>
        private void FistNameClicked(ChangeEventArgs e)
        {
            if (e.Value == null) return;
            if (_firstNameFilter == (string)e.Value) return;

            _timerFistName?.Dispose();
            _timerFistName = new Timer(async _ =>
            {
                await InvokeAsync(async () =>
                {
                    _firstNameFilter = (string)e.Value;
                    await (_userListGrid.RefreshDataAsync()).ConfigureAwait(false);
                });
            }, null, TimerUsername, Timeout.Infinite); // 300ms delay
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="e"></param>
        private void LastNameClicked(ChangeEventArgs e)
        {
            if (e.Value == null) return;
            if (_lastNameFilter == (string)e.Value) return;

            _timerLastName?.Dispose();
            _timerLastName = new Timer(async _ =>
            {
                await InvokeAsync(async () =>
                {
                    _lastNameFilter = (string)e.Value;
                    await (_userListGrid.RefreshDataAsync()).ConfigureAwait(false);
                });
            }, null, TimerUsername, Timeout.Infinite); // 300ms delay
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="e"></param>
        /// <returns></returns>
        private async Task UserTypeFilterChanged(ChangeEventArgs e)
        {
            if (e.Value != null)
            {
                var selectedType = e.Value?.ToString() ?? string.Empty;
                switch (selectedType)
                {
                    case Constants.UserType.Value.All:
                    case Constants.UserType.Value.Fake:
                    case Constants.UserType.Value.Real:
                        _userTypeFilter = selectedType;
                        break;
                    default:
                        _userTypeFilter = string.Empty;
                        break;

                }
                await (_userListGrid.RefreshDataAsync()).ConfigureAwait(false);
            }
            else
            {
                _userTypeFilter = string.Empty;
                await (_userListGrid.RefreshDataAsync()).ConfigureAwait(false);
            }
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
        /// <returns></returns>
        protected override async Task OnInitializedAsync()
        {
            try
            {
                // Every page _must_ initialize the state manager
                await StateManagerInstance.InitializeAsync();

                var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
                _renderMode = localRenderMode.ToString();

                _pagination.TotalItemCountChanged += (sender, eventArgs) => StateHasChanged();

                if (localRenderMode is RenderModes.WasmInteractive or RenderModes.ServerInteractive)
                {
                    IsInteractive = true;
                    var mainUserListQueryPageObject = new UserListQueryPageObject();
                    string mainJsonData = JsonConvert.SerializeObject(mainUserListQueryPageObject);
                    await userListVm.RefreshAsync(() => userListDataPortal.FetchAsync(mainJsonData));

                    if (SuccessSave)
                    {
                        TNS.ShowSuccess(Localizer["Success_UserSaved"], NotificationTarget.Server);
                    }

                    if (SuccessCreate)
                    {
                        TNS.ShowSuccess(Localizer["Success_UserCreated"], NotificationTarget.Server);
                    }

                    DefineItemsProviderLambda();
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Initialization failed.");
                TNS.ShowError(string.Format(Localizer["Error_InitializationFailed"], ex.Message), NotificationTarget.Server);
            }

        }

        /// <summary>
        /// 
        /// </summary>
        private void DefineItemsProviderLambda()
        {
            _userListProvider = async req =>
            {
                try
                {
                    var userListQueryPageObject = new UserListQueryPageObject()
                    {
                        Skip = req.StartIndex,
                        Take = req.Count,
                        SortBy = req.GetSortByProperties().FirstOrDefault().PropertyName,
                        SortDirection = req.GetSortByProperties().FirstOrDefault().Direction,
                        UsernameSearchTerm = _usernameFilter.Trim(),
                        EmailSearchTerm = _emailFilter.Trim(),
                        FirstNameSearchTerm = _firstNameFilter.Trim(),
                        LastNameSearchTerm = _lastNameFilter.Trim(),
                        FakeUserSearchTerm = string.IsNullOrEmpty(_userTypeFilter) ? "All" : _userTypeFilter
                    };

                    string jsonData = JsonConvert.SerializeObject(userListQueryPageObject);
                    await userListVm.RefreshAsync(() => userListDataPortal.FetchAsync(jsonData, ""));
                    _totalCount = (await readOnlyUserListTotalCountDataPortal.FetchAsync(jsonData)).TotalCount;

                    StateHasChanged();

                    if (userListVm.Model != null)
                    {
                        return GridItemsProviderResult.From(
                            items: userListVm.Model.ToList(),
                            totalItemCount: _totalCount);
                    }
                    else
                    {
                        return GridItemsProviderResult.From(
                            items: (List<User>)[],
                            totalItemCount: 0);
                    }
                }
                catch (Exception ex)
                {
                    Logger.LogError(ex, "Data fetch failed.");
                    TNS.ShowError(string.Format(Localizer["Error_DataFetchFailedWithMessage"], ex.Message), NotificationTarget.Server);
                    // Optionally log the error
                    return GridItemsProviderResult.From(
                        items: (List<User>)[],
                        totalItemCount: 0);
                }
            };
        }


        /// <summary>
        /// Delete individual user using CSLA Command
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        private async Task DeleteUserAsync(Guid? userId)
        {
            try
            {
                if (userId == null) return;

                // Use direct DataPortal.DeleteAsync to bypass Fetch+Delete+Save pattern.
                // This avoids triggering Required validation rules on FirstName/LastName
                // which block deletion when those fields are empty.
                await userPortal.DeleteAsync(userId.Value);

                TNS.ShowSuccess(Localizer["Success_UserDeleted"]);

                await userRoleVm.RefreshAsync(() => userRoleDataPortal.FetchAsync(userId));
                await UserDbHelper.DeleteUserAsync(UserManager, userRoleVm, userId.Value);
                await _userListGrid.RefreshDataAsync();
            }
            catch (Csla.DataPortalException dpEx)
            {
                Logger.LogError(dpEx, "Delete user failed via DataPortal.");
                var message = dpEx.BusinessException?.Message ?? dpEx.Message;
                TNS.ShowError(string.Format(Localizer["Error_DeleteFailedWithMessage"], message));
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Delete user failed.");
                TNS.ShowError(string.Format(Localizer["Error_DeleteFailedWithException"], ex.Message), NotificationTarget.Server);
            }

            _deleteDisabled = true;
            _confirmDelete = false;
        }

        private async Task UnlockUserAsync(Guid? userId)
        {
            try
            {
                if (userId == null) return;
                var cmd = await unlockUserPortal.ExecuteAsync(userId.Value);
                if (cmd.Success)
                {
                    TNS.ShowSuccess(Localizer["Admin_User_UnlockSuccess"]);
                    await _userListGrid.RefreshDataAsync();
                }
                else
                {
                    TNS.ShowError(Localizer["Admin_User_UnlockFailed"]);
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Unlock user failed.");
                TNS.ShowError(Localizer["Admin_User_UnlockFailed"]);
            }
        }

        /// <summary>
        /// Delete all fake users (FakeUser=1) using CSLA Command
        /// </summary>
        /// <returns></returns>
        private async Task DeleteAllFakeUsersAsync()
        {
            try
            {
                var command = await deleteAllFakeUsersPortal.ExecuteAsync();
                await _userListGrid.RefreshDataAsync();
                TNS.ShowSuccess(string.Format(Localizer["Success_DeletedFakeUsers"], command.DeletedCount), NotificationTarget.Server);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Delete all fake users failed.");
                TNS.ShowError(string.Format(Localizer["Error_DeleteFailedWithException"], ex.Message), NotificationTarget.Server);
            }

            _deleteAllFakeUsersDisabled = true;
            _confirmDeleteAllFakeUsers = false;
        }

        /// <summary>
        /// Delete fake users for specific tournament using CSLA Command
        /// </summary>
        /// <returns></returns>
        private async Task DeleteFakeUsersByTournamentAsync()
        {
            try
            {
                if (_selectedTournamentKey == null)
                {
                    TNS.ShowWarning(Localizer["Warning_SelectTournament"], NotificationTarget.Server);
                    return;
                }

                var command = await deleteFakeUsersForTournamentPortal.ExecuteAsync(_selectedTournamentKey.Value);
                await _userListGrid.RefreshDataAsync();
                var selectedTournament =
                    _tournamentsWithFakeUsers.FirstOrDefault(tournament => tournament.Key == _selectedTournamentKey);

                if (selectedTournament != null)
                {
                    _fakeUserTournamentNameForDelete = $"{selectedTournament.Name} ({selectedTournament.Year})";
                }
                TNS.ShowSuccess(string.Format(Localizer["Success_DeletedFakeUsersForTournament"], command.DeletedCount, _fakeUserTournamentNameForDelete), NotificationTarget.Server);

                // Refresh tournament list
                await LoadTournamentsWithFakeUsersAsync();
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Delete fake users by tournament failed.");
                TNS.ShowError(string.Format(Localizer["Error_DeleteFailedWithException"], ex.Message), NotificationTarget.Server);
            }

            _deleteFakeUsersForTournamentDisabled = true;
            _confirmDeleteFakeUsersForTournament = false;
            _selectedTournamentKey = null;
            _fakeUserTournamentNameForDelete = string.Empty;
        }

        /// <summary>
        /// Toggle fake user delete options visibility and load tournaments if needed
        /// </summary>
        private async Task ToggleFakeUserDeleteOptions()
        {
            _showFakeUserDeleteOptions = !_showFakeUserDeleteOptions;

            if (_showFakeUserDeleteOptions && _tournamentsWithFakeUsers.Count == 0)
            {
                await LoadTournamentsWithFakeUsersAsync();
            }

            StateHasChanged();
        }

        /// <summary>
        /// Load tournaments that have fake users (optimized - single backend call)
        /// </summary>
        private async Task LoadTournamentsWithFakeUsersAsync()
        {
            try
            {
                var command = await getTournamentsWithFakeUsersPortal.ExecuteAsync();
                _tournamentsWithFakeUsers = command.Tournaments.ToList();
                Logger.LogInformation("Loaded {Count} tournaments with fake users", _tournamentsWithFakeUsers.Count);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Failed to load tournaments with fake users.");
                TNS.ShowError(string.Format(Localizer["Error_LoadTournamentsFailed"], ex.Message), NotificationTarget.Server);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="username"></param>
        /// <param name="userId"></param>
        private void ConfirmForDelete(string username, Guid? userId)
        {
            _usernameForDelete = username;
            _userIdForDelete = userId;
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

        private void OnAllFakeUsersRadioChange(ChangeEventArgs e)
        {
            if (bool.TryParse(e.Value?.ToString(), out bool value))
            {
                _confirmDeleteAllFakeUsers = value;
                _deleteAllFakeUsersDisabled = !_deleteAllFakeUsersDisabled;
                StateHasChanged(); // Eksplicitno osvežavanje
            }
        }


        private void OnFakeUsersForTournamentRadioChange(ChangeEventArgs e)
        {
            if (bool.TryParse(e.Value?.ToString(), out bool value))
            {
                _confirmDeleteFakeUsersForTournament = value;
                _deleteFakeUsersForTournamentDisabled = !_deleteFakeUsersForTournamentDisabled;
                StateHasChanged(); // Eksplicitno osvežavanje
            }
        }

        private void ConfirmForDeleteFakeUsersForTournament()
        {
            if (_selectedTournamentKey != null)
            {
                var selectedTournament =
                    _tournamentsWithFakeUsers.FirstOrDefault(tournament => tournament.Key == _selectedTournamentKey);

                if (selectedTournament != null)
                {
                    _fakeUserTournamentNameForDelete = $"{selectedTournament.Name} ({selectedTournament.Year})";
                }
            }

        }
    }
}
