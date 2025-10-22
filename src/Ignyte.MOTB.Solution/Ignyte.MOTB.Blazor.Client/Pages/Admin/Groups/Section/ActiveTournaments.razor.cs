using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Microsoft.AspNetCore.Components;

namespace Ignyte.MOTB.Blazor.Client.Pages.Admin.Groups.Section
{
    public partial class ActiveTournaments
    {
        [Parameter] public Guid? GroupKey { get; set; }

        private bool IsInteractive { get; set; }
        private string _renderMode = "unknown";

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

                    await vmTournamentListForGroup.RefreshAsync(() =>
                        tournamentListForGroupPortal.FetchAsync(GroupKey));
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

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tournamentKey"></param>
        /// <param name="gameType"></param>
        /// <exception cref="Exception"></exception>
        public async Task ActiveTournamentsRowClicked(Guid? tournamentKey, string gameType)
        {
            // Validate
            var listGroupToTournament = (await groupToTournamentListPortal.FetchAsync(GroupKey)).ToList();
            var groupTournaments = listGroupToTournament
                .Where(gt => gt.TTournamentKey == tournamentKey && gt.GameTypeName == gameType).ToList();
            if (groupTournaments.Count != 1)
            {
                Logger.LogError(
                    "Group id:{GroupKey} and tournament id: {TournamentKey} can have only 1 connection.Database shows that there are {Count} connections", GroupKey, tournamentKey, groupTournaments.Count);
                throw new Exception(
                    $"Group id:{GroupKey} and tournament id: {tournamentKey} can have only 1 connection.Database shows that there are {groupTournaments.Count} connections");
            }

            var groupTournamentKey = groupTournaments.First().Key;

            // Navigate
            NavigationManagerInstance.NavigateTo($"/administrator/grouptournamentedit/{groupTournamentKey}");
        }
    }
}
