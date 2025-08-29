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
using Telerik.Blazor;
using Telerik.Blazor.Components;

namespace Ignyte.MOTB.Blazor.Client.Pages.Admin.Groups
{
    public partial class JoinGroupToTournament : ComponentBase
    {
        [Parameter]
        public Guid? Key { get; set; }
        [CascadingParameter]
        private Task<AuthenticationState>? AuthenticationState { get; set; }

        private Group? matchingGroup;
        private List<Tournament> tournamentList = new List<Tournament>();
        private List<GameType> gameTypeList = new List<GameType>();
        private List<GameType> gameTypeAllList = new List<GameType>();
        
        private string WarningMessage { get; set; } = "";
        private bool IsInteractive { get; set; }
        private string _renderMode = "unknown";

        private List<BracketSize> _bracketSizeList = new List<BracketSize>();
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

                matchingGroup = await groupEditPortal.FetchAsync(Key);
                gameTypeAllList = (await gameTypeListPortal.FetchAsync()).ToList();

                var tournamentListQueryPageObject = new TournamentListQueryPageObject() 
                {
                    IsOpenForNewEntriesSearchTerm = true
                };
                var tournamentListJsonData = JsonConvert.SerializeObject(tournamentListQueryPageObject);
                tournamentList = (await tournamentListPortal.FetchAsync(tournamentListJsonData, "")).ToList();
                // Remove tournaments that has no official game type allowed
                tournamentList.RemoveAll(t => OfficialGameTypesForTournament(t, gameTypeAllList).Count == 0);
                tournamentList.OrderBy(t => t.Name);

                _bracketSizeList = (await bracketSizeListPortal.FetchAsync()).ToList();
                await vm.RefreshAsync(() => groupJoinToTournamentPortal.CreateAsync());

                SetModelDefaultValues(matchingGroup);
            }
        }

        public async Task ClickJoin()
        {
            if (await IsAlreadyJoined(vm.Model))
            {
                WarningMessage = $"The tournament/game type is already joined.";
                TNS.ShowError(WarningMessage);
            }
            else
            {
                try
                {
                    WarningMessage = string.Empty;
                    await vm.SaveAsync();
                    var groupToTournamentKey = vm.Model.Key;
                    Logger.LogInformation("GroupToTournament saved successfully.");

                    NavigationManagerInstance.NavigateTo($"/administrator/grouptournamentedit/{groupToTournamentKey}?success=true");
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
                vm.Model.TGroupKey = group.Key.HasValue ? group.Key.Value : Guid.Empty;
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
                gameTypes.Add(gameTypesAllList.Where(gt => gt.Key == Constants.GameTypes.Traditional).First());
            }
            if (tournament.OfficialFantasyTournament)
            {
                gameTypes.Add(gameTypesAllList.Where(gt => gt.Key == Constants.GameTypes.Fantasy).First());
            }
            if (tournament.OfficialRandomPickTournament)
            {
                gameTypes.Add(gameTypesAllList.Where(gt => gt.Key == Constants.GameTypes.RandomPick).First());
            }
            return gameTypes;
        }

        private async Task<bool> IsAlreadyJoined(GroupJoinToTournament joinGroupToTournament)
        {
            var groupToTournamentCriteria = new GroupToTournamentListQueryPageObject()
            {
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
                    var selectedTournament = tournamentList.FirstOrDefault(t => t.Key == tournamentKey.Value);
                    if (selectedTournament != null)
                    {
                        vm.Model.TTournamentKey = tournamentKey.Value;
                        // Update bracket size in order to recalculate scoring
                        _selectedBracketSize = _bracketSizeList.FirstOrDefault(bs => bs.Key == selectedTournament.TBracketSizeKey);
                        // Update game type list based on selected tournament
                        gameTypeList = OfficialGameTypesForTournament(selectedTournament, gameTypeAllList);
                        StateHasChanged();
                    }
                }
            }
        }
    }
}
