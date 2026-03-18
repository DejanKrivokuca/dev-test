using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.RegularExpressions;
using Microsoft.JSInterop;
using Ignyte.MOTB.BusinessLayer.Groups;
using Ignyte.MOTB.BusinessLayer.GroupUserInvites;
using Ignyte.MOTB.BusinessLayer.GroupToUsers;
using Ignyte.MOTB.BusinessLayer.Users;
using Ignyte.MOTB.DataAccess.GroupUserInvites.Query;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.QuickGrid;
using Microsoft.AspNetCore.Components.Web;
using Newtonsoft.Json;

namespace Ignyte.MOTB.Blazor.Client.Pages.Admin.Groups.Section
{
    public partial class Members : CustomComponentBase
    {
        [Parameter]
        public Guid? GroupKey { get; set; }

        public List<User> listUsersByGroupId = [];

        public Ignyte.MOTB.BusinessLayer.Groups.Group? currentGroup;
        private AuthenticationState _authState = null!;

        private bool IsInteractive { get; set; }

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

        // Remove member fields
        private User? _memberToRemove;
        private GroupMemberRemovalInfo? _removalInfo;
        private bool _showRemoveModal;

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
                await StateManagerInstance.InitializeAsync();
                _pagination.TotalItemCountChanged += (sender, eventArgs) => StateHasChanged();

                var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
                _renderMode = localRenderMode.ToString();

                if (localRenderMode is RenderModes.WasmInteractive or RenderModes.ServerInteractive)
                {
                    IsInteractive = true;

                    var mainGroupUserInviteListQueryPageObject = new GroupUserInviteListQueryPageObject
                    {
                        SortBy = "InvitationDate",
                        SortDirection = SortDirection.Descending
                    };
                    var mainJsonData = JsonConvert.SerializeObject(mainGroupUserInviteListQueryPageObject);
                    await vmGroupUserInviteList.RefreshAsync(() =>
                        groupUserInviteListPortal.FetchAsync(mainJsonData, ""));

                    listUsersByGroupId = (await userListPortal.FetchAsync(GroupKey)).ToList();
                    currentGroup = await groupPortal.FetchAsync(GroupKey);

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

                    if (currentGroup.LeaderTIdentityUserId.Equals(await GetUserId()))
                    {
                        _isLeader = true;
                    }

                    DefineItemsProviderLambda();
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Initialization failed.");
                TNS.ShowError($"Initialization failed: {ex.Message}");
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
        /// Sends the invite email for a single email address (admin callback URL).
        /// </summary>
        private async Task SendInviteEmailAsync(string email)
        {
            var callbackUrl = $"{NavigationManagerInstance.BaseUri}administrator/groups?joinGroupId={GroupKey}";
            var groupName = currentGroup != null ? currentGroup.Name : string.Empty;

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
                listUsersByGroupId.Select(u => u.Email),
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
                Logger.LogError(ex, "Error sending invite to {TargetEmail}.", entryEmail);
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
                listUsersByGroupId.Select(u => u.Email),
                StringComparer.OrdinalIgnoreCase);
            var existingInviteEmails = _allInviteEmails;

            _alreadyInGroupEmails = valid.Where(e => existingMemberEmails.Contains(e) || existingInviteEmails.Contains(e)).ToList();
            _alreadyInGroupCount = _alreadyInGroupEmails.Count;
            var newEmails = valid.Where(e => !existingMemberEmails.Contains(e) && !existingInviteEmails.Contains(e)).ToList();
            _newEmailsCount = newEmails.Count;
            _newEmailsPreview = string.Join("\n", newEmails);
            _willBeInvitedCount = Math.Min(_newEmailsCount, MaxBulkEmails);
            _isButtonEnabled = _willBeInvitedCount > 0;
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

                // Refresh member list
                listUsersByGroupId = (await userListPortal.FetchAsync(GroupKey)).ToList();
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
