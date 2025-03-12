using Ignyte.MOTB.BusinessLayer.BracketSizes;
using Ignyte.MOTB.BusinessLayer.GameTypes;
using Ignyte.MOTB.BusinessLayer.Groups;
using Ignyte.MOTB.BusinessLayer.GroupToTournaments;
using Ignyte.MOTB.BusinessLayer.Tournaments;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Telerik.Blazor.Components;
using Telerik.Blazor;

namespace Ignyte.MOTB.Blazor.Client.Pages.Customer.Groups
{
    public partial class JoinGroupToTournament : ComponentBase
    {   
        [Parameter]
        public Guid? Key { get; set; }
        [CascadingParameter]
        private Task<AuthenticationState>? AuthenticationState { get; set; }
        public List<Group> listGroups = new List<Group>();
        public Group? matchingGroup;
        public List<Tournament> listTournaments = new List<Tournament>();
        public List<GameType> listGameTypes = new List<GameType>();
        public List<GroupToTournament> groupToTournament = new List<GroupToTournament>();
        public string WarningMessage { get; set; } = "";

        private Guid? SelectedTournamentKey { get; set; }
        private Guid? SelectedGameTypeKey { get; set; }
        private Guid? GroupKey => vm.Model?.Key;
        
        public bool IsInteractive { get; set; }
        private string _renderMode = "unknown";

        private List<BracketSize> _bracketSizeList = new List<BracketSize>();
        private BracketSize? _selectedBracketSize = null;
        
        public Guid SelectedTournament
        {
            get => vm.Model.TTournamentKey;
            set
            {
                if (vm.Model.TTournamentKey != value)
                {
                    vm.Model.TTournamentKey = value;
                    var selectedTournament = listTournaments.FirstOrDefault(tour => tour.Key == value);
                    // Update additional properties based on the new value
                    _selectedBracketSize = _bracketSizeList.FirstOrDefault(bs => bs.Key == selectedTournament?.TBracketSizeKey);
                }
            }
        }

        private async Task DeleteGroup(Guid? key)
        {
            if (key == null) return;
            vm.Model.Delete();
            await vm.SaveAsync();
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
                if (localRenderMode is RenderModes.WasmInteractive or RenderModes.ServerInteractive)
                {
                    IsInteractive = true;
                    if (localRenderMode is RenderModes.ServerInteractive)
                    {
                        StateHasChanged();
                    }
                }
            }

            return Task.CompletedTask;
        }

        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();
            // Every page _must_ initialize the state manager
            await StateManagerInstance.InitializeAsync();

            var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
            _renderMode = localRenderMode.ToString();
            vm.ModelPropertyChanged += async (s, e) => await InvokeAsync(() => StateHasChanged());
            listGroups = (await groupListPortal.FetchAsync()).ToList();
            listTournaments = (await tournamentListPortal.FetchAsync()).ToList();
            groupToTournament = (await groupToTournamentListPortal.FetchAsync()).ToList();
            listGameTypes = (await gameTypeListPortal.FetchAsync()).ToList();
            _bracketSizeList = (await bracketSizeListPortal.FetchAsync()).ToList();

            await vm.RefreshAsync(() => groupJoinToTournamentPortal.CreateAsync());
        }

        protected override async Task OnParametersSetAsync()
        {
            if (Key.HasValue)
            {
                vm.Model.TGroupKey = Key.Value;

                matchingGroup = listGroups?.FirstOrDefault(group => group.Key == Key);
                if (matchingGroup != null)
                {
                    vm.Model.EntryPaymentMethod = "None";
                    vm.Model.EntryPrice = 0;
                    vm.Model.IncludesPrizePool = false;
                    vm.Model.Name = matchingGroup.Name;
                }
            }

            await base.OnParametersSetAsync();
        }


        public async Task ClickJoin()
        {
            if (groupToTournament.Any(group =>
                                      group.TGroupKey == vm.Model.TGroupKey &&
                                      group.TTournamentKey == vm.Model.TTournamentKey &&
                                      group.TGameTypeKey == vm.Model.TGameTypeKey)
                )
            {
                WarningMessage = $"The Tournament already exists.";
                TNS.ShowError(WarningMessage);
                Logger.LogError(WarningMessage);
                return;
            }

            try
            {
                WarningMessage = string.Empty;
                await vm.SaveAsync();
                var groupToTournamentKey = vm.Model.Key;
                Logger.LogInformation("GroupToTournament saved successfully.");

                NavigationManagerInstance.NavigateTo($"/customer/grouptournamentedit/{groupToTournamentKey}?success=true");
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error saving Group or GroupToTournament.");
                WarningMessage = "An error occurred while saving. Please try again.";
                TNS.ShowError(WarningMessage);
            }
        }
    }
}
