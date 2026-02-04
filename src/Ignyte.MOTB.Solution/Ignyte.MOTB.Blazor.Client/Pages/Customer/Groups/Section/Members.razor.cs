using Ignyte.MOTB.Blazor.Client.Components;
using Ignyte.MOTB.BusinessLayer.GroupUserInvites;
using Ignyte.MOTB.DataAccess.GroupUserInvites.Query;
using Ignyte.MOTB.DataAccess.PaymentRecords;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.QuickGrid;
using Microsoft.AspNetCore.Components.Web;

using Newtonsoft.Json;

using System.Net.Http.Json;
using System.Security.Claims;
using Ignyte.MOTB.DataAccess.Groups.Query;
using Microsoft.Extensions.Localization;
using Ignyte.MOTB.Blazor.Client.Resources;

namespace Ignyte.MOTB.Blazor.Client.Pages.Customer.Groups.Section
{
    public partial class Members : CustomComponentBase
    {
        [Parameter]
        public Guid? GroupKey { get; set; }
        [Parameter] public int GroupMembersCount { get; set; }

        private AuthenticationState _authState = null!;

        // Paging
        readonly PaginationState _pagination = new() { ItemsPerPage = 10 };
        private QuickGrid<GroupUserInvite> _groupUserInviteListGrid = new();
        private GridItemsProvider<GroupUserInvite>? _groupUserInviteListProvider;
        private GridItemsProviderResult<GroupUserInvite> _groupUserInviteListResult;

        private string _renderMode = "unknown";

        private bool _isButtonEnabled = false;
        private bool _isLoading = false;
        private bool _isModalLoading = true;
        private int _totalCount = 0;
        private bool _isLeader = false;
        private string SelectedPricing { get; set; } = Constants.StripeExtensions.Type.None;
        private bool _validSelection;
        private string WarningMessage { get; set; } = "";

        private bool IsInteractive { get; set; }
        private HttpClient Http { get; set; }
        private PricingOptionsCreateEditComponent? PricingRef { get; set; }

        private List<Guid> _paidTournamentList = [];

        public Members()
        {
            this.Http = new HttpClient();
        }

