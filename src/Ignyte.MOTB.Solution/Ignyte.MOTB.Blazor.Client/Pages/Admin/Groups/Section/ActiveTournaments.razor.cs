using Ignyte.MOTB.BusinessLayer.Entries;
using Ignyte.MOTB.BusinessLayer.Tournaments;
using Microsoft.AspNetCore.Components;

namespace Ignyte.MOTB.Blazor.Client.Pages.Admin.Groups.Section
{
    public partial class ActiveTournaments
    {
        [Parameter] public Guid? GroupKey { get; set; }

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

                await vmTournamentListForGroup.RefreshAsync(() => tournamentListForGroupPortal.FetchAsync(GroupKey));

                Console.WriteLine("Break");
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
        /// <summary>
        /// 
        /// </summary>
        /// <param name="tournamentKey"></param>
        /// <param name="gameType"></param>
        /// <exception cref="Exception"></exception>
        public async void ActiveTournamentsRowClicked(Guid? tournamentKey, string gameType)
        {
            // Validate
            var listGroupToTournament = (await groupToTournamentListPortal.FetchAsync(GroupKey)).ToList();
            var groupTournaments = listGroupToTournament
                .Where(gt => gt.TTournamentKey == tournamentKey && gt.GameTypeName == gameType).ToList();
            if (groupTournaments.Count() != 1)
            {
                Logger.LogError(
                    $"Group id:{GroupKey} and tournament id: {tournamentKey} can have only 1 connection.Database shows that there are {groupTournaments.Count()} connecitons");
                throw new Exception(
                    $"Group id:{GroupKey} and tournament id: {tournamentKey} can have only 1 connection.Database shows that there are {groupTournaments.Count()} connecitons");
            }

            var groupTournamentKey = groupTournaments.First().Key;

            // Navigate
            NavigationManagerInstance.NavigateTo($"/administrator/grouptournamentedit/{groupTournamentKey}");
        }
    }
}
