using Ignyte.MOTB.Blazor.Client.Services;
using Ignyte.MOTB.BusinessLayer.Groups;
using Ignyte.MOTB.BusinessLayer.GroupToTournaments;
using Ignyte.MOTB.BusinessLayer.Tournaments;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.AspNetCore.Components;
using Telerik.Blazor.Components;

namespace Ignyte.MOTB.Blazor.Client.Pages.Admin.Groups
{
    public partial class EditGroup : CustomComponentBase
    {
        [Parameter] public Guid? Key { get; set; }

        [Parameter][SupplyParameterFromQuery(Name = "subscribed")] public bool Success { get; set; }
        [Parameter][SupplyParameterFromQuery(Name = "alreadyJoined")] public bool AlreadyJoined { get; set; }
        [Parameter][SupplyParameterFromQuery(Name = "joinedTournament")] public bool JoinedTournament { get; set; }
        [Parameter][SupplyParameterFromQuery(Name = "subscribed")] public bool Subscribed { get; set; }
        [Parameter][SupplyParameterFromQuery(Name = "oneTimeFeePaid")] public bool OneTimeFeePaid { get; set; }
        [Parameter][SupplyParameterFromQuery(Name = "successSave")] public bool SuccessSave { get; set; } = false;

        private List<Group> _listGroupsAll = new List<Group>();
        private List<Group> _listGroupsForCurrentUser = new List<Group>();
        public List<TournamentForGroup> ListTournaments = new List<TournamentForGroup>();
        private List<GroupToTournament> _listGroupToTournament = new List<GroupToTournament>();
        private string WarningMessage { get; set; } = "";
        private string? _originalShortName;
        private int _numberOfMembers = 0;


        private bool IsInteractive { get; set; }
        private string _renderMode = "unknown";

        private PageOperation _currentOperation = PageOperation.Edit;

        public Group? CurrentGroup { get; set; }

        private async Task DeleteGroup(Guid? key)
        {
            if (key == null) return;
            vm.Model.Delete();
            await vm.SaveAsync();
        }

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
                    vm.ModelPropertyChanged += async (s, e) => await InvokeAsync(() => StateHasChanged());
                    _listGroupsAll = (await groupListPortal.FetchAsync()).ToList();
                    ListTournaments = (await tournamentListForGroupPortal.FetchAsync(Key)).ToList();

                    var currentUserId = await GetUserId();
                    _listGroupsForCurrentUser = (await groupListPortal.FetchAsync(currentUserId)).ToList();
                    ShowNotifications();

                    var targetGroup = _listGroupsForCurrentUser.FirstOrDefault(group => group.Key == Key);
                    
                    if (targetGroup != null)
                    {
                        _numberOfMembers = targetGroup.NumberOfMembers;
                        CurrentGroup = targetGroup;
                    }

                    await vm.RefreshAsync(() => groupEditPortal.FetchAsync(Key));
                    _originalShortName = vm.Model.ShortName;
                }
            }
            catch (Exception ex)
            {
                TNS.ShowError($"Failed to load group: {ex.Message}");
                Logger.LogError(ex, "Initialization failed.");
                // Optionally log the error
            }
        }

        private void ShowNotifications()
        {
            if (SuccessSave)
            {
                TNS.ShowSuccess("Successfully joined group");
            }

            if (Success)
            {
                TNS.ShowSuccess("Successfully joined the group");
            }
            
            if (AlreadyJoined)
            {
                TNS.ShowInfo("Group is already joined");
            }

            if (JoinedTournament)
            {
                TNS.ShowInfo("Tournament is joined");
            }
        }

        private async Task ClickSave()
        {
            if (_listGroupsAll.Any(group => (group.ShortName == vm.Model.ShortName) && (group.Key != vm.Model.Key)))
            {
                WarningMessage = $"The ShortName '{vm.Model.ShortName}' already exists.";
                TNS.ShowError($"Group edit failed: {WarningMessage}");
                return;
            }
            else
            {
                WarningMessage = string.Empty;

                try
                {
                    switch (_currentOperation)
                    {
                        case PageOperation.Add:
                            vm.Model.CreatedBy = (await GetUserId()).ToString();
                            await vm.SaveAsync();
                            break;
                        case PageOperation.Edit:
                            vm.Model.LastUpdatedBy = (await GetUserId()).ToString();
                            await vm.SaveAsync();
                            break;
                        default:
                            break;
                    }

                    if (vm.Exception == null)
                    {
                        NavigationManagerInstance
                        .NavigateTo(
                            NavigationManagerInstance
                                .GetUriWithQueryParameters($"/administrator/groups",
                                    new Dictionary<string, object?>
                                    {
                                        ["successSave"] = true
                                    }));
                    }
                    else
                    {
                        TNS.ShowError($"Group edit failed: {vm.ViewModelErrorText}");
                    }
                }
                catch
                {
                    TNS.ShowError($"Group save failed: {vm.ViewModelErrorText}");
                }
            }

        }

        public async void ActiveTournamentsRowClicked(Guid? tournamentKey, string gameType)
        {
            // Validate
            _listGroupToTournament = (await groupToTournamentListForGroupPortal.FetchAsync(Key)).ToList();
            var groupTournaments = _listGroupToTournament.Where(gt => gt.TTournamentKey == tournamentKey && gt.GameTypeName == gameType).ToList();
            if (groupTournaments.Count() != 1)
            {
                throw new Exception($"Group id:{Key} and tournament id: {tournamentKey} can have only 1 connection.Database shows that there are {groupTournaments.Count()} connections");
            }
            var groupTournamentKey = groupTournaments.First().Key;

            // Navigate
            NavigationManagerInstance.NavigateTo($"/administrator/grouptournamentedit/{groupTournamentKey}");
        }
    }
}
