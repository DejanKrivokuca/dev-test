using Ignyte.MOTB.BusinessLayer.Users;
using Microsoft.AspNetCore.Components;
using System.Security.Claims;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Microsoft.AspNetCore.Components.Authorization;
using Telerik.Blazor.Components;
using Ignyte.MOTB.BusinessLayer.GroupUserInvites;
using Ignyte.MOTB.DataAccess.GroupUserInvites.Query;
using Microsoft.AspNetCore.Components.QuickGrid;
using Newtonsoft.Json;

namespace Ignyte.MOTB.Blazor.Client.Pages.Customer.Groups.Section
{
    public partial class Members : ComponentBase
    {
        public List<User> listUsersByGroupId = new List<User>();
        //public List<GroupUserInvite> pendingInvites = new List<GroupUserInvite>();
        private AuthenticationState authState = null!;

        // Paging
        readonly PaginationState _pagination = new() { ItemsPerPage = 10 };
        QuickGrid<GroupUserInvite> _groupUserInviteListGrid = new();

        private string _renderMode = "unknown";
        private string _errorMessage = string.Empty;
        public bool IsInteractive { get; set; }


        private int _totalCount = 0;

        [Parameter]
        public Guid? GroupKey { get; set; }

        GridItemsProvider<GroupUserInvite>? _groupUserInviteListProvider;

        public TelerikNotification? NotificationReference { get; set; }

        private IEnumerable<string> GetRoles()
        {
            return authState.User.FindAll(ClaimTypes.Role).Select(c => c.Value);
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

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override async Task OnInitializedAsync()
        {
            try
            {
                await StateManagerInstance.InitializeAsync();
                _pagination.TotalItemCountChanged += (sender, eventArgs) => StateHasChanged();

                var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
                _renderMode = localRenderMode.ToString();

                var mainGroupUserInviteListQueryPageObject = new GroupUserInviteListQueryPageObject();
                var mainJsonData = JsonConvert.SerializeObject(mainGroupUserInviteListQueryPageObject);
                await vmGroupUserInviteList.RefreshAsync(() => groupUserInviteListPortal.FetchAsync(mainJsonData, ""));

                listUsersByGroupId = (await userListPortal.FetchAsync(GroupKey)).ToList();

                DefineListProviderLambda();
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
        private void DefineListProviderLambda()
        {
            _groupUserInviteListProvider = async req =>
            {
                try
                {
                    var groupUserInviteListQueryPageObject = new GroupUserInviteListQueryPageObject()
                    {
                        Skip = req.StartIndex,
                        Take = req.Count,
                        SortBy = req.GetSortByProperties().FirstOrDefault().PropertyName,
                        SortDirection = req.GetSortByProperties().FirstOrDefault().Direction,
                    };

                    var jsonData = JsonConvert.SerializeObject(groupUserInviteListQueryPageObject);
                    await vmGroupUserInviteList.RefreshAsync(() => groupUserInviteListPortal.FetchAsync(jsonData, ""));
                    _totalCount = (await readOnlyGroupUserInviteListTotalCount.FetchAsync(jsonData)).TotalCount;

                    StateHasChanged();

                    if (vmGroupUserInviteList.Model != null)
                    {
                        return GridItemsProviderResult.From(
                            items: vmGroupUserInviteList.Model.ToList(),
                            totalItemCount: _totalCount);
                    }
                    else
                    {
                        return GridItemsProviderResult.From(
                            items: (List<GroupUserInvite>)[],
                            totalItemCount: 0);
                    }
                }
                catch (Exception ex)
                {
                    Logger.LogError(ex, "Data fetch failed.");
                    _errorMessage = $"Data fetch failed: {ex.Message}";
                    // Optionally log the error
                    return GridItemsProviderResult.From<GroupUserInvite>(
                        items: (List<GroupUserInvite>)[],
                        totalItemCount: 0);
                }
            };
        }
    }
}
