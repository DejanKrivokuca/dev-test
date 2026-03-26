using Csla.Blazor;
using Ignyte.MOTB.Blazor.Client.Components;
using Ignyte.MOTB.Blazor.Client.Pages.Customer.Groups.Section;
using Ignyte.MOTB.BusinessLayer.Groups;
using Ignyte.MOTB.BusinessLayer.GroupToTournaments;
using Ignyte.MOTB.BusinessLayer.PaymentRecords;
using Ignyte.MOTB.DataAccess.Groups;
using Ignyte.MOTB.DataAccess.GroupToTournaments.Query;
using Ignyte.MOTB.DataAccess.PaymentRecords;
using Ignyte.MOTB.DataAccess.PaymentRecords.Query;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.QuickGrid;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;

using Newtonsoft.Json;

using Telerik.DataSource;


namespace Ignyte.MOTB.Blazor.Client.Pages.Customer.Groups
{
    public partial class EditGroup : CustomComponentBase
    {
        [Parameter] public Guid? GroupKey { get; set; }

        [Parameter]
        [SupplyParameterFromQuery(Name = "subscribed")]
        public bool Success { get; set; }

        [Parameter]
        [SupplyParameterFromQuery(Name = "alreadyJoined")]
        public bool AlreadyJoined { get; set; }

        [Parameter]
        [SupplyParameterFromQuery(Name = "subscribed")]
        public bool Subscribed { get; set; }

        [Parameter]
        [SupplyParameterFromQuery(Name = "oneTimeFeePaid")]
        public bool OneTimeFeePaid { get; set; }

        [Parameter]
        [SupplyParameterFromQuery(Name = "successSave")]
        public bool SuccessSave { get; set; } = false;

        [Parameter]
        [SupplyParameterFromQuery(Name = "successCreate")]
        public bool SuccessCreate { get; set; } = false;

        // Stripe session ID for post-checkout redirect lookup
        [Parameter]
        [SupplyParameterFromQuery(Name = "session_id")]
        public string? SessionId { get; set; }

        [Parameter]
        [SupplyParameterFromQuery(Name = "paymentCancelled")]
        public bool PaymentCancelled { get; set; } = false;

        [Parameter]
        [SupplyParameterFromQuery(Name = "paymentType")]
        public string? PaymentTypeQuery { get; set; }

        // Detect if this is a post-checkout redirect that needs group lookup
        private bool IsCheckoutSuccessRedirect => !string.IsNullOrEmpty(SessionId);

        private List<Guid> _paidTournamentList = [];
        private List<Guid> _joinedTournamentList = [];

        private ActiveTournaments _activeTournamentsRef = new ActiveTournaments();

        private int _numberOfMembers = 0;
        private string? _originalShortName;
        private int _validToDays = -1;

        private string _renderMode = "unknown";

        private bool _isLeader = false;
        private bool _isModalLoading = true;
        private string WarningMessage { get; set; } = "";

        private HttpClient Http { get; set; }
        private PricingOptionsJoinTournamentComponent? PricingRef { get; set; }
        private string? SelectedPricing { get; set; }
        private bool _validSelection;

        private PageOperation _currentOperation = PageOperation.Edit;

        private bool IsInteractive { get; set; }

        public EditGroup()
        {
            this.Http = new HttpClient();
        }

        private async Task DeleteGroup(Guid? key)
        {
            if (key == null) return;
            vmGroup.Model.Delete();
            await vmGroup.SaveAsync();
        }

        ///// <summary>
        ///// 
        ///// </summary>
        ///// <param name="firstRender"></param>
        ///// <returns></returns>
        //protected override async Task OnAfterRenderAsync(bool firstRender)
        //{
        //    if (firstRender)
        //    {
        //        await NotifyWithNavigate();
        //    }

        //    await base.OnAfterRenderAsync(firstRender);
        //}

