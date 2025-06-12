using Ignyte.MOTB.Blazor.Client.Pages.Customer.Groups.Section;
using Ignyte.MOTB.BusinessLayer.Groups;
using Ignyte.MOTB.BusinessLayer.GroupToTournaments;
using Ignyte.MOTB.DataAccess.PaymentRecords;
using Ignyte.MOTB.DataAccess.PaymentRecords.Query;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.QuickGrid;

using Newtonsoft.Json;
using Telerik.DataSource;


namespace Ignyte.MOTB.Blazor.Client.Pages.Customer.Groups
{
    public partial class EditGroup : CustomComponentBase
    {
        [Parameter] public Guid? Key { get; set; }

        [Parameter][SupplyParameterFromQuery(Name = "subscribed")] public bool Success { get; set; }
        [Parameter][SupplyParameterFromQuery(Name = "alreadyJoined")] public bool AlreadyJoined { get; set; }
        [Parameter][SupplyParameterFromQuery(Name = "subscribed")] public bool Subscribed { get; set; }
        [Parameter][SupplyParameterFromQuery(Name = "oneTimeFeePaid")] public bool OneTimeFeePaid { get; set; }
        [Parameter][SupplyParameterFromQuery(Name = "successSave")] public bool SuccessSave { get; set; } = false;

        private ActiveTournaments _activeTournamentsRef = new ActiveTournaments();

        private int _numberOfMembers = 0;
        private string? _originalShortName;
        private int _validToDays = -1;

        private string _renderMode = "unknown";

        private bool _isLeader = false;

        private PageOperation _currentOperation = PageOperation.Edit;

        private bool IsInteractive { get; set; }
        private bool ExtendedSubscriptionAvailable { get; set; } = false;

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
                NotifyWithNavigate();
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

                    NotifyWithNavigate();

                    await vmGroup.RefreshAsync(() => groupEditPortal.FetchAsync(Key));

                    await vmGroupToTournamentListForGroup.RefreshAsync(() =>
                        groupToTournamentListForGroupPortal.FetchAsync(Key));

                    _originalShortName = vmGroup.Model.ShortName;
                    _numberOfMembers = vmGroup.Model.NumberOfMembers;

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
        /// 
        /// </summary>
        private void NotifyWithNavigate()
        {
            // Check all relevant flags at once
            if (SuccessSave || Subscribed || OneTimeFeePaid || AlreadyJoined || Success)
            {
                ShowNotifications();

                var uri = NavigationManagerInstance.Uri;
                var uriWithoutQuery = uri.Split('?')[0];
                NavigationManagerInstance.NavigateTo(uriWithoutQuery, replace: true);
            }
        }

