using Ignyte.MOTB.BusinessLayer.GroupLeaderboardUsers;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Logging;
using System.Net;
using Ignyte.MOTB.RazorComponents.SharedClasses;

namespace Ignyte.MOTB.Blazor.Client.Pages.Customer.Groups.Section
{
    public partial class GroupLeaderboard : CustomComponentBase
    {
        [Parameter] public Guid? GroupKey { get; set; }
        public List<GroupLeaderboardUser> listGroupLeadeboardUser = new List<GroupLeaderboardUser>();
        int LeaderboardUsersNumber = 5;

        private string _renderMode = "unknown";

        #region Component Events

        protected override async Task OnInitializedAsync()
        {
            try
            {
                await base.OnInitializedAsync();
                // Every page _must_ initialize the state manager
                await StateManagerInstance.InitializeAsync();

                var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
                _renderMode = localRenderMode.ToString();
                var groupLeaderboardUsersAll = (await groupLeaderboardUserListPortal.FetchAsync(GroupKey)).ToList();
                listGroupLeadeboardUser = groupLeaderboardUsersAll.Take(LeaderboardUsersNumber).ToList();

                var currentUserId = await GetUserId();

            }
            catch (Exception ex)
            {
                TNS.ShowError($"Failed to load group: {ex.Message}");
                Logger.LogError(ex, "Initialization failed.");
                // Optionally log the error
            }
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
            }
            return Task.CompletedTask;
        }

        #endregion
    }


}