        protected override async Task OnInitializedAsync()
        {
            try
            {
                await base.OnInitializedAsync();

                // Every page _must_ initialize the state manager
                await StateManagerInstance.InitializeAsync();

                // Handle post-checkout redirect - lookup group by Stripe session ID
                if (IsCheckoutSuccessRedirect)
                {
                    var paymentRecord = await LookupPaymentRecordBySessionId(SessionId!);

                    if (paymentRecord?.TGroupKey != null && paymentRecord.TGroupKey != Guid.Empty)
                    {
                        // Redirect to the actual group page with appropriate query params
                        var queryParams = new Dictionary<string, object?>();
                        if (Subscribed) queryParams["subscribed"] = true;
                        if (OneTimeFeePaid)
                        {
                            queryParams["oneTimeFeePaid"] = true;
                            if (!string.IsNullOrEmpty(PaymentTypeQuery))
                            {
                                queryParams["paymentType"] = PaymentTypeQuery;
                            }
                        }

                        var actualGroupUrl = NavigationManagerInstance.GetUriWithQueryParameters(
                            $"/customer/editgroup/{paymentRecord.TGroupKey}",
                            queryParams);
                        NavigationManagerInstance.NavigateTo(actualGroupUrl, replace: true);
                        return;
                    }
                    else
                    {
                        // Payment record not found yet - may need to wait for webhook
                        // Show error and redirect to dashboard
                        TNS.ShowError("Payment record not found. Please check your groups on the dashboard.");
                        NavigationManagerInstance.NavigateTo("/customer/dashboard", replace: true);
                        return;
                    }
                }

                var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
                _renderMode = localRenderMode.ToString();

                vmGroup.ModelPropertyChanged += async (s, e) => await InvokeAsync(() => StateHasChanged());


                if (localRenderMode is RenderModes.WasmInteractive or RenderModes.ServerInteractive)
                {
                    IsInteractive = true;

                    await vmGroup.RefreshAsync(() => groupEditPortal.FetchAsync(GroupKey));
                    await vmGroupToTournamentListForGroup.RefreshAsync(() =>
                        groupToTournamentListForGroupPortal.FetchAsync(GroupKey));


                    await NotifyWithNavigate();
                    await FetchPaymentRecordListAsync();
                    
                    _validToDays = GetSubscriptionValidTo(vmPaymentRecordList);
                    await FetchActiveTournamentsForGroup();
                    
                    _paidTournamentList = vmPaymentRecordList.Model
                        .Where(pr => pr.TTournamentKey.HasValue && pr.PaymentType == PaymentType.OneTimeFee)
                        .Select(pr => pr.TTournamentKey!.Value).Distinct().ToList();

                    _joinedTournamentList = vmGroupToTournamentListForGroup.Model.Select(gtt => gtt.TTournamentKey)
                        .Distinct().ToList();
                    _originalShortName = vmGroup.Model.ShortName;
                    _numberOfMembers = vmGroup.Model.NumberOfMembers;

                    if (vmGroup.Model.LeaderTIdentityUserId.Equals(await GetUserId()) && vmGroup.Model != null)
                    {
                        _isLeader = true;
                    }

                    await vmGroupPrivate.RefreshAsync(() => groupPrivateEditPortal.CreateAsync());
                    await vmGroupJoinToTournament.RefreshAsync(() => groupJoinToTournamentPortal.CreateAsync());

                    vmGroupPrivate.ModelPropertyChanged += async (s, e) => { await InvokeAsync(StateHasChanged); };

                    vmGroupJoinToTournament.ModelPropertyChanged += async (s, e) =>
                    {
                        await InvokeAsync(StateHasChanged);
                    };

                    if (vmGroup.Model != null)
                    {
                        vmGroupPrivate.Model.Name = vmGroup.Model.Name;
                        vmGroupPrivate.Model.ShortName = vmGroup.Model.ShortName;

                        vmGroupJoinToTournament.Model.Name = vmGroup.Model.Name;
                        vmGroupJoinToTournament.Model.EntryPaymentMethod = "stripe";
                        vmGroupJoinToTournament.Model.TGroupKey = vmGroup.Model.Key ?? Guid.Empty;
                    }

                    await NotifyWithNavigate();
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
        private async Task NotifyWithNavigate()
        {
            // Check all relevant flags at once
            if (SuccessCreate || SuccessSave || Subscribed || OneTimeFeePaid || AlreadyJoined || Success || PaymentCancelled)
            {
                ShowNotifications();

                await JSRuntime.InvokeVoidAsync(
                    "window.history.replaceState", null, "",
                    NavigationManagerInstance.Uri.Split('?')[0]);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private async Task FetchActiveTournamentsForGroup()
        {
            var activeTournamentListForGroupQueryPageObject = new GroupToTournamentListQueryPageObject()
            {
                Skip = 0,
                Take = int.MaxValue,
                GroupKeySearchTerm = GroupKey,
                EntryInputActiveSearchTerm = true
            };
            var jsonDatActiveTournamentForGroup = JsonConvert.SerializeObject(activeTournamentListForGroupQueryPageObject);

            await vmActiveTournamentListForGroup.RefreshAsync(() =>
                groupToTournamentListForGroupPortal.FetchAsync(jsonDatActiveTournamentForGroup, ""));
        }

        /// <summary>
        /// Try to fetch valid to days for subscription
        /// </summary>
        /// <returns></returns>
        private int GetSubscriptionValidTo(ViewModel<PaymentRecordList> paymentRecordList)
        {
            var validToDays = -1;
            if (paymentRecordList.Model != null)
            {
                if (paymentRecordList.Model.Any(pr => pr.PaymentType == PaymentType.Subscription))
                {
                    var subscriptionValidTo = paymentRecordList?.Model
                        .OrderByDescending(pr => pr.DateTimePurchased)
                        .First(pr => pr.PaymentType == PaymentType.Subscription)
                        .SubscriptionValidTo;

                    Logger.LogInformation("----------------------------SubscriptionValidTo: {SubscriptionValidTo}",
                        subscriptionValidTo);
                    if (subscriptionValidTo != null)
                    {
                        validToDays = (subscriptionValidTo.Value - DateTime.Now).Days;
                    }
                }
            }

            return validToDays;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private async Task FetchPaymentRecordListAsync()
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
        }

        /// <summary>
        /// 
        /// </summary>
        private void ShowNotifications()
        {
            if (SuccessCreate)
            {
                TNS.ShowSuccess(Localizer["Success_CreatedGroup"]);
            }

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
                if (PaymentTypeQuery == "PerTournamentPerGameType")
                {
                    TNS.ShowSuccess(Localizer["Payment_SuccessPerTournamentPerGameType"]);
                }
                else
                {
                    TNS.ShowSuccess(Localizer["Payment_SuccessPerTournament"]);
                }
            }

            if (Success)
            {
                TNS.ShowSuccess("Successfully joined the group");
            }

            if (AlreadyJoined)
            {
                TNS.ShowInfo("Group is already joined");
            }

            if (PaymentCancelled)
            {
                if (PaymentTypeQuery == "PerTournamentPerGameType")
                {
                    TNS.ShowInfo(Localizer["Payment_CancelledPerTournamentPerGameType"]);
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
        /// Determines whether the group is considered "subscription–active".
        /// </summary>
        private bool GroupSubscriptionActive()
        {
            // 1.     Fail fast if the view-model or its Model is missing.
            if (vmGroup?.Model == null)
                return false;

            // 1-B. Block if subscription is expired (only applies to subscription-mode groups)
            if (vmGroup.Model.IsSubscriptionExpired)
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

            if (vmGroup.Model!.NumberOfMembers > GroupMaxFreeMembers &&
                vmGroup.Model!.NumberOfMembers <= GroupMaxStandardSubscriptionMembers &&
                vmGroup.Model!.IsSubscriptionActive is false &&
                vmGroup.Model!.AllActiveTournamentsPaid
               )
            {
                return true;
            }

            // If group did not join any tournaments and did not hit hard limit on member numbers 
            if (vmGroupToTournamentListForGroup.Model.Count < 1 &&
                vmGroup.Model.NumberOfMembers <= GroupMaxStandardSubscriptionMembers) return true;

            // 4.     Anything else is inactive.
            return false;
        }

        /// <summary>
        /// Returns true when group is in read-only mode (subscription expired but data visible)
        /// </summary>
        private bool IsReadOnlyMode()
        {
            if (vmGroup?.Model == null) return false;
            return vmGroup.Model.IsSubscriptionExpired;
        }

        /// <summary>
        /// Returns true if group data should be displayed (active OR read-only mode)
        /// </summary>
        private bool ShouldShowGroupContent()
        {
            if (vmGroup?.Model == null) return false;
            // Show content if: subscription active OR subscription expired (read-only)
            return GroupSubscriptionActive() || vmGroup.Model.IsSubscriptionExpired;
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
        /// Returns the current subscription status as a formatted string.
        /// </summary>
        /// <returns></returns>
        private MarkupString CurrentSubscription()
        {
            if (IsSubscriptionStandard())
            {
                //return
                //    $"Unlimited subscription (up to {GroupMaxStandardSubscriptionMembers} members), remaining days: {_validToDays}"
                //        .AsMarkup();
                return Localizer["Subscription_Unlimited", GroupMaxStandardSubscriptionMembers, _validToDays].Value
                    .AsMarkup();
            }
            else if (IsReadOnlyMode())
            {
                return Localizer["Subscription_Expired_Owner"].Value.AsMarkup();
            }
            else if (IsPerGameTypeFeePaid())
            {
                return Localizer["Subscription_PerGameType"].Value.AsMarkup();
            }
            else if (IsSubscriptionFree())
            {
                //return $"Free subscription (up to {GroupMaxFreeMembers} members)".AsMarkup();
                return Localizer["Subscription_Free", GroupMaxFreeMembers].Value.AsMarkup();
            }
            else if (GroupHasNoTournaments())
            {
                //return $"Free subscription, no tournaments selected".AsMarkup();
                return Localizer["Subscription_FreeNoTournamentSelected"].Value.AsMarkup();
            }
            else
            {
                //return "Unknown subscription".AsMarkup();
                return Localizer["Subscription_Unknown"].Value.AsMarkup();
            }
        }

        /// <summary>
        /// Returns the current subscription status as a formatted string.
        /// </summary>
        /// <returns></returns>
        private MarkupString CurrentSubscriptionToolTip()
        {
            if (IsSubscriptionStandard())
            {
                var subscriptionTitle = Localizer["Tooltip_Subscription", GroupMaxStandardSubscriptionMembers, _validToDays];
                return
                    $"<a class=\"icon-subscription\" href=\"javascript:void(0);\" title=\"{subscriptionTitle}\">{CurrentSubscriptionCurrencyIcon()}</a>"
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

        private async Task OnDeleteClickHandler()
        {
            await _activeTournamentsRef.RefreshQuickGrid();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="arg"></param>
        /// <returns></returns>
        private async Task PrepareMember(MouseEventArgs arg)
        {
            _isModalLoading = true;

            _isModalLoading = false;
            await InvokeAsync(StateHasChanged);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="pricingModel"></param>
        /// <returns></returns>
        private void OnPricingChanged(string pricingModel)
        {
            SelectedPricing = pricingModel;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="validSelectionState"></param>
        private void OnValidSelectionChanged(bool validSelectionState)
        {
            _validSelection = validSelectionState;
            if (validSelectionState)
            {
                vmGroupJoinToTournament.Model.TTournamentKey = PricingRef?.SelectedTournamentKey ?? Guid.Empty;
                vmGroupJoinToTournament.Model.TGameTypeKey = PricingRef?.SelectedGameTypeKey ?? Guid.Empty;
                vmGroupJoinToTournament.Model.MaxEntriesPerPlayer = PricingRef?.MaxEntriesPerPlayer ?? 1;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="joinGroupToTournament"></param>
        /// <returns></returns>
        private async Task<bool> IsAlreadyJoined(GroupJoinToTournament joinGroupToTournament)
        {
            var groupToTournamentCriteria = new GroupToTournamentListQueryPageObject()
            {
                SortBy = string.Empty,
                Take = int.MaxValue,
                Skip = 0,
                GroupKeySearchTerm = joinGroupToTournament.TGroupKey,
                TournamentKeySearchTerm = joinGroupToTournament.TTournamentKey,
                GameTypeKeySearchTerm = joinGroupToTournament.TGameTypeKey
            };
            var mainJsonData = JsonConvert.SerializeObject(groupToTournamentCriteria);
            var totalCount = (await readOnlyGroupToTournamentListTotalCountPortal.FetchAsync(mainJsonData)).TotalCount;

            return totalCount > 0;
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
                                vmGroup.Model.CreatedBy = (await GetUserId()).ToString();
                                await vmGroup.SaveAsync();
                                break;
                            case PageOperation.Edit:
                                vmGroup.Model.LastUpdatedBy = (await GetUserId()).ToString();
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
                            vmGroup.Model.CreatedBy = (await GetUserId()).ToString();
                            await vmGroup.SaveAsync();
                            break;
                        case PageOperation.Edit:
                            vmGroup.Model.LastUpdatedBy = (await GetUserId()).ToString();
                            await vmGroup.SaveAsync();
                            break;
                        default:
                            break;
                    }

                    if (vmGroup.Exception == null)
                    {
                        TNS.ShowSuccess("Successfully saved group");
                    } 
                    else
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

        private async Task ClickPay()
        {
            if (await IsAlreadyJoined(vmGroupJoinToTournament.Model))
            {
                WarningMessage = $"The tournament/game mode is already joined.";
                TNS.ShowError(WarningMessage);
                Logger.LogError("Error: {ErrorMessage}", WarningMessage);
                return;
            }

            try
            {
                if (vmGroup.Model.IsPublic is false)
                {
                    if (IsNewTournament())
                    {
                        if (IsSubscriptionFree())
                        {
                            // If we are on Free subscription we have Free, Per Tournament or Unlimited option to chose from
                            await GroupToTournamentMethodAsync();
                        } 
                        else if (
                            // If we are on Unlimited subscription or on per Tournament and fee for selected tournament is paid, we simply join that tournament
                            IsSubscriptionStandard() ||
                            IsOneTimeFeeAndPaid())
                        {
                            await GroupToTournamentJoinMethodAsync();
                        }
                        else
                        {
                            // If we are on per Tournament subscription but selected tournament is not paid for we have 2 options
                            // pay Per tournament or Unlimited
                            await GroupToTournamentMethodAsync();
                        }
                    }
                    else
                    {
                        await GroupToTournamentJoinMethodAsync();
                    }
                }
                else
                {
                    await GroupToTournamentJoinMethodAsync();
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error saving Group or GroupToTournament.");
                WarningMessage = "An error occurred while saving. Please try again.";
                TNS.ShowError(WarningMessage);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private async Task GroupToTournamentMethodAsync()
        {
            switch (SelectedPricing)
            {
                case Constants.StripeExtensions.Type.Free:
                    // standard → tournament‐level checkout
                    await GroupToTournamentJoinMethodAsync();
                    break;
                case Constants.StripeExtensions.Type.PerTournamentPerGameTypeFee:
                    // PerTournamentPerGameTypeFee: DO NOT save before payment - navigate with Base64URL encoded data
                    // GroupToTournament will be created in webhook AFTER payment is confirmed
                    {
                        var model = vmGroupJoinToTournament.Model;

                        // Get unpaid GTTs from CSLA business object (already fetched via DataPortal)
                        var unpaidPairs = vmGroup.Model.UnpaidGroupToTournaments
                            .Select(gtt => new UnpaidTournamentGameType
                            {
                                TournamentKey = gtt.TournamentKey,
                                GameTypeKey = gtt.GameTypeKey,
                                MaxEntriesPerPlayer = gtt.MaxEntriesPerPlayer,
                                ExistingGTTKey = gtt.ExistingGTTKey
                            }).ToList();

                        // Add the NEW tournament being joined (no GTT yet)
                        unpaidPairs.Add(new UnpaidTournamentGameType
                        {
                            TournamentKey = model.TTournamentKey,
                            GameTypeKey = model.TGameTypeKey,
                            MaxEntriesPerPlayer = model.MaxEntriesPerPlayer,
                            ExistingGTTKey = null  // Will be created in webhook
                        });
                        
                        var paymentData = new PaymentSessionData
                        {
                            Type = PaymentDataType.TournamentPerGameType,
                            Operation = Constants.StripeExtensions.GroupOperations.Edit,
                            GroupKey = GroupKey,
                            TournamentId = model.TTournamentKey,
                            GameTypeKey = model.TGameTypeKey,
                            MaxEntriesPerPlayer = model.MaxEntriesPerPlayer,
                            UnpaidPairs = unpaidPairs
                        };
                        var token = PaymentTokenHelper.Encode(paymentData);
                        NavigationManagerInstance.NavigateTo($"/customer/stripePayment/PerTournamentPerGameType?d={token}");
                    }
                    break;

                case Constants.StripeExtensions.Type.Unlimited:
                    // Unlimited upgrade: DO NOT save before payment - pass tournament data via Base64URL token
                    // GroupToTournament will be created in webhook AFTER payment is confirmed
                    {
                        var model = vmGroupJoinToTournament.Model;
                        var paymentData = new PaymentSessionData
                        {
                            Type = PaymentDataType.Subscription,
                            Operation = Constants.StripeExtensions.GroupOperations.Edit,
                            GroupKey = GroupKey,
                            TournamentId = model.TTournamentKey,
                            GameTypeKey = model.TGameTypeKey,
                            MaxEntriesPerPlayer = model.MaxEntriesPerPlayer
                        };
                        var token = PaymentTokenHelper.Encode(paymentData);
                        NavigationManagerInstance.NavigateTo($"/customer/stripePayment/Subscription?d={token}");
                    }
                    break;
            }
        }


        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private bool ClickPayDisabled()
        {
            Console.WriteLine($"----- _validSelection: {_validSelection}, vmGroupJoinToTournament.Model.IsSavable: {vmGroupJoinToTournament.Model.IsSavable}");
            var isDisabled = !(_validSelection && vmGroupJoinToTournament.Model.IsSavable);
            return isDisabled;
        }


        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private string GetPayButtonName()
        {
            var returnValue = "Join";

            if (IsSubscriptionFree())
            {
                switch (SelectedPricing)
                {
                    case Constants.StripeExtensions.Type.Free:
                        returnValue = "Join";
                        break;
                    case Constants.StripeExtensions.Type.Unlimited:
                    case Constants.StripeExtensions.Type.PerTournamentPerGameTypeFee:
                        returnValue = "Pay";
                        break;
                }
            }

            if (IsOneTimeFee())
            {
                if (IsTournamentOneTimeFeePaid())
                {
                    returnValue = "Join";
                }
                else
                {
                    returnValue = "Pay";
                }
            }

            if (GroupHasNoTournaments() && vmGroup.Model.NumberOfMembers > GroupMaxFreeMembers)
            {
                returnValue = "Pay";
            }

            if (IsSubscriptionStandard())
            {
                returnValue = "Join";
            }

            return returnValue;
        }


        /// <summary>
        /// Returns true if the group is a private group with free subscription.
        /// </summary>
        /// <returns></returns>
        private bool IsSubscriptionFree()
        {
            return vmGroup.Model.AllActiveTournamentsPaid is false &&
                   vmGroup.Model is
                   {
                       IsSubscriptionActive: false
                   } &&
                   vmGroup.Model.NumberOfMembers <= GroupMaxFreeMembers;
        }

        /// <summary>
        /// Legacy method - checks if ANY one-time fee is paid (either per-tournament or per-game-type).
        /// </summary>
        /// <returns></returns>
        private bool IsOneTimeFeePaid()
        {
            return IsPerGameTypeFeePaid();
        }

        /// <summary>
        /// Checks if group uses PerTournamentPerGameTypeFee model (pays separately for each game type).
        /// NEW STYLE: PaymentRecords have TGroupToTournamentKey set (links to specific GTT).
        /// </summary>
        private bool IsPerGameTypeFeePaid()
        {
            // Filter payment records that are NEW STYLE (TGroupToTournamentKey is NOT NULL)
            var paidGroupToTournamentKeys = vmPaymentRecordList.Model
                .Where(pr => pr.TGroupToTournamentKey.HasValue &&
                             pr.PaymentType == PaymentType.OneTimeFee)
                .Select(pr => pr.TGroupToTournamentKey!.Value)
                .Distinct()
                .ToList();

            if (paidGroupToTournamentKeys.Count == 0)
                return false;

            // Check if ALL active GTT records are paid
            var allGameTypesPaid = vmActiveTournamentListForGroup.Model
                .All(gtt => gtt.Key.HasValue && paidGroupToTournamentKeys.Contains(gtt.Key.Value));

            return allGameTypesPaid &&
                   vmGroup.Model is { IsSubscriptionActive: false };
        }

        /// <summary>
        /// Checks if the specific Tournament+GameType combination is paid for PerTournamentPerGameTypeFee model.
        /// </summary>
        private bool IsTournamentGameTypePaid(Guid tournamentKey, Guid gameTypeKey)
        {
            Logger.LogInformation("IsTournamentGameTypePaid: Checking Tournament={TournamentKey}, GameType={GameTypeKey}",
                tournamentKey, gameTypeKey);

            // Find existing TGroupToTournament record for this tournament+gameType combination
            var existingGTT = vmGroupToTournamentListForGroup.Model
                .FirstOrDefault(gtt => gtt.TTournamentKey == tournamentKey && gtt.TGameTypeKey == gameTypeKey);

            if (existingGTT?.Key == null)
            {
                Logger.LogInformation("IsTournamentGameTypePaid: No GTT record found - NOT paid");
                return false;
            }

            // Check if there's a payment record for this specific GTT
            bool isPaid = vmPaymentRecordList.Model
                .Any(pr => pr.TGroupToTournamentKey.HasValue &&
                           pr.TGroupToTournamentKey.Value == existingGTT.Key.Value &&
                           pr.PaymentType == PaymentType.OneTimeFee);

            Logger.LogInformation("IsTournamentGameTypePaid: GTT Key={GTTKey}, IsPaid={IsPaid}",
                existingGTT.Key, isPaid);

            return isPaid;
        }

        /// <summary>
        /// Returns true if selected tournament+gameType combination requires payment.
        /// </summary>
        /// <returns></returns>
        private bool IsNewTournament()
        {
            Guid? tournamentKey = vmGroupJoinToTournament.Model?.TTournamentKey;
            Guid gameTypeKey = vmGroupJoinToTournament.Model?.TGameTypeKey ?? Guid.Empty;

            Logger.LogInformation("IsNewTournament: Checking Tournament={TournamentKey}, GameType={GameTypeKey}",
                tournamentKey, gameTypeKey);

            if (!tournamentKey.HasValue || tournamentKey.Value == Guid.Empty || gameTypeKey == Guid.Empty)
            {
                Logger.LogInformation("IsNewTournament: Invalid keys - returning false");
                return false;
            }

            // PerTournamentPerGameTypeFee: Check specific Tournament+GameType combination
            var isNotPaid = !IsTournamentGameTypePaid(tournamentKey.Value, gameTypeKey);
            Logger.LogInformation("IsNewTournament: PerTournamentPerGameTypeFee - IsNotPaid={IsNotPaid}", isNotPaid);
            return isNotPaid;
        }

        /// <summary>
        /// Returns true if the group is a private group with an active subscription.
        /// </summary>
        /// <returns></returns>
        private bool IsSubscriptionStandard()
        {
            return vmGroup.Model is { IsSubscriptionActive: true } &&
                   _validToDays >= 0;
        }

        /// <summary>
        /// Returns true if fee for selected tournament is paid
        /// </summary>
        /// <returns></returns>
        private bool IsTournamentOneTimeFeePaid()
        {
            Guid? tournamentKey = vmGroupJoinToTournament.Model?.TTournamentKey;

            return tournamentKey.HasValue &&
                   tournamentKey.Value != Guid.Empty &&
                   _paidTournamentList.Count > 0 &&
                   _paidTournamentList.Contains(tournamentKey.Value);
        }

        /// <summary>
        ///
        /// </summary>
        /// <returns></returns>
        private bool IsOneTimeFee()
        {
            bool hasOneTimeFeeTournaments = _paidTournamentList is { Count: > 0 };
            return hasOneTimeFeeTournaments && vmGroup.Model is { IsSubscriptionActive: false };
        }

        /// <summary>
        /// Returns true if group uses OneTimeFee payment AND the current tournament+gameType is paid.
        /// Respects payment model: PerTournamentFee (tournament-level) vs PerTournamentPerGameTypeFee (game-type-level).
        /// </summary>
        private bool IsOneTimeFeeAndPaid()
        {
            if (!IsOneTimeFee())
                return false;

            Guid? tournamentKey = vmGroupJoinToTournament.Model?.TTournamentKey;
            Guid gameTypeKey = vmGroupJoinToTournament.Model?.TGameTypeKey ?? Guid.Empty;

            if (!tournamentKey.HasValue || tournamentKey.Value == Guid.Empty || gameTypeKey == Guid.Empty)
                return false;

            // PerTournamentPerGameTypeFee: Check specific tournament+gameType combination
            bool isPaid = IsTournamentGameTypePaid(tournamentKey.Value, gameTypeKey);
            Logger.LogInformation("IsOneTimeFeeAndPaid: PerTournamentPerGameTypeFee - IsPaid={IsPaid}", isPaid);
            return isPaid;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private async Task GroupToTournamentJoinMethodAsync()
        {
            WarningMessage = string.Empty;
            await vmGroupJoinToTournament.SaveAsync();

            if (vmGroupJoinToTournament.Exception is null)
            {
                var groupToTournamentKey = vmGroupJoinToTournament.Model.Key;
                Logger.LogInformation("GroupToTournament saved successfully.");

                NavigationManagerInstance
                    .NavigateTo(
                        NavigationManagerInstance
                            .GetUriWithQueryParameters(
                                $"/customer/grouptournamentedit/{groupToTournamentKey}",
                                new Dictionary<string, object?>
                                {
                                    ["success"] = true
                                }));
            }
            else
            {
                Logger.LogError(vmGroupJoinToTournament.Exception, "Failed to save GroupToTournament.");
                TNS.ShowError(
                    $"Failed to save GroupToTournament.{vmGroupJoinToTournament.ViewModelErrorText}");
            }
        }

        /// <summary>
        /// Lookup PaymentRecord by Stripe session ID (exact match)
        /// Used for post-checkout redirect to find the created group
        /// </summary>
        /// <param name="sessionId">The Stripe checkout session ID</param>
        /// <returns>PaymentRecord if found, null otherwise</returns>
        private async Task<PaymentRecord?> LookupPaymentRecordBySessionId(string sessionId)
        {
            var query = new PaymentRecordListQueryPageObject
            {
                Skip = 0,
                Take = 1,
                StripeIdSearchTerm = sessionId
            };

            var jsonData = JsonConvert.SerializeObject(query);
            await vmPaymentRecordList.RefreshAsync(() => paymentRecordListPortal.FetchAsync(jsonData, ""));

            return vmPaymentRecordList.Model?.FirstOrDefault();
        }

        /// <summary>
        /// Navigate to subscription payment page with Base64URL token
        /// Used when subscription has expired
        /// </summary>
        private void NavigateToSubscriptionPayment()
        {
            var paymentData = new PaymentSessionData
            {
                Type = PaymentDataType.Subscription,
                Operation = Constants.StripeExtensions.GroupOperations.Edit,
                GroupKey = GroupKey
            };
            var token = PaymentTokenHelper.Encode(paymentData);
            NavigationManagerInstance.NavigateTo($"/customer/stripePayment/Subscription?d={token}");
        }
    }
}
