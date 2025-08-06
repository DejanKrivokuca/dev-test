using Ignyte.MOTB.RazorComponents.TournamentBracket.BracketData.BracketDto;
using Ignyte.MOTB.RazorComponents.TournamentBracketTwo.Models;

using Microsoft.AspNetCore.Components;

namespace Ignyte.MOTB.RazorComponents.TournamentBracketTwo.Components
{
    public partial class BracketGameScoresWinners : ComponentBase
    {
        [Parameter] public EventCallback OnGameUpdated { get; set; }
        [Parameter] public string CssClass { get; set; } = "";
        [Parameter] public bool IsInFinalGame { get; set; }
        [Parameter] public bool IsGameForParentTopTeam { get; set; }
        [Parameter] public string TopSlot { get; set; } = string.Empty;
        [Parameter] public string BottomSlot { get; set; } = string.Empty;
        [Parameter] public int RoundNumber { get; set; }
        [Parameter] public int VirtualGameNumber { get; set; }
        [Parameter] public ViewMode ComponentViewMode { get; set; }
        [Parameter] public required GameTwo? Game { get; set; }

        private bool _loaded;
        private bool _refsAssigned;

        private Dictionary<string, BracketTeamScoresWinners> _bracketTeamReferences = new();

        private Team? Top => Game?.Top;
        private Team? Bottom => Game?.Bottom;
        private int? TopScore => Game?.TopScore;
        private int? BottomScore => Game?.BottomScore;
        private string WinnerBigLogo => Game?.IsBye is true ? "winner-logo-big" : "";

        
        protected override Task OnAfterRenderAsync(bool firstRender)
        {
            if (!_refsAssigned && _loaded)
            {
                _refsAssigned = true;

                if (ComponentViewMode == ViewMode.Mobile)
                {

                    StateInstance.SetMobileTeamReferences(_bracketTeamReferences);
                }
                else
                {
                    StateInstance.SetDesktopTeamReferences(_bracketTeamReferences);
                }
            }
            return base.OnAfterRenderAsync(firstRender);
        }


        protected override async Task OnInitializedAsync()
        {
            Game = StateInstance.GetGameData(RoundNumber, VirtualGameNumber) ?? Game;
            _loaded = true;
            await base.OnInitializedAsync();
        }

        public async Task  UpdateComponent()
        {
            await OnGameUpdated.InvokeAsync();
        }

        #region Helpers

        /// <summary>
        /// Resets the winner information for the specified game.
        /// </summary>
        /// <param name="gameData">
        /// The <see cref="GameTwo"/> instance representing the game whose winner information needs to be reset.
        /// </param>
        /// <remarks>
        /// This method clears the winner-related properties of the game and updates the associated team slot data
        /// to ensure no team is marked as the winner.
        /// </remarks>
        private void ResetWinner(GameTwo gameData)
        {
            gameData.WinnerSelected = false;
            gameData.WinnerTTeamKey = null;
            gameData.TopIsWinner = false;
            gameData.BottomIsWinner = false;

            gameData.TopScore = null;
            gameData.BottomScore = null;
            gameData.Team1Score = null;
            gameData.Team2Score = null;

            // Reset IsWinner on both TeamSlot if exist
            if (!string.IsNullOrEmpty(TopSlot) &&
                StateInstance.TryGetTeamSlotData(TopSlot, out var tsdTop))
            {
                tsdTop.IsWinner = false;
                StateInstance.UpdateTeamSlotData(TopSlot, tsdTop);
            }
            if (!string.IsNullOrEmpty(BottomSlot) &&
                StateInstance.TryGetTeamSlotData(BottomSlot, out var tsdBottom))
            {
                tsdBottom.IsWinner = false;
                StateInstance.UpdateTeamSlotData(BottomSlot, tsdBottom);
            }
        }

