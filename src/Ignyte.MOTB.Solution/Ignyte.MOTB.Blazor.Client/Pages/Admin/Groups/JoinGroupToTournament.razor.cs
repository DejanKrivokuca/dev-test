using Ignyte.MOTB.BusinessLayer.BracketSizes;
using Ignyte.MOTB.BusinessLayer.GameTypes;
using Ignyte.MOTB.BusinessLayer.Groups;
using Ignyte.MOTB.BusinessLayer.GroupToTournaments;
using Ignyte.MOTB.BusinessLayer.Tournaments;
using Ignyte.MOTB.DataAccess.GroupToTournaments.Query;
using Ignyte.MOTB.DataAccess.Tournaments.Query;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Newtonsoft.Json;

namespace Ignyte.MOTB.Blazor.Client.Pages.Admin.Groups
{
    public partial class JoinGroupToTournament : ComponentBase
    {
        [Parameter]
        public Guid? Key { get; set; }
        [CascadingParameter]
        private Task<AuthenticationState>? AuthenticationState { get; set; }

        private Group? _matchingGroup;
        private List<Tournament> _tournamentList = [];
        private List<GameType> _gameTypeList = [];
        private List<GameType> _gameTypeAllList = [];

        private string WarningMessage { get; set; } = "";
        private bool IsInteractive { get; set; }
        private string _renderMode = "unknown";

        private List<BracketSize> _bracketSizeList = [];
        private BracketSize? _selectedBracketSize = null;

        protected override async Task OnInitializedAsync()
        {
            // Every page _must_ initialize the state manager
            await StateManagerInstance.InitializeAsync();

            var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
            _renderMode = localRenderMode.ToString();
            if (localRenderMode is RenderModes.WasmInteractive or RenderModes.ServerInteractive)
            {
                IsInteractive = true;
                vm.ModelPropertyChanged += async (s, e) => await InvokeAsync(() => StateHasChanged());

                _matchingGroup = await groupEditPortal.FetchAsync(Key);
                _gameTypeAllList = (await gameTypeListPortal.FetchAsync()).ToList();

                var tournamentListQueryPageObject = new TournamentListQueryPageObject()
                {
                    IsOpenForNewEntriesSearchTerm = true,
                    IsPublishedSearchTerm = true
                };
                var tournamentListJsonData = JsonConvert.SerializeObject(tournamentListQueryPageObject);
                _tournamentList = (await tournamentListPortal.FetchAsync(tournamentListJsonData, "")).ToList();
                // Remove tournaments that has no official game type allowed
                _tournamentList.RemoveAll(t => OfficialGameTypesForTournament(t, _gameTypeAllList).Count == 0);
                _tournamentList.OrderBy(t => t.Name);

                _bracketSizeList = (await bracketSizeListPortal.FetchAsync()).ToList();
                await vm.RefreshAsync(() => groupJoinToTournamentPortal.CreateAsync());

                SetModelDefaultValues(_matchingGroup);
            }
        }

        public async Task ClickJoin()
        {
            if (await IsAlreadyJoined(vm.Model))
            {
                WarningMessage = $"The tournament/game mode is already joined.";
                TNS.ShowError(WarningMessage);
            }
            else
            {
                try
                {
                    WarningMessage = string.Empty;
                    await vm.SaveAsync();
                    if (vm.Exception == null)
                    {
                        var groupToTournamentKey = vm.Model.Key;
                        Logger.LogInformation("GroupToTournament saved successfully.");

                        NavigationManagerInstance
                            .NavigateTo(
                                NavigationManagerInstance
                                    .GetUriWithQueryParameters(
                                        $"/administrator/grouptournamentedit/{groupToTournamentKey}",
                                        new Dictionary<string, object?>
                                        {
                                            ["successSave"] = true
                                        }));
                    }
                    else
                    {
                        Logger.LogError("GroupToTournament save failed: {ExceptionObject}", vm.ViewModelErrorText);
                        TNS.ShowError($"GroupToTournament save failed: {vm.ViewModelErrorText}");
                    }
                }
                catch (Exception ex)
                {
                    Logger.LogError(ex, "Error saving Group or GroupToTournament.");
                    WarningMessage = "An error occurred while saving. Please try again.";
                    TNS.ShowError(WarningMessage);
                }
            }
        }

        private void SetModelDefaultValues(Group? group)
        {
            if (group != null)
            {
                vm.Model.TGroupKey = group.Key ?? Guid.Empty;
                vm.Model.EntryPaymentMethod = "None";
                vm.Model.EntryPrice = 0;
                vm.Model.IncludesPrizePool = false;
                vm.Model.Name = group.Name ?? string.Empty;
            }
        }

        private List<GameType> OfficialGameTypesForTournament(Tournament tournament, List<GameType> gameTypesAllList)
        {
            var gameTypes = new List<GameType>();
            if (tournament.OfficialTraditionalTournament)
            {
                gameTypes.Add(gameTypesAllList.First(gt => gt.Key == Constants.GameTypes.Traditional));
            }
            if (tournament.OfficialFantasyTournament)
            {
                gameTypes.Add(gameTypesAllList.First(gt => gt.Key == Constants.GameTypes.Fantasy));
            }
            if (tournament.OfficialRandomPickTournament)
            {
                gameTypes.Add(gameTypesAllList.First(gt => gt.Key == Constants.GameTypes.RandomPick));
            }
            return gameTypes;
        }

        private async Task<bool> IsAlreadyJoined(GroupJoinToTournament joinGroupToTournament)
        {
            var groupToTournamentCriteria = new GroupToTournamentListQueryPageObject()
            {
                TournamentIsPublishedSearchTerm = null,
                SortBy = String.Empty,
                Take = Int32.MaxValue,
                Skip = 0,
                GroupKeySearchTerm = vm.Model.TGroupKey,
                TournamentKeySearchTerm = vm.Model.TTournamentKey,
                GameTypeKeySearchTerm = vm.Model.TGameTypeKey
            };
            string mainJsonData = JsonConvert.SerializeObject(groupToTournamentCriteria);
            var totalCount = (await readOnlyGroupToTournamentListTotalCountPortal.FetchAsync(mainJsonData)).TotalCount;

            return totalCount > 0;
        }

        private void TournamentChanged(ChangeEventArgs args)
        {
            if (args.Value != null)
            {
                var tournamentKey = Guid.TryParse(args.Value.ToString(), out var key) ? key : (Guid?)null;

                if (tournamentKey.HasValue)
                {
                    var selectedTournament = _tournamentList.FirstOrDefault(t => t.Key == tournamentKey.Value);
                    if (selectedTournament != null)
                    {
                        vm.Model.TTournamentKey = tournamentKey.Value;
                        // Update bracket size in order to recalculate scoring
                        _selectedBracketSize = _bracketSizeList.FirstOrDefault(bs => bs.Key == selectedTournament.TBracketSizeKey);
                        // Update game type list based on selected tournament
                        _gameTypeList = OfficialGameTypesForTournament(selectedTournament, _gameTypeAllList);
                        StateHasChanged();
                    }
                }
            }
        }
    }
}
