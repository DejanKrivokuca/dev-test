using Ignyte.MOTB.BusinessLayer.Tournaments;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.AspNetCore.Components;

namespace Ignyte.MOTB.Blazor.Client.Pages.Customer.Groups.Section
{
    public partial class ActiveTournaments : CustomComponentBase
    {
        [Parameter] public Guid? GroupKey { get; set; }

        private List<TournamentForGroup> listTournaments = new List<TournamentForGroup>();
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
                listTournaments = (await tournamentListForGroupPortal.FetchAsync(GroupKey)).ToList();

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
        /// <summary>
        /// 
        /// </summary>
        /// <param name="tournamentKey"></param>
        /// <param name="gameType"></param>
        /// <exception cref="Exception"></exception>
        public async void ActiveTournamentsRowClicked(Guid? tournamentKey, string gameType)
        {
            // Validate
            var listGroupToTournament = (await groupToTournamentListForGroupPortal.FetchAsync(GroupKey)).ToList();
            var groupTournaments = listGroupToTournament
                .Where(gt => gt.TTournamentKey == tournamentKey && gt.GameTypeName == gameType).ToList();
            if (groupTournaments.Count() != 1)
            {
                Logger.LogError(
                    $"Group id:{GroupKey} and tournament id: {tournamentKey} can have only 1 connection.Database shows that there are {groupTournaments.Count()} connections");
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

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tournamentKey"></param>
        /// <param name="gameType"></param>
        /// <exception cref="Exception"></exception>
        public async void NewEntryButtonClicked(Guid? tournamentKey, string gameType)
        {
            // Validate
            var listGroupToTournament = (await groupToTournamentListForGroupPortal.FetchAsync(GroupKey)).ToList();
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
            switch (gameType)
            {
                case GameTypes.Traditional:
                    NavigationManagerInstance.NavigateTo(
                        $"/customer/traditionalEntry?groupToTournamentId={groupTournamentKey}");
                    break;
                case GameTypes.Fantasy:
                    NavigationManagerInstance.NavigateTo(
                        $"/customer/fantasyEntry?groupToTournamentId={groupTournamentKey}");
                    break;
                case GameTypes.RandomPick:
                    NavigationManagerInstance.NavigateTo(
                        $"/customer/randomPickEntry?groupToTournamentId={groupTournamentKey}");
                    break;
                default:
                    throw new Exception(
                        $"Group id:{GroupKey} and tournament id: {tournamentKey} not allowed game type {gameType}");
            }
        }

        /// <summary>
        /// 
        /// </summary>
        private struct GameTypes
        {
            public const string Traditional = "Traditional";
            public const string Fantasy = "Fantasy";
            public const string RandomPick = "Random pick";
        };
    }
}