        /// <summary>
        /// Ensures that the winner of the specified game remains consistent with the participating teams.
        /// </summary>
        /// <param name="gameData">
        /// The game data containing information about the teams and the selected winner.
        /// </param>
        /// <remarks>
        /// If the selected winner is not one of the participating teams, the winner is reset.
        /// </remarks>
        private void EnsureWinnerConsistency(GameTwo gameData)
        {
            if (!gameData.WinnerSelected) return;

            var stillValid =
                gameData.WinnerTTeamKey == gameData.Team1TTeamKey ||
                gameData.WinnerTTeamKey == gameData.Team2TTeamKey;

            if (!stillValid)
                ResetWinner(gameData);
        }
        #endregion


        /// <summary>
        /// 
        /// </summary>
        /// <param name="childTeamKeyForUpdate"></param>
        /// <param name="forParentTopTeamSlot"></param>
        /// <returns></returns>
        public async Task ChildChanged(Guid? childTeamKeyForUpdate, bool forParentTopTeamSlot)
        {
            // 1. Data preparation
            var inverseSlot = StateInstance.GetInverseTeamSlotData(RoundNumber, VirtualGameNumber);
            var teamSlotId = forParentTopTeamSlot ? inverseSlot?.TopTeamSlot : inverseSlot?.BottomTeamSlot;
            if (teamSlotId is null)
            {
                return;
            }

            var gameData = StateInstance.GetGameData(RoundNumber, VirtualGameNumber);
            if (gameData is null)
            {
                return;
            }
            
            // 2. Update TeamKey in the match
            if (forParentTopTeamSlot)
            {
                gameData.Team1TTeamKey = childTeamKeyForUpdate;
                gameData.TopScore = null;
                gameData.Team1Score = null;
            }
            else
            {
                gameData.Team2TTeamKey = childTeamKeyForUpdate;
                gameData.BottomScore = null;
                gameData.Team2Score = null;
            }

            // 3. Update team collections by slots
            if (childTeamKeyForUpdate is Guid key)
            {
                var newTeam = StateInstance.GetTeamDataByKey(key);
                StateInstance.AddTeamDataBySlot(teamSlotId, [newTeam]);
            }
            else
            {
                StateInstance.DeleteTeamDataBySlot(teamSlotId);
            }

            // 4. check if winner still valid
            EnsureWinnerConsistency(gameData);


            // 5. Save changes and refresh UI
            StateInstance.UpdateGameWinnerData(RoundNumber, VirtualGameNumber, gameData);
            StateInstance.UpdateBracketObjectGameData(RoundNumber, VirtualGameNumber);

            await StateInstance.UpdateMobileTeamReference(teamSlotId);
            await StateInstance.UpdateDesktopTeamReference(teamSlotId);
            await StateInstance.UpdateMobileGameReference(RoundNumber, VirtualGameNumber);
            await StateInstance.UpdateDesktopGameReference(RoundNumber, VirtualGameNumber);

            // 6. Propagation to parent
            var (parentRound, parentGame) = GetParentIds(RoundNumber, VirtualGameNumber);
            if (ComponentViewMode == ViewMode.Mobile)
            {
                await StateInstance.ChildChangedMobileGameReference(parentRound, parentGame, gameData.WinnerTTeamKey, IsGameForParentTopTeam);
            }
            else
            {
                await StateInstance.ChildChangedDesktopGameReference(parentRound, parentGame, gameData.WinnerTTeamKey, IsGameForParentTopTeam);
            }

            await OnGameUpdated.InvokeAsync();
        }
        
