using Ignyte.MOTB.BusinessLayer.GroupLeaderboardUsers;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;

using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Logging;

using System.Net;

namespace Ignyte.MOTB.Blazor.Client.Pages.Customer.Groups.Section
{
    public partial class GroupLeaderboard : CustomComponentBase
    {
        [Parameter] public Guid? GroupKey { get; set; }
        public List<GroupLeaderboardUser> listGroupLeadeboardUser = [];
        int LeaderboardUsersNumber = 5;

        private bool IsInteractive { get; set; }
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


                if (localRenderMode is RenderModes.WasmInteractive or RenderModes.ServerInteractive)
                {
                    IsInteractive = true;
                    var groupLeaderboardUsersAll = (await groupLeaderboardUserListPortal.FetchAsync(GroupKey)).ToList();
                    listGroupLeadeboardUser = groupLeaderboardUsersAll.Take(LeaderboardUsersNumber).ToList();

                    var currentUserId = await GetUserId();
                }

            }
            catch (Exception ex)
            {
                TNS.ShowError($"Failed to load group: {ex.Message}");
                Logger.LogError(ex, "Initialization failed.");
                // Optionally log the error
            }
        }
        #endregion
    }


}
