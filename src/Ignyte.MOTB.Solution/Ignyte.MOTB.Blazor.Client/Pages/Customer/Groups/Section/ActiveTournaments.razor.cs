using Ignyte.MOTB.BusinessLayer.Tournaments;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;

using Microsoft.AspNetCore.Components;

namespace Ignyte.MOTB.Blazor.Client.Pages.Customer.Groups.Section
{
    public partial class ActiveTournaments : CustomComponentBase
    {
        [Parameter] public Guid? GroupKey { get; set; }

        private List<TournamentForGroup> listTournaments = [];
        private string _renderMode = "unknown";
        private bool IsInteractive { get; set; }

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
                    listTournaments = await GetActiveTournamentForGroupList(GroupKey);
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
        /// <summary>
        /// 
        /// </summary>
        /// <param name="tournamentKey"></param>
        /// <param name="gameType"></param>
        /// <exception cref="Exception"></exception>
        public async Task ActiveTournamentsRowClicked(Guid? tournamentKey, string gameType)
        {
            // Validate
            var listGroupToTournament = (await groupToTournamentListForGroupPortal.FetchAsync(GroupKey)).ToList();
            var groupTournaments = listGroupToTournament
                .Where(gt => gt.TTournamentKey == tournamentKey && gt.GameTypeName == gameType).ToList();
            if (groupTournaments.Count() != 1)
            {
                Logger.LogError(
                    "Group id:{GroupKey} and tournament id: {TournamentKey} can have only 1 connection.Database shows that there are {Count} connections", GroupKey, tournamentKey, groupTournaments.Count());
                throw new Exception(
                    $"Group id:{GroupKey} and tournament id: {tournamentKey} can have only 1 connection.Database shows that there are {groupTournaments.Count()} connections");
            }

            var groupTournamentKey = groupTournaments.First().Key;

            // Navigate
            NavigationManagerInstance.NavigateTo($"/customer/grouptournamentedit/{groupTournamentKey}");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="checkedTournament"></param>
        /// <param name="isCreateEntryAllowed"></param>
        /// <returns></returns>
        private bool EnabledForNewEntry(TournamentForGroup? checkedTournament, bool isCreateEntryAllowed)
        {
            return checkedTournament is { IsStarted: false, IsFinished: false } && isCreateEntryAllowed;
        }

        public async Task RefreshQuickGrid()
        {
            listTournaments = await GetActiveTournamentForGroupList(GroupKey);
            StateHasChanged();
        }

        /// <summary>
        /// Retrieves a list of active tournaments associated with the specified group.
        /// </summary>
        /// <param name="groupKey">The unique identifier of the group for which to retrieve active tournaments. If null, retrieves active
        /// tournaments for all groups.</param>
        /// <returns>A list of <see cref="TournamentForGroup"/> objects representing tournaments that are not finished for the
        /// specified group. Returns an empty list if no active tournaments are found.</returns>
        private async Task<List<TournamentForGroup>> GetActiveTournamentForGroupList(Guid? groupKey)
        {
            return (await tournamentListForGroupPortal.FetchAsync(groupKey)).Where(t => !t.IsFinished).ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tournamentKey"></param>
        /// <param name="gameType"></param>
        /// <exception cref="Exception"></exception>
        public async Task NewEntryButtonClicked(Guid? tournamentKey, string gameType)
        {
            // Validate
            var listGroupToTournament = (await groupToTournamentListForGroupPortal.FetchAsync(GroupKey)).ToList();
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
            switch (gameType)
            {
                case Constants.Entry.Name.Traditional:
                    NavigationManagerInstance.NavigateTo(
                        $"/customer/traditionalEntry?groupToTournamentId={groupTournamentKey}");
                    break;
                case Constants.Entry.Name.Fantasy:
                    NavigationManagerInstance.NavigateTo(
                        $"/customer/fantasyEntry?groupToTournamentId={groupTournamentKey}");
                    break;
                case Constants.Entry.Name.RandomPick:
                    NavigationManagerInstance.NavigateTo(
                        $"/customer/randomPickEntry?groupToTournamentId={groupTournamentKey}");
                    break;
                default:
                    throw new Exception(
                        $"Group id:{GroupKey} and tournament id: {tournamentKey} not allowed game mode {gameType}");
            }
        }
    }
}