        /// <summary>
        /// Try to fetch valid to days for subscription
        /// </summary>
        /// <returns></returns>
        private async Task GetSubscriptionValidTo()
        {
            var queryPageObject = new PaymentRecordListQueryPageObject()
            {
                Skip = 0,
                Take = int.MaxValue,
                SortBy = "DateTimePurchased",
                SortDirection = SortDirection.Descending,
                UserIdSearchTerm = vmGroup.Model?.LeaderTIdentityUserId ?? Guid.Empty,
                GroupIdSearchTerm = vmGroup.Model?.Key ?? Guid.Empty,
                PaymentTypeSearchTerm = string.Empty
            };

            var jsonData = JsonConvert.SerializeObject(queryPageObject);
            await vmPaymentRecordList.RefreshAsync(() => paymentRecordListPortal.FetchAsync(jsonData, ""));

            if (vmPaymentRecordList.Model != null)
            {
                if (vmPaymentRecordList.Model.Any(pr => pr.PaymentType == PaymentType.Subscription))
                {
                    var subscriptionValidTo = vmPaymentRecordList?.Model
                        .OrderByDescending(pr => pr.DateTimePurchased)
                        .First(pr => pr.PaymentType == PaymentType.Subscription)
                        .SubscriptionValidTo;
                    
                    Logger.LogInformation("----------------------------SubscriptionValidTo: {SubscriptionValidTo}", subscriptionValidTo);
                    if (subscriptionValidTo != null)
                    {
                        _validToDays = (subscriptionValidTo.Value - DateTime.Now).Days;
                    }
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        private void ShowNotifications()
        {
            if (SuccessSave)
            {
                TNS.ShowSuccess("Successfully joined group");
            }

            if (Subscribed)
            {
                TNS.ShowSuccess("Successfully subscribed");
            }

            if (OneTimeFeePaid)
            {
                TNS.ShowSuccess("Successfully paid one time fee");
            }

            if (Success)
            {
                TNS.ShowSuccess("Successfully joined the group");
            }
            
            if (AlreadyJoined)
            {
                TNS.ShowInfo("Group is already joined");
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private async Task ClickSave()
        {
            if (_originalShortName != vmGroup.Model.ShortName)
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
        private void AddNotification(string state, string message = "")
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


            if (vmGroup.Model!.NumberOfMembers > GroupMaxFreeMembers &&
                vmGroup.Model!.NumberOfMembers <= GroupMaxStandardSubscriptionMembers &&
                vmGroup.Model!.IsSubscriptionActive is false &&
                vmGroup.Model!.IsExtendedSubscriptionActive is false
               )
            {
                var paidTournamentList = vmPaymentRecordList.Model
                    .Where(pr => pr.TTournamentKey is not null && pr.PaymentType == PaymentType.OneTimeFee)
                    .Select(pr => pr.TTournamentKey).Distinct().ToList();

                var allTournamentsPaid = false;

                if (paidTournamentList is { Count: > 0 })
                {
                    if (vmGroupToTournamentListForGroup.Model.Count > 0)
                    {
                        // 5. If all tournaments in the group are paid, we can invite new members.
                        allTournamentsPaid = vmGroupToTournamentListForGroup.Model
                            .All(gtt => paidTournamentList.Contains(gtt.TTournamentKey));
                    }
                }

                if (allTournamentsPaid) return true;
            }

            // If group did not join any tournaments and did not hit hard limit on member numbers 
            if (vmGroupToTournamentListForGroup.Model.Count < 1 && vmGroup.Model.NumberOfMembers <= GroupMaxStandardSubscriptionMembers) return true;

            // 4.     Anything else is inactive.
            return false;
        }


        /// <summary>
        /// Returns true if the group is a private group with free subscription.
        /// </summary>
        /// <returns></returns>
        private bool IsSubscriptionFree()
        {
            var paidTournamentList = vmPaymentRecordList.Model
                .Where(pr => pr.TTournamentKey is not null && pr.PaymentType == PaymentType.OneTimeFee)
                .Select(pr => pr.TTournamentKey).Distinct().ToList();

            var allTournamentsPaid = false;
            if (paidTournamentList is { Count: > 0 })
            {
                // 5. If all tournaments in the group are paid, we can invite new members.
                allTournamentsPaid = vmGroupToTournamentListForGroup.Model
                    .All(gtt => paidTournamentList.Contains(gtt.TTournamentKey));
            }

            return allTournamentsPaid is false &&
                   vmGroup.Model is
                   {
                       IsSubscriptionActive: false,
                       IsExtendedSubscriptionActive: false
                   } &&
                   vmGroup.Model.NumberOfMembers <= GroupMaxFreeMembers;
        }


        /// <summary>
        /// Returns true if the group is a private group with free subscription.
        /// </summary>
        /// <returns></returns>
        private bool IsOneTimeFeePaid()
        {
            var paidTournamentList = vmPaymentRecordList.Model
                .Where(pr => pr.TTournamentKey is not null && pr.PaymentType == PaymentType.OneTimeFee)
                .Select(pr => pr.TTournamentKey).Distinct().ToList();

            Console.WriteLine($"list of tournament keys: {JsonConvert.SerializeObject(paidTournamentList)}");

            var allTournamentsPaid = false;
            if (paidTournamentList is { Count: > 0 })
            {
                // 5. If all tournaments in the group are paid, we can invite new members.
                allTournamentsPaid = vmGroupToTournamentListForGroup.Model
                    .All(gtt => paidTournamentList.Contains(gtt.TTournamentKey));
            }

            return allTournamentsPaid && vmGroup.Model is { IsSubscriptionActive: false, IsExtendedSubscriptionActive: false } ;
        }

        /// <summary>
        /// Returns true if the group is a private group with free subscription.
        /// </summary>
        /// <returns></returns>
        private bool GroupHasNoTournaments()
        {
            return vmGroupToTournamentListForGroup.Model.Count < 1;
        }

        /// <summary>
        /// Returns true if the group is a private group with an active subscription.
        /// </summary>
        /// <returns></returns>
        private bool IsSubscriptionStandard()
        {
            return vmGroup.Model is { IsSubscriptionActive: true, IsExtendedSubscriptionActive: false } &&
                         _validToDays >= 0;
        }

        /// <summary>
        /// Returns true if the group is a private group with an active extended subscription.
        /// </summary>
        /// <returns></returns>
        private bool IsSubscriptionExtended()
        {
            return vmGroup.Model is { IsSubscriptionActive: false, IsExtendedSubscriptionActive: true } &&
                   _validToDays >= 0;
        }

        /// <summary>
        /// Returns the current subscription status as a formatted string.
        /// </summary>
        /// <returns></returns>
        private MarkupString CurrentSubscription()
        {
            if (IsSubscriptionExtended())
            {
                return $"Extended subscription (up to {GroupMaxExtendedSubscriptionMembers} members), remaining days: {_validToDays}".AsMarkup();
            }
            else if (IsSubscriptionStandard())
            {
                return $"Standard subscription (up to {GroupMaxStandardSubscriptionMembers} members), remaining days: {_validToDays}".AsMarkup();
            }
            else if(IsOneTimeFeePaid())
            {
                return $"One Time Fee Paid (unlimited members)".AsMarkup();
            }
            else if (IsSubscriptionFree())
            {
                return $"Free subscription (up to {GroupMaxFreeMembers} members)".AsMarkup();
            }
            else if (GroupHasNoTournaments())
            {
                return $" Free subscription, no tournaments selected".AsMarkup();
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
        private MarkupString CurrentSubscriptionToolTip()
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
        private MarkupString CurrentSubscriptionCurrencyIcon()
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

            if (IsOneTimeFeePaid())
            {
                NavigationManagerInstance
                    .NavigateTo($"/customer/upgradepertournament/{Key}");

            }

            if (IsSubscriptionFree())
            {
                NavigationManagerInstance
                    .NavigateTo($"/customer/upgradesubscriptionfromfree/{Key}");

            }

            if (GroupHasNoTournaments())
            {
                NavigationManagerInstance
                    .NavigateTo($"/customer/upgradenotournament/{Key}");

            }
        }

        private async Task OnDeleteClickHandler()
        {
            await _activeTournamentsRef.RefreshQuickGrid();
        }
    }
}
