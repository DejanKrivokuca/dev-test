using Ignyte.MOTB.BusinessLayer.GroupLeaderboardUsers;
using Ignyte.MOTB.RazorComponents.RenderModeElements;

using Microsoft.AspNetCore.Components;

namespace Ignyte.MOTB.Blazor.Client.Pages.Admin.Groups.Section
{
    public partial class GroupLeaderboard
    {
        [Parameter] public Guid? GroupKey { get; set; }
        public List<GroupLeaderboardUser> listGroupLeaderboardUser = [];
        private const int LeaderboardUsersNumber = 5;

        private string _renderMode = "unknown";
        private bool IsInteractive { get; set; }

        #region Component Events

        protected override async Task OnInitializedAsync()
        {
            try
            {
                // Every page _must_ initialize the state manager
                await StateManagerInstance.InitializeAsync();

                var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
                _renderMode = localRenderMode.ToString();

                if (localRenderMode is RenderModes.WasmInteractive or RenderModes.ServerInteractive)
                {
                    IsInteractive = true;
                    var groupLeaderboardUsersAll = (await groupLeaderboardUserListPortal.FetchAsync(GroupKey)).ToList();
                    listGroupLeaderboardUser = groupLeaderboardUsersAll.Take(LeaderboardUsersNumber).ToList();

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
