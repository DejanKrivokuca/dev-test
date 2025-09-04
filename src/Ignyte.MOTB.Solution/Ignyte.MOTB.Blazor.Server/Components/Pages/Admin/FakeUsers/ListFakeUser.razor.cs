using Ignyte.MOTB.BusinessLayer.FakeUsers;
using Ignyte.MOTB.DataAccess.FakeUsers.Query;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.QuickGrid;
using Newtonsoft.Json;

namespace Ignyte.MOTB.Blazor.Server.Components.Pages.Admin.FakeUsers
{
    public partial class ListFakeUser : ComponentBase
    {
        private const int TimerValue = 300;
        private Timer? _timerUsername;
        private Timer? _timerEmail;

        // Paging
        private readonly PaginationState _pagination = new() { ItemsPerPage = 10 };
        private QuickGrid<FakeUser> _fakeUserListGrid = new();

        public bool IsInteractive { get; set; }

        private string _usernameFilter = string.Empty;
        private string _emailFilter = string.Empty;
        private string _renderMode = "unknown";
        private int _totalCount = 0;

        private string Username => string.IsNullOrEmpty(_usernameFilter) ? "Username" : "Username (F)";
        private string Email => string.IsNullOrEmpty(_emailFilter) ? "Email" : "Email (F)";

        private GridItemsProvider<FakeUser>? _fakeUserListProvider;


        [Parameter]
        [SupplyParameterFromQuery]
        public bool successSave { get; set; } = false;

        public ListFakeUser() { }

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
                    await (_fakeUserListGrid.RefreshDataAsync()).ConfigureAwait(false);
                });
            }, null, TimerValue, Timeout.Infinite); // 300ms delay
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
                    await (_fakeUserListGrid.RefreshDataAsync()).ConfigureAwait(false);
                });
            }, null, TimerValue, Timeout.Infinite); // 300ms delay
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        private async Task DeleteFakeUser(Guid? key)
        {
            try
            {
                if (key == null) return;
                vm.Model.Remove(vm.Model.First(p => p.Key == key));
                await vm.Model.SaveAndMergeAsync();
                StateHasChanged();
                await _fakeUserListGrid.RefreshDataAsync();
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Delete failed.");
                // Optionally log the error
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

                    var mainFakeUserListQueryPageObject = new FakeUserListQueryPageObject();
                    var mainJsonData = JsonConvert.SerializeObject(mainFakeUserListQueryPageObject);
                    await vm.RefreshAsync(() => fakeUserListPortal.FetchAsync(mainJsonData, ""));
                }

                if (successSave)
                {
                    TNS.ShowSuccess("Successfully saved fakeUsers", NotificationTarget.Server);
                }

                DefineListProviderLambda();
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Initialization failed.");
                TNS.ShowError($"Initialization failed. {ex.Message}", NotificationTarget.Server);
                // Optionally log the error
            }
        }

        /// <summary>
        /// 
        /// </summary>
        private void DefineListProviderLambda()
        {
            _fakeUserListProvider = async req =>
            {
                try
                {
                    var fakeUserListQueryPageObject = new FakeUserListQueryPageObject()
                    {
                        Skip = req.StartIndex,
                        Take = req.Count,
                        SortBy = req.GetSortByProperties().FirstOrDefault().PropertyName,
                        SortDirection = req.GetSortByProperties().FirstOrDefault().Direction,
                        UsernameSearchTerm = _usernameFilter.Trim(),
                        EmailSearchTerm = _emailFilter.Trim(),
                    };

                    var jsonData = JsonConvert.SerializeObject(fakeUserListQueryPageObject);
                    await vm.RefreshAsync(() => fakeUserListPortal.FetchAsync(jsonData, ""));
                    _totalCount = (await readOnlyFakeUserListTotalCount.FetchAsync(jsonData)).TotalCount;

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
                            items: (List<FakeUser>)[],
                            totalItemCount: 0);
                    }
                }
                catch (Exception ex)
                {
                    Logger.LogError(ex, "Data fetch failed.");
                    TNS.ShowError($"Data fetch failed. {ex.Message}", NotificationTarget.Server);
                    // Optionally log the error
                    return GridItemsProviderResult.From<FakeUser>(
                        items: (List<FakeUser>)[],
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

