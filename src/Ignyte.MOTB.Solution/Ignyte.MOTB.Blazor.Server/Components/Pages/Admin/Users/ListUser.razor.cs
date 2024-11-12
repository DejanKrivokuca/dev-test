using Ignyte.MOTB.Blazor.Client.RenderModeElements;
using Ignyte.MOTB.BusinessLayer.Users;
using Ignyte.MOTB.DataAccess.Users.Query;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.QuickGrid;
using Newtonsoft.Json;

namespace Ignyte.MOTB.Blazor.Server.Components.Pages.Admin.Users
{
    public partial class ListUser : ComponentBase
    {
        private const int TimerUsername = 300;
        private Timer? _timerId;
        private Timer? _timerUsername;
        private Timer? _timerEmail;

        // Paging
        readonly PaginationState _pagination = new() { ItemsPerPage = 10 };
        QuickGrid<User> _userListGrid = new();
        private string _errorMessage = string.Empty;
        public bool IsInteractive { get; set; }
        private string _renderMode = "unknown";

        //https://www.youtube.com/watch?v=fW-rx2ONPGM
        private string _idFilter = string.Empty;
        private string _usernameFilter = string.Empty;
        private string _emailFilter = string.Empty;
        private int _totalCount = 0;

        private string Id => string.IsNullOrEmpty(_idFilter) ? "ID" : "ID (F)";
        private string Username => string.IsNullOrEmpty(_usernameFilter) ? "Username" : "Username (F)";
        private string Email => string.IsNullOrEmpty(_emailFilter) ? "Email" : "Email (F)";

        GridItemsProvider<User>? _userListProvider;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="e"></param>
        private void IdClicked(ChangeEventArgs e)
        {
            if (e.Value == null) return;
            if (_idFilter == (string)e.Value) return;

            _timerId?.Dispose();
            _timerId = new Timer(
                async _ =>
                {
                    await InvokeAsync(async () =>
                    {
                        _idFilter = (string)e.Value;
                        await (_userListGrid.RefreshDataAsync()).ConfigureAwait(false);
                    });
                },
                null,
                TimerUsername,
                Timeout.Infinite
            ); // 300ms delay
        }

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

                var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
                _renderMode = localRenderMode.ToString();

                _pagination.TotalItemCountChanged += (sender, eventArgs) => StateHasChanged();

                var mainUserListQueryPageObject = new UserListQueryPageObject();
                string mainJsonData = JsonConvert.SerializeObject(mainUserListQueryPageObject);
                await vm.RefreshAsync(() => userListPortal.FetchAsync(mainJsonData));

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
                            IdSearchTerm = _idFilter.Trim(),
                            UsernameSearchTerm = _usernameFilter.Trim(),
                            EmailSearchTerm = _emailFilter.Trim()
                        };

                        string jsonData = JsonConvert.SerializeObject(userListQueryPageObject);
                        await vm.RefreshAsync(() => userListPortal.FetchAsync(jsonData, ""));
                        _totalCount = (await readOnlyUserListTotalCount.FetchAsync(jsonData)).TotalCount;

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
                                items: (List<User>) [],
                                totalItemCount: 0);
                        }
                    }
                    catch (Exception ex)
                    {
                        Logger.LogError(ex, "Data fetch failed.");
                        _errorMessage = $"Data fetch failed: {ex.Message}";
                        // Optionally log the error
                        return GridItemsProviderResult.From<User>(
                            items: (List<User>) [],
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
        private async Task DeleteUserAsync(Guid? id)
        {
            if (id != null)
            {
                ApplicationUser? user = await UserManager.FindByIdAsync(id.ToString()!);

                if (user != null)
                {
                    await UserManager.DeleteAsync(user);
                    StateHasChanged();
                    await _userListGrid.RefreshDataAsync();
                }
                else
                {
                    throw new Exception("User for delete not found");
                }
            }
        }
    }
}
