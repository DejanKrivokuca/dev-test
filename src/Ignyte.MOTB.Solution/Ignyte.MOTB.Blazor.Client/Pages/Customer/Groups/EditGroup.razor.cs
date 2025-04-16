using Ignyte.MOTB.BusinessLayer.GroupLeaderboardUsers;
using Ignyte.MOTB.BusinessLayer.Groups;
using Ignyte.MOTB.BusinessLayer.GroupToTournaments;
using Ignyte.MOTB.BusinessLayer.Tournaments;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.AspNetCore.Components;

namespace Ignyte.MOTB.Blazor.Client.Pages.Customer.Groups
{
    public partial class EditGroup : CustomComponentBase
    {
        [Parameter] public Guid? Key { get; set; }

        [Parameter][SupplyParameterFromQuery] public string? success { get; set; }
        [Parameter][SupplyParameterFromQuery] public bool subscribed { get; set; }

        [Parameter][SupplyParameterFromQuery] public bool successSave { get; set; } = false;

        public List<Group> listGroupsAll = new List<Group>();
        public List<Group> listGroupsForCurrentUser = new List<Group>();
        public int numberOfMembers = 0;
        private string? originalShortName;

        private string _renderMode = "unknown";

        private bool _isLeader = false;

        private PageOperation _currentOperation = PageOperation.Edit;

        public string WarningMessage { get; set; } = "";

        public bool IsInteractive { get; set; }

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
        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
                _renderMode = localRenderMode.ToString();
                if (localRenderMode is RenderModes.WasmInteractive or RenderModes.ServerInteractive)
                {
                    IsInteractive = true;
                }

                var uri = NavigationManagerInstance.Uri;
                if (uri.Contains("successSave=True"))
                {
                    ShowNotifications();

                    var uriWithoutQuery = uri.Split('?')[0];
                    NavigationManagerInstance.NavigateTo(uriWithoutQuery, replace: true);
                }

                if (uri.Contains("subscribed=True"))
                {
                    ShowNotifications();

                    var uriWithoutQuery = uri.Split('?')[0];
                    NavigationManagerInstance.NavigateTo(uriWithoutQuery, replace: true);
                }
            }

            await base.OnAfterRenderAsync(firstRender);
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

                var currentUserId = await GetUserId();
                listGroupsForCurrentUser = (await groupListPortal.FetchAsync(currentUserId)).ToList();


                var uri = NavigationManagerInstance.Uri;
                if (uri.Contains("successSave=True"))
                {
                    ShowNotifications();
                }

                if (uri.Contains("subscribed=True"))
                {
                    ShowNotifications();
                }

                var targetGroup = listGroupsForCurrentUser.FirstOrDefault(group => group.Key == Key);

                if (targetGroup != null)
                {
                    numberOfMembers = targetGroup.NumberOfMembers;
                    CurrentGroup = targetGroup;
                }

                await vm.RefreshAsync(() => groupEditPortal.FetchAsync(Key));
                originalShortName = vm.Model.ShortName;


                if (vm.Model.LeaderTIdentityUserId.Equals(await GetUserId()) && vm.Model != null)
                {
                    _isLeader = true;
                }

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
        private void ShowNotifications()
        {
            if (successSave)
            {
                TNS.ShowSuccess("Successfully joined group");
            }

            if (subscribed)
            {
                TNS.ShowSuccess("Successfully subscribed");
            }

            if (success == "true")
            {
                TNS.ShowSuccess("Successfully joined the group");
            }
            else if (success == "alreadyjoined")
            {
                TNS.ShowInfo("Group is already joined");
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public async Task ClickSave()
        {

            if (originalShortName != vm.Model.ShortName)
            {
                if (listGroupsAll.Any(group => group.ShortName == vm.Model.ShortName))
                {
                    WarningMessage = $"The ShortName '{vm.Model.ShortName}' already exists.";
                    AddNotification("error");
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
                                        .GetUriWithQueryParameters($"/customer/dashboard",
                                            new Dictionary<string, object?>
                                            {
                                                ["successSave"] = true
                                            }));
                        }
                        else
                        {
                            Logger.LogError(vm.Exception, "Group save failed.");
                            TNS.ShowError($"Group edit failed: {vm.ViewModelErrorText}");
                        }
                    }
                    catch
                    {
                        Logger.LogError(vm.Exception, "Group save failed.");
                        TNS.ShowError($"Country save failed: {vm.ViewModelErrorText}");
                    }
                }
            }
            else
            {
                try
                {
                    WarningMessage = string.Empty;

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

                    if (vm.Exception != null)
                    {
                        Logger.LogError(vm.Exception, "Group save failed.");
                        TNS.ShowError($"Country save failed: {vm.ViewModelErrorText}");
                    }
                }
                catch
                {
                    Logger.LogError(vm.Exception, "Group save failed.");
                    TNS.ShowError($"Country save failed: {vm.ViewModelErrorText}");
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="state"></param>
        public void AddNotification(string state)
        {
            switch (state)
            {
                case "error":
                    Logger.LogError("Failed to save group");
                    TNS.ShowError("Failed to save group");
                    break;
                case "success":
                    TNS.ShowSuccess("Successfully saved group");
                    break;
                default:
                    break;
            }
        }
    }
}
