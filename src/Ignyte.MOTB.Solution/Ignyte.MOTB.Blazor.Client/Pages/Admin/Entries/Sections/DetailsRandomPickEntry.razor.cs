using Ignyte.MOTB.Blazor.Client.Pages.Customer.Entries.Sections;
using Ignyte.MOTB.BusinessLayer.RandomPickEntries;
using Ignyte.MOTB.BusinessLayer.Tournaments;
using Ignyte.MOTB.BusinessLayer.TournamentToTeams;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;

namespace Ignyte.MOTB.Blazor.Client.Pages.Admin.Entries.Sections
{
    public partial class DetailsRandomPickEntry : CustomComponentBase
    {
        [Parameter]
        public Guid? Key { get; set; }

        [Parameter]
        [SupplyParameterFromQuery]
        public Guid? groupToTournamentId { get; set; }

        [Parameter]
        [SupplyParameterFromQuery]
        public bool successSave { get; set; } = false;

        [CascadingParameter]
        private Task<AuthenticationState>? AuthenticationState { get; set; }

        private Guid? officialTournamentToGameTypeKey { get; set; }
        private Tournament? CurrentTournament { get; set; }
        private List<TournamentToTeam> tournamentToTeams { get; set; } = new List<TournamentToTeam>();
        private RandomPickSpinner? randomPickSpinner = new RandomPickSpinner();
        private bool IsInteractive { get; set; }
        private string _renderMode = "unknown";
        private Guid _userId;


        public TournamentToTeam? SelectedTeam { get; set; }

        #region Component Events

        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();
            // Every page _must_ initialize the state manager
            await StateManagerInstance.InitializeAsync();

            var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
            _renderMode = localRenderMode.ToString();

            vm.ModelPropertyChanged += async (s, e) => await InvokeAsync(() => StateHasChanged());


            if (localRenderMode is RenderModes.WasmInteractive or RenderModes.ServerInteractive)
            {
                IsInteractive = true;

                _userId = await GetUserId();

                if (Key is not null)
                {
                    // Update existing fantasy entry
                    await vm.RefreshAsync(() => randomPickEntryPortal.FetchAsync(Key));
                    await DataLoadForEditOperation(vm.Model);
                }
            }
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="randomPickEntry"></param>
        /// <returns></returns>
        private async Task DataLoadForEditOperation(RandomPickEntry? randomPickEntry)
        {
            if (randomPickEntry != null)
            {
                officialTournamentToGameTypeKey = vm.Model.TOfficialTournamentToGameTypeKey;
                var groupToTournament = await groupToTournamentPortal.FetchAsync(randomPickEntry.TGroupToTournamentKey);
                var tournamentKey = groupToTournament.TTournamentKey;
                await vmGroup.RefreshAsync(() => groupPortal.FetchAsync(groupToTournament.TGroupKey));
                CurrentTournament = await tournamentPortal.FetchAsync(tournamentKey);

                // Get all teams
                tournamentToTeams = (await tournamentToTeamListPortal.FetchAsync(tournamentKey)).ToList();
                SelectedTeam = tournamentToTeams.FirstOrDefault(t => t.TTeamKey == randomPickEntry.TTeamKey);
            }
        }
    }
}
