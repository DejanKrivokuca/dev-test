using Ignyte.MOTB.BusinessLayer.Groups;
using Ignyte.MOTB.DataAccess.PaymentRecords.Query;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.QuickGrid;
using Newtonsoft.Json;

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
        private int _validToDays = -1;

        private string _renderMode = "unknown";

        private bool _isLeader = false;

        private PageOperation _currentOperation = PageOperation.Edit;

        public string WarningMessage { get; set; } = "";

        public bool IsInteractive { get; set; }

        public Group? CurrentGroup { get; set; }

        private async Task DeleteGroup(Guid? key)
        {
            if (key == null) return;
            vmGroup.Model.Delete();
            await vmGroup.SaveAsync();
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

                vmGroup.ModelPropertyChanged += async (s, e) => await InvokeAsync(() => StateHasChanged());


                if (localRenderMode is RenderModes.WasmInteractive or RenderModes.ServerInteractive)
                {
                    IsInteractive = true;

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

                    await vmGroup.RefreshAsync(() => groupEditPortal.FetchAsync(Key));
                    originalShortName = vmGroup.Model.ShortName;


                    if (vmGroup.Model.LeaderTIdentityUserId.Equals(await GetUserId()) && vmGroup.Model != null)
                    {
                        _isLeader = true;
                    }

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

            if (originalShortName != vmGroup.Model.ShortName)
            {
                if (listGroupsAll.Any(group => group.ShortName == vmGroup.Model.ShortName))
                {
                    WarningMessage = $"The ShortName '{vmGroup.Model.ShortName}' already exists.";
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
                                vmGroup.Model.CreatedBy = await GetUserName();
                                await vmGroup.SaveAsync();
                                break;
                            case PageOperation.Edit:
                                vmGroup.Model.LastUpdatedBy = await GetUserName();
                                await vmGroup.SaveAsync();
                                break;
                            default:
                                break;
                        }

                        if (vmGroup.Exception == null)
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
                            Logger.LogError(vmGroup.Exception, "Group save failed.");
                            TNS.ShowError($"Group edit failed: {vmGroup.ViewModelErrorText}");
                        }
                    }
                    catch
                    {
                        Logger.LogError(vmGroup.Exception, "Group save failed.");
                        TNS.ShowError($"Country save failed: {vmGroup.ViewModelErrorText}");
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
                            vmGroup.Model.CreatedBy = await GetUserName();
                            await vmGroup.SaveAsync();
                            break;
                        case PageOperation.Edit:
                            vmGroup.Model.LastUpdatedBy = await GetUserName();
                            await vmGroup.SaveAsync();
                            break;
                        default:
                            break;
                    }

                    if (vmGroup.Exception != null)
                    {
                        Logger.LogError(vmGroup.Exception, "Group save failed.");
                        TNS.ShowError($"Country save failed: {vmGroup.ViewModelErrorText}");
                    }
                }
                catch
                {
                    Logger.LogError(vmGroup.Exception, "Group save failed.");
                    TNS.ShowError($"Country save failed: {vmGroup.ViewModelErrorText}");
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
