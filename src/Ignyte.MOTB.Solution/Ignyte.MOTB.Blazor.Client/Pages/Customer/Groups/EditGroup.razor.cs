using Ignyte.MOTB.Blazor.Client.Pages.Customer.Groups.Section;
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

        private ActiveTournaments _activeTournamentsRef = new ActiveTournaments();

        public int numberOfMembers = 0;
        private string? originalShortName;
        private int _validToDays = -1;

        private string _renderMode = "unknown";

        private bool _isLeader = false;

        private PageOperation _currentOperation = PageOperation.Edit;

        public bool IsInteractive { get; set; }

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

                    var uri = NavigationManagerInstance.Uri;
                    if (uri.Contains("successSave=True"))
                    {
                        ShowNotifications();
                    }

                    if (uri.Contains("subscribed=True"))
                    {
                        ShowNotifications();
                    }

                    await vmGroup.RefreshAsync(() => groupEditPortal.FetchAsync(Key));
                    originalShortName = vmGroup.Model.ShortName;
                    numberOfMembers = vmGroup.Model.NumberOfMembers;

                    if (vmGroup.Model.LeaderTIdentityUserId.Equals(await GetUserId()) && vmGroup.Model != null)
                    {
                        _isLeader = true;
                    }

                    await GetSubscriptionValidTo();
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
                var sameShortNameGroups = (await groupListPortal.FetchAsync(vmGroup.Model.ShortName)).ToList();

                if (sameShortNameGroups.Any())
                {
                    AddNotification("error", $"Group with short name '{vmGroup.Model.ShortName}' already exists.");
                    return;
                }
                else
                {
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
        /// <param name="message"></param>
        public void AddNotification(string state, string message = "")
        {
            switch (state)
            {
                case "error":
                    if (!string.IsNullOrEmpty(message))
                    {
                        Logger.LogError("Failed to save group, {ErrorMessage}", message);
                        TNS.ShowError($"Failed to save group, {message}");
                    }
                    else
                    {
                        Logger.LogError("Failed to save group");
                        TNS.ShowError("Failed to save group");
                    }
                    break;
                case "success":
                    TNS.ShowSuccess("Successfully saved group");
                    break;
                default:
                    break;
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


        /// <summary>
        /// Returns true if the group is a private group with free subscription.
        /// </summary>
        /// <returns></returns>
        public bool IsSubscriptionFree()
        {
            return vmGroup.Model is { IsSubscriptionActive: false, IsExtendedSubscriptionActive: false } &&
                   vmGroup.Model.NumberOfMembers <= GroupMaxFreeMembers;
        }

        /// <summary>
        /// Returns true if the group is a private group with an active subscription.
        /// </summary>
        /// <returns></returns>
        public bool IsSubscriptionStandard()
        {
            return vmGroup.Model is { IsSubscriptionActive: true, IsExtendedSubscriptionActive: false } &&
                   _validToDays >= 0;
        }

        /// <summary>
        /// Returns true if the group is a private group with an active extended subscription.
        /// </summary>
        /// <returns></returns>
        public bool IsSubscriptionExtended()
        {
            return vmGroup.Model is { IsSubscriptionActive: false, IsExtendedSubscriptionActive: true } &&
                   _validToDays >= 0;
        }

        /// <summary>
        /// Returns the current subscription status as a formatted string.
        /// </summary>
        /// <returns></returns>
        public MarkupString CurrentSubscription()
        {
            if (IsSubscriptionExtended())
            {
                return $"Extended subscription (up to {GroupMaxExtendedSubscriptionMembers} members), remaining days: {_validToDays}".AsMarkup();
            }
            else if(IsSubscriptionStandard())
            {
                return $"Standard subscription (up to {GroupMaxStandardSubscriptionMembers} members), remaining days: {_validToDays}".AsMarkup();
            }
            else if (IsSubscriptionFree())
            {
                return $"Free subscription (up to {GroupMaxFreeMembers} members)".AsMarkup();
            }
            else 
            {
                return "Unknown subscription".AsMarkup();
            }
        }

        /// <summary>
        /// Returns the current subscription status as a formatted string.
        /// </summary>
        /// <returns></returns>
        public MarkupString CurrentSubscriptionToolTip()
        {
            if (IsSubscriptionExtended())
            {
                return $"<a class=\"icon-subscription\" href=\"javascript:void(0);\" title=\"Subscription: {GroupMaxExtendedSubscriptionMembers}/{_validToDays}\">{CurrentSubscriptionCurrencyIcon()}</a>"
                    .AsMarkup();
            }

            if (IsSubscriptionStandard())
            {
                return $"<a class=\"icon-subscription\" href=\"javascript:void(0);\" title=\"Subscription: {GroupMaxStandardSubscriptionMembers}/{_validToDays}\">{CurrentSubscriptionCurrencyIcon()}</a>"
                    .AsMarkup();
            }

            return "".AsMarkup();
        }


        /// <summary>
        /// Returns the current subscription status as a formatted string.
        /// </summary>
        /// <returns></returns>
        public MarkupString CurrentSubscriptionCurrencyIcon()
        {

            if (string.IsNullOrWhiteSpace(StripePlanCurrentCurrencyISO))
                return Constants.StripeExtensions.Currency.ISONotAvailable.AsMarkup();

            // normalize to lower‐case for matching
            return StripePlanCurrentCurrencyISO.ToLowerInvariant() switch
            {
                "usd" => "<img src=\"assets/images/subscription-dollar-white.png\" alt=\"\">".AsMarkup(),
                "eur" => "<img src=\"assets/images/subscription-euro-white.png\" alt=\"\">".AsMarkup(),
                _ => Constants.StripeExtensions.Currency.ISONotAvailable.AsMarkup()
            };
        }

        private void UpgradeSubscription()
        {
            if (IsSubscriptionFree())
            {
                NavigationManagerInstance
                    .NavigateTo($"/customer/upgradesubscriptionfromfree/{Key}");

            }

            if (IsSubscriptionStandard())
            {
                NavigationManagerInstance
                    .NavigateTo($"/customer/upgradesubscriptionfromstandard/{Key}");

            }

        }

        private async Task OnDeleteClickHandler()
        {
            await _activeTournamentsRef.RefreshQuickGrid();
        }
    }
}
