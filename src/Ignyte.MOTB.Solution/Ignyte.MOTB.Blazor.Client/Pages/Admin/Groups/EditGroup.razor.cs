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
        public List<Group> listGroupsAll = new List<Group>();
        public List<Group> listGroupsForCurrentUser = new List<Group>();
        public List<TournamentForGroup> listTournaments = new List<TournamentForGroup>();
        public List<GroupToTournament> listGroupToTournament = new List<GroupToTournament>();
        public string WarningMessage { get; set; } = "";
        private string? originalShortName;
        public int numberOfMembers = 0;

        [Parameter]
        public Guid? Key { get; set; }

        public bool IsInteractive { get; set; }
        private string _renderMode = "unknown";

        //public TelerikNotification? NotificationReference { get; set; }
        private PageOperation _currentOperation = PageOperation.Edit;

        [Parameter]
        [SupplyParameterFromQuery]
        public string? success { get; set; }

        [Parameter]
        [SupplyParameterFromQuery]
        public bool successSave { get; set; } = false;

        [Parameter]
        [SupplyParameterFromQuery]
        public bool joinedTournament { get; set; } = false;

        public Group? CurrentGroup { get; set; }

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
            try
            {
                await base.OnInitializedAsync();
                // Every page _must_ initialize the state manager
                await StateManagerInstance.InitializeAsync();

                var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
                _renderMode = localRenderMode.ToString();

                vm.ModelPropertyChanged += async (s, e) => await InvokeAsync(() => StateHasChanged());
                listGroupsAll = (await groupListPortal.FetchAsync()).ToList();
                listTournaments = (await tournamentListForGroupPortal.FetchAsync(Key)).ToList();

                var currentUserId = await GetUserId();
                listGroupsForCurrentUser = (await groupListPortal.FetchAsync(currentUserId)).ToList();
                ShowNotifications();

                var targetGroup = listGroupsForCurrentUser.FirstOrDefault(group => group.Key == Key);


                if (targetGroup != null)
                {
                    numberOfMembers = targetGroup.NumberOfMembers;
                    CurrentGroup = targetGroup;
                }


                await vm.RefreshAsync(() => groupEditPortal.FetchAsync(Key));
                originalShortName = vm.Model.ShortName;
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
            if (successSave)
            {
                TNS.ShowSuccess("Successfully joined group");
            }

            if (success == "true")
            {
                TNS.ShowSuccess("Successfully joined the group");
            }
            else if (success == "alreadyjoined")
            {
                TNS.ShowInfo("Group is already joined");
            }

            if (joinedTournament)
            {
                TNS.ShowInfo("Tournament is joined");
            }
        }

        public async Task clickSave()
        {
            if (listGroupsAll.Any(group => (group.ShortName == vm.Model.ShortName) && (group.Key != vm.Model.Key)))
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
                            vm.Model.CreatedBy = await GetUserName();
                            await vm.SaveAsync();
                            break;
                        case PageOperation.Edit:
                            vm.Model.LastUpdatedBy = await GetUserName();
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
            listGroupToTournament = (await groupToTournamentListForGroupPortal.FetchAsync(Key)).ToList();
            var groupTournaments = listGroupToTournament.Where(gt => gt.TTournamentKey == tournamentKey && gt.GameTypeName == gameType).ToList();
            if (groupTournaments.Count() != 1)
            {
                throw new Exception($"Group id:{Key} and tournament id: {tournamentKey} can have only 1 connection.Database shows that there are {groupTournaments.Count()} connecitons");
            }
            var groupTournamentKey = groupTournaments.First().Key;

            // Navigate
            NavigationManagerInstance.NavigateTo($"/administrator/grouptournamentedit/{groupTournamentKey}");
        }
    }
}
