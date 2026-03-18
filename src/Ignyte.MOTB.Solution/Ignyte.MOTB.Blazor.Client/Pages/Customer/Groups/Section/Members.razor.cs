using Ignyte.MOTB.Blazor.Client.Components;
using Ignyte.MOTB.BusinessLayer.GroupUserInvites;
using Ignyte.MOTB.BusinessLayer.GroupToUsers;
using Ignyte.MOTB.BusinessLayer.Users;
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
using System.Text.RegularExpressions;
using Microsoft.JSInterop;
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

        // Bulk invite fields
        private string _bulkEmailInput = string.Empty;
        private string _inviteProgressText = string.Empty;
        private List<string> _invalidEmails = [];
        private static readonly Regex EmailRegex = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);
        private const int MaxBulkEmails = 50;

        // Bulk invite summary stats (updated on input change)
        private int _totalEmailsParsed;
        private int _duplicatesRemoved;
        private int _alreadyInGroupCount;
        private int _newEmailsCount;
        private List<string> _alreadyInGroupEmails = [];
        private string _newEmailsPreview = string.Empty;
        private int _willBeInvitedCount;
        private HashSet<string> _allInviteEmails = new(StringComparer.OrdinalIgnoreCase);

        // Remove member fields
        private User? _memberToRemove;
        private GroupMemberRemovalInfo? _removalInfo;
        private bool _showRemoveModal;

        private bool IsInteractive { get; set; }
        private PricingOptionsCreateEditComponent? PricingRef { get; set; }

        private List<Guid> _paidTournamentList = [];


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

                    // Load ALL invite emails for this group (unpaged) for accurate pre-check
                    var allInvitesQuery = new GroupUserInviteListQueryPageObject
                    {
                        Skip = 0,
                        Take = int.MaxValue,
                        GroupSearchTerm = GroupKey ?? Guid.Empty
                    };
                    var allInvitesJson = JsonConvert.SerializeObject(allInvitesQuery);
                    var allInvites = await groupUserInviteListPortal.FetchAsync(allInvitesJson, "");
                    _allInviteEmails = new HashSet<string>(
                        allInvites.Select(i => i.Email),
                        StringComparer.OrdinalIgnoreCase);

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
        /// Parses a bulk email input string into valid and invalid email lists.
        /// </summary>
        private (List<string> valid, List<string> invalid, int duplicatesRemoved) ParseEmails(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return ([], [], 0);

            var tokens = input.Split([',', ';', '\n', '\r'], StringSplitOptions.RemoveEmptyEntries)
                .Select(t => t.Trim())
                .Where(t => !string.IsNullOrEmpty(t))
                .ToList();

            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var valid = new List<string>();
            var invalid = new List<string>();
            var duplicatesRemoved = 0;

            foreach (var token in tokens)
            {
                if (!seen.Add(token))
                {
                    duplicatesRemoved++;
                    continue;
                }

                if (EmailRegex.IsMatch(token))
                    valid.Add(token);
                else
                    invalid.Add(token);
            }

            return (valid, invalid, duplicatesRemoved);
        }

        /// <summary>
        /// Sends the invite email for a single email address (account check + email send).
        /// </summary>
        private async Task SendInviteEmailAsync(string email)
        {
            var groupName = vmGroup.Model != null ? vmGroup.Model.Name : string.Empty;

            // Check if user exists to determine the callback URL
            var userExistsResponse = await Http.GetAsync($"{NavigationManagerInstance.BaseUri}api/Account/exists?email={Uri.EscapeDataString(email)}");
            var userExists = false;
            if (userExistsResponse.IsSuccessStatusCode)
            {
                var result = await userExistsResponse.Content.ReadFromJsonAsync<UserExistsResponse>();
                userExists = result?.Exists ?? false;
            }

            var callbackUrl = userExists
                ? $"{NavigationManagerInstance.BaseUri}customer/groups?joinGroupId={GroupKey}"
                : $"{NavigationManagerInstance.BaseUri}signup?joinGroupId={GroupKey}&email={Uri.EscapeDataString(email)}";

            var request = new
            {
                Email = email,
                Subject = Localizer["Email_Subject_JoinGroup"].Value,
                EmailData = new EmailData()
                {
                    ReturnURL = callbackUrl,
                    IconURL = $"{NavigationManagerInstance.BaseUri}assets/{EnvironmentPath}images/logo.png",
                    GroupName = groupName,
                    InvitingEmail = await GetUserEmail()
                }
            };

            var response = await Http.PostAsJsonAsync($"{NavigationManagerInstance.BaseUri}api/Account/invite", request);
            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new ApplicationException($"Error sending invite: {error}");
            }
        }

        /// <summary>
        /// Sends bulk invitations to multiple email addresses.
        /// </summary>
        private async Task SendBulkInvite()
        {
            var (validEmails, invalidEmails, duplicatesRemoved) = ParseEmails(_bulkEmailInput);
            _invalidEmails = invalidEmails;

            if (validEmails.Count == 0)
            {
                TNS.ShowWarning(Localizer["Members_NoValidEmails"]);
                return;
            }

            if (validEmails.Count > MaxBulkEmails)
            {
                validEmails = validEmails.Take(MaxBulkEmails).ToList();
                TNS.ShowWarning(string.Format(Localizer["Members_BulkEmailLimitExceeded"], MaxBulkEmails));
            }

            // Pre-check: filter out emails that are already members or have pending invites.
            var existingMemberEmails = new HashSet<string>(
                vmUserList.Model?.Select(u => u.Email) ?? [],
                StringComparer.OrdinalIgnoreCase);
            var existingInviteEmails = _allInviteEmails;

            var alreadyMemberList = validEmails.Where(e => existingMemberEmails.Contains(e) || existingInviteEmails.Contains(e)).ToList();
            validEmails = validEmails.Where(e => !existingMemberEmails.Contains(e) && !existingInviteEmails.Contains(e)).ToList();

            if (validEmails.Count == 0)
            {
                if (alreadyMemberList.Count > 0)
                    TNS.ShowWarning(string.Format(Localizer["Members_InviteResultAlreadyMember"], string.Join(", ", alreadyMemberList)));
                else
                    TNS.ShowWarning(Localizer["Members_NoValidEmails"]);
                return;
            }

            // Check member limit for both free and standard tiers (public groups have no limit)
            if (vmGroup.Model.IsPublic != true)
            {
                var effectiveCap = IsSubscriptionStandard()
                    ? GroupMaxStandardSubscriptionMembers
                    : GroupMaxFreeMembers;
                var remaining = Math.Max(0, effectiveCap - GroupMembersCount - _allInviteEmails.Count);

                if (remaining == 0)
                {
                    TNS.ShowWarning(string.Format(Localizer["Members_MemberLimitExceeded"], 0));
                    return;
                }

                if (validEmails.Count > remaining)
                {
                    validEmails = validEmails.Take(remaining).ToList();
                    TNS.ShowWarning(string.Format(Localizer["Members_MemberLimitExceeded"], remaining));
                }
            }

            _isLoading = true;
            StateHasChanged();

            var successList = new List<string>();
            var failedList = new List<string>();
            var emailFailedList = new List<string>();

            try
            {
                for (var i = 0; i < validEmails.Count; i++)
                {
                    var email = validEmails[i];
                    _inviteProgressText = string.Format(Localizer["Members_InviteProgress"], i + 1, validEmails.Count);
                    StateHasChanged();

                    try
                    {
                        // Create fresh CSLA object for each email
                        await vmGroupUserInvite.RefreshAsync(() => groupUserInvitePortal.CreateAsync());
                        vmGroupUserInvite.Model.TGroupKey = GroupKey ?? Guid.Empty;
                        vmGroupUserInvite.Model.Email = email;

                        await vmGroupUserInvite.SaveAsync();

                        if (vmGroupUserInvite.Exception == null)
                        {
                            try
                            {
                                await SendInviteEmailAsync(email);
                                successList.Add(email);
                            }
                            catch (Exception emailEx)
                            {
                                Logger.LogWarning(emailEx, "Invite created but email send failed for {Email}.", email);
                                emailFailedList.Add(email);
                            }
                        }
                        else
                        {
                            Logger.LogError("Invite save failed for {Email}: {Error}", email, vmGroupUserInvite.ViewModelErrorText);
                            failedList.Add(email);
                        }
                    }
                    catch (Exception ex)
                    {
                        Logger.LogError(ex, "Error processing invite for {Email}.", email);
                        failedList.Add(email);
                    }
                }

                // Show summary results
                if (successList.Count > 0)
                    TNS.ShowSuccess(string.Format(Localizer["Members_InviteResultSuccess"], successList.Count));
                if (emailFailedList.Count > 0)
                    TNS.ShowWarning(string.Format(Localizer["Members_InviteResultEmailFailed"], string.Join(", ", emailFailedList)));
                if (alreadyMemberList.Count > 0)
                    TNS.ShowWarning(string.Format(Localizer["Members_InviteResultAlreadyMember"], string.Join(", ", alreadyMemberList)));
                if (failedList.Count > 0)
                    TNS.ShowError(string.Format(Localizer["Members_InviteResultFailed"], string.Join(", ", failedList)));
                if (duplicatesRemoved > 0)
                    TNS.ShowInfo(string.Format(Localizer["Members_DuplicateEmailsRemoved"], duplicatesRemoved));

                if (successList.Count > 0 || emailFailedList.Count > 0)
                {
                    // Update the full invite list so next pre-check is accurate
                    foreach (var email in successList.Concat(emailFailedList))
                        _allInviteEmails.Add(email);

                    _bulkEmailInput = string.Empty;
                    _invalidEmails = [];
                    await _groupUserInviteListGrid.RefreshDataAsync();
                    await JS.InvokeVoidAsync("hideBootstrapModal", "callMemberWithEmailModal");
                }
            }
            finally
            {
                _isLoading = false;
                _inviteProgressText = string.Empty;
                StateHasChanged();
            }
        }

        private class UserExistsResponse
        {
            public bool Exists { get; set; }
        }

        /// <summary>
        /// Re-sends an invitation to an existing pending invite email.
        /// </summary>
        private async Task ReSendInvite(string entryEmail)
        {
            _isLoading = true;
            StateHasChanged();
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
                    await SendInviteEmailAsync(entryEmail);
                    TNS.ShowSuccess(string.Format(Localizer["Success_InvitationResent"], entryEmail));
                    await _groupUserInviteListGrid.RefreshDataAsync();
                    StateHasChanged();
                }
                else
                {
                    Logger.LogError("Unable to send invitation: {ErrorText}", vmGroupUserInvite.ViewModelErrorText);
                    TNS.ShowError(string.Format(Localizer["Error_UnableToSendInvitation"], vmGroupUserInvite.ViewModelErrorText));
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error sending invite to {TargetEmail} with {ErrorObject}.", entryEmail, ex);
                await InvokeAsync(() =>
                {
                    TNS.ShowError(string.Format(Localizer["Error_UnableToSendInvitationToEmail"], entryEmail, ex.Message));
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
        /// Checks if the bulk invite button should be enabled based on parsed email input.
        /// </summary>
        private void CheckIfButtonEnabled()
        {
            var (valid, invalid, duplicatesRemoved) = ParseEmails(_bulkEmailInput);
            _invalidEmails = invalid;
            _duplicatesRemoved = duplicatesRemoved;
            _totalEmailsParsed = valid.Count + invalid.Count + duplicatesRemoved;

            // Check which valid emails are already in the group
            var existingMemberEmails = new HashSet<string>(
                vmUserList.Model?.Select(u => u.Email) ?? [],
                StringComparer.OrdinalIgnoreCase);
            var existingInviteEmails = _allInviteEmails;

            _alreadyInGroupEmails = valid.Where(e => existingMemberEmails.Contains(e) || existingInviteEmails.Contains(e)).ToList();
            _alreadyInGroupCount = _alreadyInGroupEmails.Count;
            var newEmails = valid.Where(e => !existingMemberEmails.Contains(e) && !existingInviteEmails.Contains(e)).ToList();
            _newEmailsCount = newEmails.Count;
            _newEmailsPreview = string.Join("\n", newEmails);

            // Calculate how many will actually be invited considering member limits
            var effectiveLimit = _newEmailsCount;
            if (vmGroup.Model?.IsPublic != true)
            {
                var effectiveCap = IsSubscriptionStandard()
                    ? GroupMaxStandardSubscriptionMembers
                    : GroupMaxFreeMembers;
                var remaining = Math.Max(0, effectiveCap - GroupMembersCount - _allInviteEmails.Count);
                effectiveLimit = Math.Min(effectiveLimit, remaining);
            }
            _willBeInvitedCount = Math.Min(effectiveLimit, MaxBulkEmails);
            _isButtonEnabled = _willBeInvitedCount > 0;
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

        /// <summary>
        /// Initiates the member removal flow by fetching pre-delete info and showing the confirmation modal.
        /// </summary>
        private async Task RemoveMemberAsync(User user)
        {
            _memberToRemove = user;
            _isLoading = true;
            StateHasChanged();

            try
            {
                _removalInfo = await groupMemberRemovalInfoPortal.FetchAsync(GroupKey ?? Guid.Empty, user.Id);
                _showRemoveModal = true;
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Failed to fetch removal info for user {UserId}.", user.Id);
                TNS.ShowError(Localizer["Error_DataFetchFailed"]);
                _memberToRemove = null;
            }
            finally
            {
                _isLoading = false;
                StateHasChanged();
            }
        }

        /// <summary>
        /// Executes the member removal after user confirms.
        /// </summary>
        private async Task ConfirmRemoveMemberAsync()
        {
            if (_memberToRemove == null || GroupKey == null) return;

            _isLoading = true;
            StateHasChanged();

            try
            {
                await groupToUserDeletePortal.DeleteAsync(GroupKey.Value, _memberToRemove.Id);
                TNS.ShowSuccess(Localizer["Success_MemberRemoved"]);
                Logger.LogInformation( "Member removed {UserId} from group {GroupKey}.", _memberToRemove.Id, GroupKey);

                // Refresh member list
                await vmUserList.RefreshAsync(() => userListPortal.FetchAsync(GroupKey));
                GroupMembersCount = vmUserList.Model?.Count ?? 0;
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Failed to remove member {UserId} from group {GroupKey}.", _memberToRemove.Id, GroupKey);
                if (ex.Message.Contains("leader", StringComparison.OrdinalIgnoreCase))
                    TNS.ShowError(Localizer["Error_CannotRemoveLeader"]);
                else
                    TNS.ShowError(ex.Message);
            }
            finally
            {
                _showRemoveModal = false;
                _memberToRemove = null;
                _removalInfo = null;
                _isLoading = false;
                StateHasChanged();
            }
        }

        /// <summary>
        /// Cancels the member removal dialog.
        /// </summary>
        private void CancelRemoveMember()
        {
            _showRemoveModal = false;
            _memberToRemove = null;
            _removalInfo = null;
        }
    }
}
