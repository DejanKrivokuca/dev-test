using Ignyte.MOTB.BusinessLayer.Groups;
using Ignyte.MOTB.Blazor.Client.Entities;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Telerik.Blazor.Components;
using Telerik.Blazor;
using Ignyte.MOTB.Blazor.Client.Pages.Admin.Tournaments;
using Ignyte.MOTB.BusinessLayer.Game;
using Ignyte.MOTB.BusinessLayer.Tournaments;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.Blazor.Client.Services;
using Ignyte.MOTB.RazorComponents.SharedClasses;

namespace Ignyte.MOTB.Blazor.Client.Pages.Customer.Groups
{
    public partial class EditGroupByKey : CustomComponentBase
    {
        public List<Group> listGroups = new List<Group>();
        public List<Group> listGroupsInfo = new List<Group>();
        public List<Tournament> listTournaments = new List<Tournament>();
        public string WarningMessage { get; set; } = "";
        private string? originalShortName;
        public int numberOfMembers = 0;

        [Parameter]
        public Guid? Key { get; set; }

        public bool IsInteractive { get; set; }
        private string _renderMode = "unknown";

        public TelerikNotification? NotificationReference { get; set; }
        private PageOperation _currentOperation = PageOperation.Edit;

        [Parameter]
        [SupplyParameterFromQuery]
        public string? success { get; set; }

        [Parameter]
        [SupplyParameterFromQuery]
        public bool successSave { get; set; } = false;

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
            // Every page _must_ initialize the state manager
            await StateManagerInstance.InitializeAsync();

            var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
            _renderMode = localRenderMode.ToString();

            vm.ModelPropertyChanged += async (s, e) => await InvokeAsync(() => StateHasChanged());
            listGroups = (await groupListPortal.FetchAsync()).ToList();
            listTournaments = (await groupToTournamentListPortal.FetchAsync(Key)).ToList();
            listGroupsInfo = (await groupToUserListPortal.FetchAsync(EntityConstants.TIdentityUserId)).ToList();

            if (successSave)
            {
                NotificationReference?.Show(NotificationService.GetSuccessNotificationModel("Successfully joined group"));
            }


            if (success == "true")
            {
                NotificationReference?.Show(NotificationService.GetSuccessNotificationModel("Successfully joined the group"));
            }
            else if (success == "showinfo")
            {
                NotificationReference?.Show(NotificationService.GetSuccessNotificationModel("Group is already joined"));
            }

                var targetGroup = listGroupsInfo.FirstOrDefault(group => group.Key == Key);

            if(targetGroup != null)
                numberOfMembers = targetGroup.NumberOfMembers;

            await vm.RefreshAsync(() => groupEditPortal.FetchAsync(Key));
            originalShortName = vm.Model.ShortName;
        }

        public async Task clickSave()
        {

            if (originalShortName != vm.Model.ShortName)
            {
                if (listGroups.Any(group => group.ShortName == vm.Model.ShortName))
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
                            NotificationReference?.ShowError($"Group edit failed: {vm.ViewModelErrorText}");
                        }
                    }
                    catch
                    {
                        NotificationReference?.ShowError($"Country save failed: {vm.ViewModelErrorText}");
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
                        NotificationReference?.ShowError($"Country save failed: {vm.ViewModelErrorText}");
                    }
                }
                catch
                {
                    NotificationReference?.ShowError($"Country save failed: {vm.ViewModelErrorText}");
                }

            }
        }

        public void AddNotification(string state)
        {
            switch (state)
            {
                case "error":
                    NotificationReference?.Show(new NotificationModel()
                    {
                        Text = "Failed to save group",
                        ThemeColor = ThemeConstants.Notification.ThemeColor.Error
                    });
                    break;
                case "success":
                    NotificationReference?.Show(new NotificationModel()
                    {
                        Text = "Successfully saved group",
                        ThemeColor = ThemeConstants.Notification.ThemeColor.Success
                    });
                    break;
                default:
                    break;
            }
        }
    }
}
