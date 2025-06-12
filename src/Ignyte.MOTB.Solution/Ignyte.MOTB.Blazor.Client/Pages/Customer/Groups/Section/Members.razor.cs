using System.Net.Http.Json;
using Ignyte.MOTB.BusinessLayer.Users;
using Microsoft.AspNetCore.Components;
using System.Security.Claims;
using Ignyte.MOTB.BusinessLayer.Groups;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Microsoft.AspNetCore.Components.Authorization;
using Ignyte.MOTB.BusinessLayer.GroupUserInvites;
using Ignyte.MOTB.DataAccess.GroupUserInvites.Query;
using Ignyte.MOTB.DataAccess.PaymentRecords;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.AspNetCore.Components.QuickGrid;
using Microsoft.AspNetCore.Components.Web;
using Newtonsoft.Json;

namespace Ignyte.MOTB.Blazor.Client.Pages.Customer.Groups.Section
{
    public partial class Members : CustomComponentBase
    {
        [Parameter]
        public Guid? GroupKey { get; set; }
        [Parameter] public int GroupMembersCount { get; set; }

        private List<User>? listUsersByGroupId = new List<User>();

        private Group? _currentGroup;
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

        private bool IsInteractive { get; set; }
        private HttpClient Http { get; set; }

        private List<Guid> _paidTournamentList = [];
        private List<Guid> _joinedTournamentList = [];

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

                    await vmGroupToTournamentListForGroup.RefreshAsync(() =>
                        groupToTournamentListForGroupPortal.FetchAsync(GroupKey));

                    _joinedTournamentList = vmGroupToTournamentListForGroup.Model
                        .Select(gtt => gtt.TTournamentKey).Distinct().ToList();

                    _paidTournamentList = vmPaymentRecordListForGroup.Model
                        .Where(pr => pr.TTournamentKey.HasValue && pr.PaymentType == PaymentType.OneTimeFee)
                        .Select(pr => pr.TTournamentKey!.Value).Distinct().ToList();

                    listUsersByGroupId = (await userListPortal.FetchAsync(GroupKey)).ToList();
                    _currentGroup = await groupPortal.FetchAsync(GroupKey);

                    if (_currentGroup.LeaderTIdentityUserId.Equals(await GetUserId()))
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
                    TNS.ShowError("Data fetch failed.");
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
                TNS.ShowError("Group does not exist");
                return;
            }
            _isModalLoading = false;
            await InvokeAsync(() => StateHasChanged());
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
                        // Generate email confirmation token
                        var callbackUrl = $"{NavigationManagerInstance.BaseUri}customer/groups?joinGroupId={GroupKey}";
                        var groupName = _currentGroup != null ? _currentGroup.Name : string.Empty;

                        var request = new
                        {
                            Email = vmGroupUserInvite.Model.Email,
                            Subject = $"MOTB - Join Group {groupName}",
                            EmailData = new EmailData()
                            {
                                ReturnURL = callbackUrl,
                                IconURL = $"{NavigationManagerInstance.BaseUri}assets/{EnvironmentPath}images/logo.png",
                            }
                        };

