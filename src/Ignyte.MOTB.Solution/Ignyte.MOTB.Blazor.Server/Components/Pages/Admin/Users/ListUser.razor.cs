using Ignyte.MOTB.Blazor.Client.Services;
using Ignyte.MOTB.BusinessLayer.Users;
using Ignyte.MOTB.DataAccess.Users;
using Ignyte.MOTB.DataAccess.Users.Query;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.QuickGrid;
using Microsoft.AspNetCore.Identity;
using Newtonsoft.Json;
using Telerik.Blazor;
using Telerik.Blazor.Components;
using Telerik.SvgIcons;

namespace Ignyte.MOTB.Blazor.Server.Components.Pages.Admin.Users
{
    public partial class ListUser : ComponentBase
    {
        [Parameter] public string OperationState { get; set; } = String.Empty;
        
        public TelerikNotification? NotificationReference { get; set; }
        [SupplyParameterFromQuery] public bool successSave { get; set; } = false;
        [SupplyParameterFromQuery] public bool successCreate { get; set; } = false;


        private const int TimerUsername = 300;
        private Timer? _timerUsername;
        private Timer? _timerEmail;
        private Timer? _timerFistName;
        private Timer? _timerLastName;

        // Paging
        readonly PaginationState _pagination = new() { ItemsPerPage = 10 };
        QuickGrid<BusinessLayer.Users.User> _userListGrid = new();
        private string _errorMessage = string.Empty;
        public bool IsInteractive { get; set; }
        private string _renderMode = "unknown";

        //https://www.youtube.com/watch?v=fW-rx2ONPGM
        private string _usernameFilter = string.Empty;
        private string _emailFilter = string.Empty;
        private string _firstNameFilter = string.Empty;
        private string _lastNameFilter = string.Empty;
        private int _totalCount = 0;

        private string Username => string.IsNullOrEmpty(_usernameFilter) ? "Username" : "Username (F)";
        private string Email => string.IsNullOrEmpty(_emailFilter) ? "Email" : "Email (F)";
        private string FistName => string.IsNullOrEmpty(_firstNameFilter) ? "First name" : "First name (F)";
        private string LastName => string.IsNullOrEmpty(_lastNameFilter) ? "Last name" : "Last name (F)";
        public string ActiveRole =>  "Active role";

        GridItemsProvider<BusinessLayer.Users.User>? _userListProvider;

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

                Console.WriteLine($"OperationState: {OperationState}");

                var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
                _renderMode = localRenderMode.ToString();

                _pagination.TotalItemCountChanged += (sender, eventArgs) => StateHasChanged();

                var mainUserListQueryPageObject = new UserListQueryPageObject();
                string mainJsonData = JsonConvert.SerializeObject(mainUserListQueryPageObject);
                await userListVm.RefreshAsync(() => userListDataPortal.FetchAsync(mainJsonData));

                if (successSave)
                {
                    NotificationReference?.Show(new NotificationModel()
                    {
                        Closable = true,
                        Text = $"User successfully saved",
                        ThemeColor = ThemeConstants.Notification.ThemeColor.Success
                    });
                }

                if (successCreate)
                {
                    NotificationReference?.Show(new NotificationModel()
                    {
                        Closable = true,
                        Text = $"User successfully created",
                        ThemeColor = ThemeConstants.Notification.ThemeColor.Success
                    });
                }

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
                            LastNameSearchTerm = _lastNameFilter.Trim()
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
                                items: (List<BusinessLayer.Users.User>) [],
                                totalItemCount: 0);
                        }
                    }
                    catch (Exception ex)
                    {
                        Logger.LogError(ex, "Data fetch failed.");
                        _errorMessage = $"Data fetch failed: {ex.Message}";
                        // Optionally log the error
                        return GridItemsProviderResult.From<BusinessLayer.Users.User>(
                            items: (List<BusinessLayer.Users.User>) [],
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
        /// <param name="id"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        private async Task DeleteUserAsync(Guid? UserId)
        {
            if (UserId != null)
            {
                await userRoleVm.RefreshAsync(() => userRoleDataPortal.FetchAsync(UserId));

                await UserDbHelper.DeleteUserAsync(UserManager, userRoleVm, (Guid)UserId!);

                await (_userListGrid.RefreshDataAsync()).ConfigureAwait(false);
            }
        }
    }
}