        private IEnumerable<string> GetRoles()
        {
            return _authState.User.FindAll(ClaimTypes.Role).Select(c => c.Value);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override async Task OnInitializedAsync()
        {
            try
            {
                await base.OnInitializedAsync();
                await StateManagerInstance.InitializeAsync();
                _pagination.TotalItemCountChanged += (sender, eventArgs) => StateHasChanged();

                var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
                _renderMode = localRenderMode.ToString();

                if (localRenderMode is RenderModes.WasmInteractive or RenderModes.ServerInteractive)
                {
                    IsInteractive = true;

                    await vmGroup.RefreshAsync(() => groupPortal.FetchAsync(GroupKey));

                    var mainGroupUserInviteListQueryPageObject = new GroupUserInviteListQueryPageObject
                    {
                        SortBy = "InvitationDate",
                        SortDirection = SortDirection.Descending
                    };
                    var mainJsonData = JsonConvert.SerializeObject(mainGroupUserInviteListQueryPageObject);

                    await vmGroupUserInviteList.RefreshAsync(() =>
                        groupUserInviteListPortal.FetchAsync(mainJsonData, ""));

                    await vmPaymentRecordListForGroup.RefreshAsync(() =>
                        paymentRecordListForGroupPortal.FetchAsync(GroupKey));

                    await vmUserList.RefreshAsync(() => userListPortal.FetchAsync(GroupKey));

                    await vmGroupPrivate.RefreshAsync(() => groupPrivateEditPortal.CreateAsync());
                    await vmGroupJoinToTournament.RefreshAsync(() => groupJoinToTournamentPortal.CreateAsync());

                    vmGroupPrivate.ModelPropertyChanged += async (s, e) =>
                    {
                        await InvokeAsync(StateHasChanged);
                    };

                    vmGroupJoinToTournament.ModelPropertyChanged += async (s, e) =>
                    {
                        await InvokeAsync(StateHasChanged);
                    };

                    vmGroupPrivate.Model.Name = vmGroup.Model.Name;
                    vmGroupPrivate.Model.ShortName = vmGroup.Model.ShortName;

                    vmGroupJoinToTournament.Model.Name = vmGroup.Model.Name;
                    vmGroupJoinToTournament.Model.EntryPaymentMethod = "stripe";
                    vmGroupJoinToTournament.Model.TGroupKey = GroupKey ?? Guid.Empty;

                    _paidTournamentList = vmPaymentRecordListForGroup.Model
                        .Where(pr => pr.TTournamentKey.HasValue && pr.PaymentType == PaymentType.OneTimeFee)
                        .Select(pr => pr.TTournamentKey!.Value).Distinct().ToList();

                    if (vmGroup.Model.LeaderTIdentityUserId.Equals(await GetUserId()))
                    {
                        _isLeader = true;
                    }

                    DefineItemsProviderLambda();
                }
            }

            catch (Exception ex)
            {
                Logger.LogError(ex, "Initialization failed.");
                // Optionally log the error
            }
        }

        /// <summary>
        /// 
        /// </summary>
        private void DefineItemsProviderLambda()
        {
            _groupUserInviteListProvider = async req =>
            {
                try
                {
                    var groupUserInviteListQueryPageObject = new GroupUserInviteListQueryPageObject()
                    {
                        Skip = req.StartIndex,
                        Take = req.Count,
                        SortBy = req.GetSortByProperties().FirstOrDefault().PropertyName ?? "InvitationDate",
                        SortDirection = req.GetSortByProperties().FirstOrDefault().PropertyName == null ? SortDirection.Descending : req.GetSortByProperties().FirstOrDefault().Direction,
                        GroupSearchTerm = GroupKey ?? Guid.Empty
                    };

                    var jsonData = JsonConvert.SerializeObject(groupUserInviteListQueryPageObject);
                    await vmGroupUserInviteList.RefreshAsync(() => groupUserInviteListPortal.FetchAsync(jsonData, ""));
                    _totalCount = (await readOnlyGroupUserInviteListTotalCount.FetchAsync(jsonData)).TotalCount;

                    if (vmGroupUserInviteList.Model != null)
                    {
                        _groupUserInviteListResult = GridItemsProviderResult.From(
                            items: vmGroupUserInviteList.Model.ToList(),
                            totalItemCount: _totalCount);
                    }
                    else
                    {
                        _groupUserInviteListResult = GridItemsProviderResult.From(
                            items: (List<GroupUserInvite>)[],
                            totalItemCount: 0);
                    }

                    StateHasChanged();
                    return _groupUserInviteListResult;
                }
                catch (Exception ex)
                {
                    Logger.LogError(ex, "Data fetch failed.");
                    TNS.ShowError(Localizer["Error_DataFetchFailed"]);
                    // Optionally log the error

                    _groupUserInviteListResult = GridItemsProviderResult.From<GroupUserInvite>(
                        items: (List<GroupUserInvite>)[],
                        totalItemCount: 0);
                    StateHasChanged();

                    return _groupUserInviteListResult;
                }
            };
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="arg"></param>
        /// <returns></returns>
        private async Task PrepareMember(MouseEventArgs arg)
        {
            _isModalLoading = true;
            await vmGroupUserInvite.RefreshAsync(() => groupUserInvitePortal.CreateAsync());
            vmGroupUserInvite.Model.TGroupKey = GroupKey ?? Guid.Empty;
            if (vmGroupUserInvite.Model.TGroupKey.Equals(Guid.Empty))
            {
                Logger.LogError("Group does not exist");
                TNS.ShowError(Localizer["Error_GroupDoesNotExist"]);
                return;
            }
            _isModalLoading = false;
            await InvokeAsync(StateHasChanged);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private async Task SendInvite()
        {
            _isLoading = true;
            try
            {
                await vmGroupUserInvite.SaveAsync();


                if (vmGroupUserInvite.Exception == null)
                {
                    Logger.LogInformation("GroupToTournament saved successfully.");


                    await InvokeAsync(async () =>
                    {
                        var inviteEmail = vmGroupUserInvite.Model.Email;
                        var groupName = vmGroup.Model != null ? vmGroup.Model.Name : string.Empty;

                        // Check if user exists to determine the callback URL
                        var userExistsResponse = await Http.GetAsync($"{NavigationManagerInstance.BaseUri}api/Account/exists?email={Uri.EscapeDataString(inviteEmail)}");
                        var userExists = false;
                        if (userExistsResponse.IsSuccessStatusCode)
                        {
                            var result = await userExistsResponse.Content.ReadFromJsonAsync<UserExistsResponse>();
                            userExists = result?.Exists ?? false;
                        }

                        // Generate invite URL based on whether user exists
                        // Existing users go to the standard group join flow
                        // New users go to signup with pre-filled email
                        var callbackUrl = userExists
                            ? $"{NavigationManagerInstance.BaseUri}customer/groups?joinGroupId={GroupKey}"
                            : $"{NavigationManagerInstance.BaseUri}signup?joinGroupId={GroupKey}&email={Uri.EscapeDataString(inviteEmail)}";

                        var request = new
                        {
                            Email = inviteEmail,
                            Subject = Localizer["Email_Subject_JoinGroup"].Value,
                            EmailData = new EmailData()
                            {
                                ReturnURL = callbackUrl,
                                IconURL = $"{NavigationManagerInstance.BaseUri}assets/{EnvironmentPath}images/logo.png",
                                GroupName = groupName,
                                InvitingEmail = await GetUserEmail()
                            }
                        };

                        // Send email
                        var response = await Http.PostAsJsonAsync($"{NavigationManagerInstance.BaseUri}api/Account/invite", request);
                        if (response.IsSuccessStatusCode)
                        {
                            TNS.ShowSuccess(string.Format(Localizer["Success_InvitationSent"], vmGroupUserInvite.Model.Email));
                            await _groupUserInviteListGrid.RefreshDataAsync();
                            StateHasChanged();
                        }
                        else
                        {
                            // Handle failure (e.g., show an error message)
                            var error = await response.Content.ReadAsStringAsync();
                            throw new ApplicationException($"Error sending invite: {error}");
                        }

                    });
                }
                else
                {
                    Logger.LogError("Unable to send invitation: {ErrorText}", vmGroupUserInvite.ViewModelErrorText);
                    TNS.ShowError(string.Format(Localizer["Error_UnableToSendInvitation"], vmGroupUserInvite.ViewModelErrorText));
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error sending invite to {TargetEmail} with {ErrorObject}.", vmGroupUserInvite.Model.Email, ex);
                await InvokeAsync(() =>
                {
                    TNS.ShowError(string.Format(Localizer["Error_UnableToSendInvitationToEmail"], vmGroupUserInvite.Model.Email, ex.Message));
                });
            }
            finally
            {
                _isLoading = false;
                StateHasChanged();
            }
        }

        private class UserExistsResponse
        {
            public bool Exists { get; set; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="entryEmail"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        private async Task ReSendInvite(string entryEmail)
        {
            _isLoading = true;
            try
            {
                await vmGroupUserInvite.RefreshAsync(() => groupUserInvitePortal.CreateAsync());
                vmGroupUserInvite.Model.TGroupKey = GroupKey ?? Guid.Empty;
                if (vmGroupUserInvite.Model.TGroupKey.Equals(Guid.Empty))
                {
                    Logger.LogError("Group does not exist");
                    TNS.ShowError(Localizer["Error_GroupDoesNotExist"]);
                    return;
                }
                vmGroupUserInvite.Model.Email = entryEmail;

                await vmGroupUserInvite.SaveAsync();


                if (vmGroupUserInvite.Exception == null)
                {
                    Logger.LogInformation("GroupUserInvite saved successfully.");


                    await InvokeAsync(async () =>
                    {
                        var inviteEmail = vmGroupUserInvite.Model.Email;
                        var groupName = vmGroup.Model != null ? vmGroup.Model.Name : string.Empty;

                        // Check if user exists to determine the callback URL
                        var userExistsResponse = await Http.GetAsync($"{NavigationManagerInstance.BaseUri}api/Account/exists?email={Uri.EscapeDataString(inviteEmail)}");
                        var userExists = false;
                        if (userExistsResponse.IsSuccessStatusCode)
                        {
                            var result = await userExistsResponse.Content.ReadFromJsonAsync<UserExistsResponse>();
                            userExists = result?.Exists ?? false;
                        }

                        // Generate invite URL based on whether user exists
                        var callbackUrl = userExists
                            ? $"{NavigationManagerInstance.BaseUri}customer/groups?joinGroupId={GroupKey}"
                            : $"{NavigationManagerInstance.BaseUri}signup?joinGroupId={GroupKey}&email={Uri.EscapeDataString(inviteEmail)}";

                        var request = new
                        {
                            Email = inviteEmail,
                            Subject = Localizer["Email_Subject_JoinGroup"].Value,
                            EmailData = new EmailData()
                            {
                                ReturnURL = callbackUrl,
                                IconURL = $"{NavigationManagerInstance.BaseUri}assets/{EnvironmentPath}images/logo.png",
                                GroupName = groupName,
                                InvitingEmail = await GetUserEmail()
                            }
                        };

                        // Send email
                        var response = await Http.PostAsJsonAsync($"{NavigationManagerInstance.BaseUri}api/Account/invite", request);
                        if (response.IsSuccessStatusCode)
                        {
                            TNS.ShowSuccess(string.Format(Localizer["Success_InvitationResent"], vmGroupUserInvite.Model.Email));
                            await _groupUserInviteListGrid.RefreshDataAsync();
                            StateHasChanged();
                        }
                        else
                        {
                            // Handle failure (e.g., show an error message)
                            var error = await response.Content.ReadAsStringAsync();
                            throw new ApplicationException($"Error sending invite: {error}");
                        }
                    });
                }
                else
                {
                    Logger.LogError("Unable to send invitation: {ErrorText}", vmGroupUserInvite.ViewModelErrorText);
                    TNS.ShowError(string.Format(Localizer["Error_UnableToSendInvitation"], vmGroupUserInvite.ViewModelErrorText));
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error sending invite to {TargetEmail} with {ErrorObject}.", vmGroupUserInvite.Model.Email, ex);
                await InvokeAsync(() =>
                {
                    TNS.ShowError(string.Format(Localizer["Error_UnableToSendInvitationToEmail"], vmGroupUserInvite.Model.Email, ex.Message));
                });
            }
            finally
            {
                _isLoading = false;
                StateHasChanged();
            }
        }

        /// <summary>
        /// Business rule for enabling the "Invite" button.
        /// </summary>
        private bool CanInviteNewMembers()
        {
            // 1. Fail-fast if we don't have a group.
            if (vmGroup.Model == null) return false;

            // 1-B. Block if subscription is expired (only applies to subscription-mode groups)
            if (vmGroup.Model.IsSubscriptionExpired)
                return false;

            // 2. Public groups are always allowed (up to the hard cap above).
            if (vmGroup.Model!.IsPublic == true)
                return true;

            // 3. Absolute HARD CAP for private group type.
            if (GroupMembersCount >= GroupMaxStandardSubscriptionMembers)
                return false;

            // 4. -------- Private group branch below --------

            // 4-A. Free tier – owner may add up to MaxFreePlayers without paying.
            try
            {
                if (GroupMembersCount < GroupMaxFreeMembers)
                {
                    return true;
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Failed to get MaxFreePlayers.");
                TNS.ShowError(string.Format(Localizer["Error_FailedToGetMaxFreePlayers"], ex.Message));
            }

            // 4-B. Regular subscription tier (still supported for legacy reasons).
            if (IsSubscriptionStandard())
                return true;

            if (GroupMembersCount >= GroupMaxFreeMembers &&
                GroupMembersCount < GroupMaxStandardSubscriptionMembers &&
                vmGroup.Model!.IsSubscriptionActive is false &&
                vmGroup.Model!.AllActiveTournamentsPaid
                )
            {
                return true;
            }

            // If group did not join any tournaments and did not hit hard limit on member numbers 
            if (vmGroup.Model.NumberOfTournaments < 1 && GroupMembersCount < GroupMaxStandardSubscriptionMembers) return true;

            // 5. Any other scenario fails.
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
            if (validSelectionState && GroupShouldJoinTournament())
            {
                vmGroupJoinToTournament.Model.TTournamentKey = PricingRef?.SelectedTournamentKey ?? Guid.Empty;
                vmGroupJoinToTournament.Model.TGameTypeKey = PricingRef?.SelectedGameTypeKey ?? Guid.Empty;
                vmGroupJoinToTournament.Model.MaxEntriesPerPlayer = PricingRef?.MaxEntriesPerPlayer ?? 1;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private bool ClickSaveDisabled()
        {
            var isDisabled = true;
            if ((SelectedPricing == Constants.StripeExtensions.Type.PerTournamentPerGameTypeFee) && GroupShouldJoinTournament())
            {
                isDisabled = !(_validSelection && vmGroupJoinToTournament.Model.IsSavable);
            }
            else
            {
                isDisabled = !(_validSelection && vmGroupPrivate.Model.IsSavable);
            }

            return isDisabled;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private bool GroupShouldJoinTournament()
        {
            return vmGroup.Model.NumberOfTournaments == 0 || vmGroup.Model.NumberOfActiveTournaments == 0;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private string GetPayButtonName()
        {
            string returnValue;
            if (GroupMembersCount < GroupMaxFreeMembers)
            {
                returnValue = Localizer["Members_OptionalUpgrade"];
            }
            else
            {
                returnValue = Localizer["Button_Pay"];
            }

            return returnValue;
        }

        public Task ClickPay()
        {
            try
            {
                switch (SelectedPricing)
                {
                    case Constants.StripeExtensions.Type.PerTournamentPerGameTypeFee:
                        // PerTournamentPerGameTypeFee: DO NOT save before payment - navigate with Base64URL encoded data
                        // GroupToTournament will be created in webhook AFTER payment is confirmed
                        {
                            var model = vmGroupJoinToTournament.Model;
                            var paymentData = new PaymentSessionData
                            {
                                Type = PaymentDataType.TournamentPerGameType,
                                Operation = Constants.StripeExtensions.GroupOperations.Edit,
                                GroupKey = GroupKey,
                                TournamentId = model.TTournamentKey,
                                GameTypeKey = model.TGameTypeKey,
                                MaxEntriesPerPlayer = model.MaxEntriesPerPlayer
                            };
                            var token = PaymentTokenHelper.Encode(paymentData);
                            NavigationManagerInstance.NavigateTo($"/customer/stripePayment/PerTournamentPerGameType?d={token}");
                        }
                        break;

                    case Constants.StripeExtensions.Type.Unlimited:
                        // standard → subscription checkout with Base64URL token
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
                        break;
                }

                Logger.LogInformation("Subscription successful.");
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error subscribing.");
                TNS.ShowError(Localizer["Error_SubscribingFailed"]);
            }

            return Task.CompletedTask;
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="shortName"></param>
        /// <returns></returns>
        private async Task<bool> CheckIfShortNameExist(string shortName)
        {
            var groupListQueryPageObject = new GroupListQueryPageObject()
            {
                Skip = 0,
                Take = int.MaxValue,
                ShortNameSearchTerm = shortName,
            };

            string jsonData = JsonConvert.SerializeObject(groupListQueryPageObject);
            var totalCount = (await readOnlyGroupListTotalCountPortal.FetchAsync(jsonData)).TotalCount;
            return totalCount > 0;
        }


        /// <summary>
        /// 
        /// </summary>
        private void CheckIfButtonEnabled()
        {
            _isButtonEnabled = string.IsNullOrEmpty(vmGroupUserInvite.GetPropertyInfo(() => vmGroupUserInvite.Model.Email).ErrorText);
        }

        private void UpgradeOptions()
        {
            if (IsSubscriptionFree())
            {
                NavigationManagerInstance
                    .NavigateTo($"/customer/upgradesubscriptionfromfree/{GroupKey}");

            }

            if (IsPerTournament())
            {
                NavigationManagerInstance
                    .NavigateTo($"/customer/upgradepertournament/{GroupKey}");
            }


            Logger.LogInformation("Upgrade subscription to add more members");
        }

        /// <summary>
        /// Returns true when the group qualifies as a free-tier private group.
        /// Public groups are payment free and are excluded.
        /// A group is considered free when it is private, has no paid tournaments,
        /// no active subscription, and the member count is within the free limit.
        /// Used by <see cref="UpgradeOptions"/> to route to the correct upgrade page.
        /// </summary>
        private bool IsSubscriptionFree()
        {
            var hasOneTimeFeeTournaments = _paidTournamentList is { Count: > 0 };
            return hasOneTimeFeeTournaments is false &&
                   vmGroup.Model is
                   {
                       IsPublic: false,
                       IsSubscriptionActive: false
                   } &&
                   vmGroup.Model.NumberOfMembers <= GroupMaxFreeMembers;
        }

        /// <summary>
        /// Returns true if the group is a private group with free subscription.
        /// </summary>
        /// <returns></returns>
        private bool IsPerTournament()
        {
            return vmGroup.Model is { IsSubscriptionActive: false } &&
                   GroupMembersCount > GroupMaxFreeMembers;
        }

        /// <summary>
        /// Returns true if the group is a private group with an active subscription.
        /// </summary>
        /// <returns></returns>
        private bool IsSubscriptionStandard()
        {
            return vmGroup.Model is { IsSubscriptionActive: true } &&
                   GroupMembersCount < GroupMaxStandardSubscriptionMembers;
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
    }
}