                        // Send email
                        var response = await Http.PostAsJsonAsync($"{NavigationManagerInstance.BaseUri}api/Account/invite", request);
                        if (response.IsSuccessStatusCode)
                        {
                            TNS.ShowSuccess($"Invitation sent to {vmGroupUserInvite.Model.Email}");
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
                    TNS.ShowError($"Unable to send invitation: {vmGroupUserInvite.ViewModelErrorText}");
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error sending invite to {TargetEmail} with {ErrorObject}.", vmGroupUserInvite.Model.Email, ex);
                await InvokeAsync(() =>
                {
                    TNS.ShowError($"Unable to send invitation to email {vmGroupUserInvite.Model.Email}, {ex.Message}");
                });
            }
            finally
            {
                _isLoading = false;
                StateHasChanged();
            }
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
                    TNS.ShowError("Group does not exist");
                    return;
                }
                vmGroupUserInvite.Model.Email = entryEmail;

                await vmGroupUserInvite.SaveAsync();


                if (vmGroupUserInvite.Exception == null)
                {
                    Logger.LogInformation("GroupUserInvite saved successfully.");


                    await InvokeAsync(async () =>
                    {
                        // Generate email confirmation token
                        var callbackUrl = $"{NavigationManagerInstance.BaseUri}customer/groups?joinGroupId={GroupKey}";
                        var groupName = _currentGroup != null ? _currentGroup.Name : string.Empty;

                        var request = new
                        {
                            Email = vmGroupUserInvite.Model.Email,
                            Subject = $"MOTB - Join Group {groupName}",
                            EmailData = new EmailData()
                            {
                                ReturnURL = callbackUrl,
                                IconURL = $"{NavigationManagerInstance.BaseUri}assets/{EnvironmentPath}images/logo.png",
                            }
                        };

                        // Send email
                        var response = await Http.PostAsJsonAsync($"{NavigationManagerInstance.BaseUri}api/Account/invite", request);
                        if (response.IsSuccessStatusCode)
                        {
                            TNS.ShowSuccess($"Invitation sent to {vmGroupUserInvite.Model.Email}");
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
                    TNS.ShowError($"Unable to send invitation: {vmGroupUserInvite.ViewModelErrorText}");
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error sending invite to {TargetEmail} with {ErrorObject}.", vmGroupUserInvite.Model.Email, ex);
                await InvokeAsync(() =>
                {
                    TNS.ShowError($"Unable to send invitation to email {vmGroupUserInvite.Model.Email}, {ex.Message}");
                });
            }
            finally
            {
                _isLoading = false;
                StateHasChanged();
            }
        }

        /// <summary>
        /// Business rule for enabling the “Invite” button.
        /// </summary>
        private bool CanInviteNewMembers()
        {
            // 1. Fail-fast if we don’t have a group.
            if (_currentGroup == null) return false;

            // 2. Public groups are always allowed (up to the hard cap above).
            if (_currentGroup!.IsPublic == true)
                return true;

            // 3. Absolute HARD CAP for private group type.
            if (GroupMembersCount >= GroupMaxExtendedSubscriptionMembers)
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
                TNS.ShowError($"Failed to get MaxFreePlayers: {ex.Message}");
            }

            // 4-B. Regular subscription tier (still supported for legacy reasons).
            if (IsSubscriptionStandard())
                return true;

            // 4-C. Extended subscription tier.
            if (IsSubscriptionExtended())
                return true;


            if (GroupMembersCount >= GroupMaxFreeMembers &&
                GroupMembersCount < GroupMaxStandardSubscriptionMembers &&
                _currentGroup!.IsSubscriptionActive is false && 
                _currentGroup!.IsExtendedSubscriptionActive is false
                )
            {
                var paidTournamentList = vmPaymentRecordListForGroup.Model
                    .Where(pr => pr.TTournamentKey is not null && pr.PaymentType == PaymentType.OneTimeFee)
                    .Select(pr => pr.TTournamentKey).Distinct().ToList();

                var allTournamentsPaid = false;

                if (paidTournamentList is { Count: > 0 })
                {
                    // 5. If all tournaments in the group are paid, we can invite new members.
                    if (vmGroupToTournamentListForGroup.Model.Count > 0)
                    {
                        allTournamentsPaid = vmGroupToTournamentListForGroup.Model
                            .All(gtt => paidTournamentList.Contains(gtt.TTournamentKey));
                    }
                }

                if (allTournamentsPaid) return true;
            }

            // If group did not join any tournaments and did not hit hard limit on member numbers 
            if (vmGroupToTournamentListForGroup.Model.Count < 1 && GroupMembersCount < GroupMaxStandardSubscriptionMembers) return true;

            // 5. Any other scenario fails.
            return false;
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
        /// Returns true if the group is a private group with free subscription.
        /// </summary>
        /// <returns></returns>
        private bool IsSubscriptionFree()
        {
            var hasOneTimeFeeTournaments = _paidTournamentList is { Count: > 0 };
            return hasOneTimeFeeTournaments is false &&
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
        private bool IsPerTournament()
        {
            return _currentGroup is { IsSubscriptionActive: false, IsExtendedSubscriptionActive: false } &&
                   GroupMembersCount > GroupMaxFreeMembers;
        }

        /// <summary>
        /// Returns true if the group is a private group with an active subscription.
        /// </summary>
        /// <returns></returns>
        private bool IsSubscriptionStandard()
        {
            return _currentGroup is { IsSubscriptionActive: true, IsExtendedSubscriptionActive: false } &&
                   GroupMembersCount < GroupMaxStandardSubscriptionMembers;
        }

        /// <summary>
        /// Returns true if the group is a private group with an active extended subscription.
        /// </summary>
        /// <returns></returns>
        private bool IsSubscriptionExtended()
        {
            return _currentGroup is { IsSubscriptionActive: false, IsExtendedSubscriptionActive: true } &&
                   GroupMembersCount < GroupMaxExtendedSubscriptionMembers;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private bool IsOneTimeFee()
        {

            bool hasOneTimeFeeTournaments = _paidTournamentList is { Count: > 0 };
            return hasOneTimeFeeTournaments && vmGroup.Model is { IsSubscriptionActive: false, IsExtendedSubscriptionActive: false };
        }
    }
}