        /// <summary>
        /// 
        /// </summary>
        /// <param name="teamSlotId"></param>
        /// <returns></returns>
        private async Task WinnerSelected(string teamSlotId)
        {
            // 1. Data validation
            if (string.IsNullOrEmpty(teamSlotId) ||
                !StateInstance.TryGetTeamSlotData(teamSlotId, out var slotData))
                return;

            var teamData = StateInstance.GetTeamDataBySlot(teamSlotId);
            if (teamData.Count == 0) return;

            var winnerKey = teamData[0].Key;
            var isTopTeam = slotData.IsTopTeam;
            var alreadyWinner = slotData.IsWinner;

            // 2. Set winner / reset if the same team is clicked again
            if (alreadyWinner)
            {
                if (Game != null) ResetWinner(Game);
            }
            else
            {
                // Set the new winner
                if (Game != null)
                {
                    Game.TopIsWinner = isTopTeam;
                    Game.BottomIsWinner = !isTopTeam;
                    Game.WinnerSelected = true;
                    Game.WinnerTTeamKey = winnerKey;
                }

                // Mark slot as winner
                slotData.IsWinner = true;

                // Opposite slot is no longer winner
                var oppositeSlot = isTopTeam ? BottomSlot : TopSlot;
                if (StateInstance.TryGetTeamSlotData(oppositeSlot, out var oppData))
                {
                    oppData.IsWinner = false;
                    StateInstance.UpdateTeamSlotData(oppositeSlot, oppData);
                }
            }

            // 3. Save and refresh
            if (Game != null)
            {
                StateInstance.UpdateGameWinnerData(RoundNumber, VirtualGameNumber, Game);
                StateInstance.UpdateTeamSlotData(teamSlotId, slotData);
                StateInstance.UpdateBracketObjectGameData(RoundNumber, VirtualGameNumber);

                await StateInstance.UpdateMobileTeamReference(teamSlotId);
                await StateInstance.UpdateDesktopTeamReference(teamSlotId);
                await StateInstance.UpdateMobileGameReference(RoundNumber, VirtualGameNumber);
                await StateInstance.UpdateDesktopGameReference(RoundNumber, VirtualGameNumber);

                // 4. Propagation to parent
                var (parentRound, parentGame) = GetParentIds(RoundNumber, VirtualGameNumber);
                if (ComponentViewMode == ViewMode.Mobile)
                    await StateInstance.ChildChangedMobileGameReference(parentRound, parentGame,Game.WinnerTTeamKey, IsGameForParentTopTeam);
                else
                    await StateInstance.ChildChangedDesktopGameReference(parentRound, parentGame,Game.WinnerTTeamKey, IsGameForParentTopTeam);
            }

            await OnGameUpdated.InvokeAsync();
        }
        
        /// <summary>
        /// 
        /// </summary>
        /// <param name="teamScoreChanges"></param>
        /// <exception cref="NotImplementedException"></exception>
        private async Task ScoreChanged((int Score, string TeamSlotId) teamScoreChanges)
        {
            // Ensure that the game data is loaded
            var gameData = StateInstance.GetGameData(RoundNumber, VirtualGameNumber);
            if (gameData == null) return;

            var (score, teamSlotId) = teamScoreChanges;

            if (teamSlotId == TopSlot)
            {
                gameData.TopScore = score;
                gameData.Team1Score = score;
            }

            if (teamSlotId == BottomSlot)
            {
                gameData.BottomScore = score;
                gameData.Team2Score = score;
            }

            StateInstance.UpdateGameWinnerData(RoundNumber, VirtualGameNumber, gameData);
            StateInstance.UpdateBracketObjectGameData(RoundNumber, VirtualGameNumber);

            await StateInstance.UpdateMobileTeamReference(teamSlotId);
            await StateInstance.UpdateDesktopTeamReference(teamSlotId);
            await StateInstance.UpdateMobileGameReference(RoundNumber, VirtualGameNumber);
            await StateInstance.UpdateDesktopGameReference(RoundNumber, VirtualGameNumber);

            await OnGameUpdated.InvokeAsync();
        }


        private static int GetParentGameNumber(int childGameNumber)
            => (childGameNumber + 1) / 2;

        private static (int Round, int Game) GetParentIds(int childRound, int childGame)
            => (childRound + 1, GetParentGameNumber(childGame));
    }
}
