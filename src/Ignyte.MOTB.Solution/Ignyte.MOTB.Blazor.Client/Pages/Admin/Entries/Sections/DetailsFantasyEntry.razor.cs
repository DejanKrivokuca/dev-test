using Ignyte.MOTB.BusinessLayer.FantasyEntries;
using Ignyte.MOTB.BusinessLayer.Tournaments;
using Ignyte.MOTB.BusinessLayer.TournamentToTeams;
using Ignyte.MOTB.DataAccess.PaymentRecords.Query;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.QuickGrid;
using Newtonsoft.Json;

namespace Ignyte.MOTB.Blazor.Client.Pages.Admin.Entries.Sections
{
    public partial class DetailsFantasyEntry : CustomComponentBase
    {
        [Parameter]
        public Guid? Key { get; set; }

        [Parameter]
        [SupplyParameterFromQuery]
        public Guid? groupToTournamentId { get; set; }

        [Parameter]
        [SupplyParameterFromQuery]
        public bool successSave { get; set; } = false;

        public Guid? officialTournamentToGameTypeKey { get; set; }

        private Tournament? CurrentTournament { get; set; }
        public List<TournamentToTeam> tournamentToTeams { get; set; } = new List<TournamentToTeam>();
        public List<TournamentToTeam> selectedTeams = new List<TournamentToTeam>();
        public int TotalFantasyValue => selectedTeams.Sum(team => team.FantasyValue);


        private decimal fantasyTournamentSalaryCap = -1;

        [CascadingParameter]
        private Task<AuthenticationState>? AuthenticationState { get; set; }

        public bool IsInteractive { get; set; }
        private string _renderMode = "unknown";

        private int _validToDays = -1;

        private Guid _userId;

        public bool? IsEntryOwner { get; set; } = true;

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
                await GetSubscriptionValidTo();

                // Update existing fantasy entry
                await vm.RefreshAsync(() => fantasyEntryPortal.FetchAsync(Key));
                await DataLoadForDetails(vm.Model);
            }
        }

        #endregion

        #region Actions

        /// <summary>
        /// Try to fetch valid to days for subscription
        /// </summary>
        /// <returns></returns>
        private async Task GetSubscriptionValidTo()
        {
            var paymentRecordListQueryPageObject = new PaymentRecordListQueryPageObject()
            {
                Skip = 0,
                Take = int.MaxValue,
                SortBy = "DateTimePurchased",
                SortDirection = SortDirection.Descending,
                UserIdSearchTerm = vmGroup.Model?.LeaderTIdentityUserId ?? Guid.Empty,
                GroupIdSearchTerm = vmGroup.Model?.Key ?? Guid.Empty
            };

            string jsonData = JsonConvert.SerializeObject(paymentRecordListQueryPageObject);
            await vmPaymentRecordList.RefreshAsync(() => paymentRecordListPortal.FetchAsync(jsonData, ""));

            if (vmPaymentRecordList?.Model.Count > 0)
            {
                var subscriptionValidTo = vmPaymentRecordList?.Model[0].SubscriptionValidTo;
                Logger.LogInformation("SubscriptionValidTo: {SubscriptionValidTo}", subscriptionValidTo);
                if (subscriptionValidTo != null)
                {
                    _validToDays = (subscriptionValidTo.Value - DateTime.Now).Days;
                }
            }
        }

        /// <summary>
        /// Determines whether the group is considered “subscription–active”.
        /// </summary>
        private bool GroupSubscriptionActive()
        {
            // 1.     Fail fast if the view-model or its Model is missing.
            if (vmGroup?.Model == null)
                return false;

            // 2.     Public groups are always treated as active.
            if (vmGroup.Model.IsPublic == true)
                return true;

            // 3-A.Free tier – owner may add up to MaxFreePlayers without paying.
            if (vmGroup.Model.NumberOfMembers <= GroupMaxFreeMembers)
                return true;

            // 3-B. Private groups: subscription must be active *and* not expired.
            //         ( _validToDays >= 0  ➜ still within the paid period )
            if (vmGroup.Model.IsSubscriptionActive && _validToDays >= 0)
                return true;

            // 3-B. Private groups: subscription must be active *and* not expired.
            //         ( _validToDays >= 0  ➜ still within the paid period )
            if (vmGroup.Model.IsExtendedSubscriptionActive && _validToDays >= 0)
                return true;

            // 4.     Anything else is inactive.
            return false;
        }

        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="fantasyEntry"></param>
        /// <returns></returns>
        private async Task DataLoadForDetails(FantasyEntry? fantasyEntry)
        {
            if (fantasyEntry != null)
            {
                IsEntryOwner = fantasyEntry.TIdentityUserId == _userId;
                officialTournamentToGameTypeKey = vm.Model.TOfficialTournamentToGameTypeKey;
                var groupToTournament = await groupToTournamentPortal.FetchAsync(fantasyEntry.TGroupToTournamentKey);
                var tournamentKey = groupToTournament.TTournamentKey;
                await vmGroup.RefreshAsync(() => groupPortal.FetchAsync(groupToTournament.TGroupKey));
                CurrentTournament = await tournamentPortal.FetchAsync(tournamentKey);

                // Get all teams
                tournamentToTeams = (await tournamentToTeamListPortal.FetchAsync(tournamentKey)).ToList();
                tournamentToTeams = ReorderTeams(tournamentToTeams);
                var currentlySelectedTeamKeys = fantasyEntry.FantasyDraftedTeamList.Select(x => x.TeamKey).ToList();

                // Get currently selected teams
                selectedTeams = tournamentToTeams.Where(x => currentlySelectedTeamKeys.Contains(x.TTeamKey)).ToList();

                fantasyTournamentSalaryCap =
                    (await officialTournamentToGameTypePortal.FetchAsync(vm.Model.TOfficialTournamentToGameTypeKey))
                    .FantasySalaryCup ?? -1;
            }

        }

        private List<TournamentToTeam> ReorderTeams(List<TournamentToTeam> teams)
        {
            return teams.OrderBy(t => t.Seed).ThenBy(t => t.TeamName).ToList();
        }
    }
}
