using Ignyte.MOTB.BusinessLayer.BracketSizes;
using Ignyte.MOTB.BusinessLayer.GameTypes;
using Ignyte.MOTB.BusinessLayer.Groups;
using Ignyte.MOTB.BusinessLayer.GroupToTournaments;
using Ignyte.MOTB.BusinessLayer.Tournaments;
using Ignyte.MOTB.DataAccess.GroupToTournaments.Query;
using Ignyte.MOTB.DataAccess.PaymentRecords;
using Ignyte.MOTB.DataAccess.Tournaments.Query;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.JSInterop;
using Newtonsoft.Json;

namespace Ignyte.MOTB.Blazor.Client.Pages.Customer.Groups
{
    internal record TournamentIdWithPurchaseDate(Guid TournamentId, DateTime PurchaseDate);
    internal record TournamentPaid(Tournament? Tournament, bool Paid);

    public partial class JoinGroupToTournament : CustomComponentBase
    {
        [Parameter] public Guid? GroupKey { get; set; }
        [CascadingParameter] private Task<AuthenticationState>? AuthenticationState { get; set; }
        [Parameter][SupplyParameterFromQuery(Name = "oneTimeFeePaid")] public bool OneTimeFeePaid { get; set; }

        private string WarningMessage { get; set; } = "";
        private Guid? SelectedTournamentKey { get; set; }
        private Guid? SelectedGameTypeKey { get; set; }
        private Guid? GroupToTournamentKey => vmGroupJoinToTournament.Model?.Key;
        private bool IsInteractive { get; set; }

        private string _renderMode = "unknown";
        private BracketSize? _selectedBracketSize = null;
        private bool _showWarningForPayment;
        private bool _feePaid;
        private int _validToDays = -1;

        private List<Tournament> _listTournaments = [];
        private List<GameType> _listGameTypes = [];
        private List<GameType> _listGameTypesAll = [];
        private List<BracketSize> _bracketSizeList = [];
        private List<Guid> _paidTournamentList = [];
        private List<Guid> _joinedTournamentList = [];
        private List<TournamentIdWithPurchaseDate> _paidTournamentListWithDate = [];
        private List<TournamentPaid> _tournamentListWithPaymentStatus = [];
        private List<(Guid TournamentKey, Guid GameTypeKey)> _paidTournamentGameTypeCombinations = [];
        private bool _isLeader = false;

        /// <summary>
        /// Returns true when group is in read-only mode (subscription expired but data visible)
        /// </summary>
        private bool IsReadOnlyMode()
        {
            if (vmGroup?.Model == null) return false;
            return vmGroup.Model.IsSubscriptionExpired;
        }

        private void TournamentChanged(ChangeEventArgs args)
        {
            if (args.Value != null)
            {
                var tournamentKey = Guid.TryParse(args.Value.ToString(), out var key) ? key : (Guid?)null;

                if (tournamentKey.HasValue)
                {
                    var selectedTournament = _listTournaments.FirstOrDefault(t => t.Key == tournamentKey.Value);
                    if (selectedTournament != null)
                    {
                        vmGroupJoinToTournament.Model.TTournamentKey = tournamentKey.Value;
                        // Update tournamepay paid fee status
                        _feePaid = _tournamentListWithPaymentStatus.Any(x => x.Tournament?.Key == tournamentKey && x.Paid);
                        _showWarningForPayment =
                                    _paidTournamentList.Contains(vmGroupJoinToTournament.Model.TTournamentKey) is false &&
                                    (IsOneTimeFee() || (GroupHasNoTournaments() && vmGroup.Model.NumberOfMembers > GroupMaxFreeMembers)) &&
                                    IsSubscriptionFree() is false &&
                                    IsSubscriptionStandard() is false;
                        // Update bracket size in order to recalculate scoring
                        _selectedBracketSize = _bracketSizeList.FirstOrDefault(bs => bs.Key == selectedTournament.TBracketSizeKey);
                        // Update game type list based on selected tournament
                        _listGameTypes = GroupGameTypesForTournament(selectedTournament, _listGameTypesAll);
                        StateHasChanged();
                    }
                }
            }
        }

        private List<GameType> GroupGameTypesForTournament(Tournament tournament, List<GameType> gameTypesAllList)
        {
            var gameTypes = new List<GameType>();
            if (tournament.GroupTraditionalTournament)
            {
                gameTypes.Add(gameTypesAllList.First(gt => gt.Key == Constants.GameTypes.Traditional));
            }
            if (tournament.GroupFantasyTournament)
            {
                gameTypes.Add(gameTypesAllList.First(gt => gt.Key == Constants.GameTypes.Fantasy));
            }
            if (tournament.GroupRandomPickTournament)
            {
                gameTypes.Add(gameTypesAllList.First(gt => gt.Key == Constants.GameTypes.RandomPick));
            }
            return gameTypes;
        }

        private async Task<bool> IsAlreadyJoined(GroupJoinToTournament joinGroupToTournament)
        {
            var groupToTournamentCriteria = new GroupToTournamentListQueryPageObject()
            {
                SortBy = String.Empty,
                Take = Int32.MaxValue,
                Skip = 0,
                GroupKeySearchTerm = vmGroupJoinToTournament.Model.TGroupKey,
                TournamentKeySearchTerm = vmGroupJoinToTournament.Model.TTournamentKey,
                GameTypeKeySearchTerm = vmGroupJoinToTournament.Model.TGameTypeKey
            };
            string mainJsonData = JsonConvert.SerializeObject(groupToTournamentCriteria);
            var totalCount = (await readOnlyGroupToTournamentListTotalCountPortal.FetchAsync(mainJsonData)).TotalCount;

            return totalCount > 0;
        }

        private void SetModelDefaultValues(Group? group)
        {
            if (group != null)
            {
                vmGroupJoinToTournament.Model.TGroupKey = group.Key.HasValue ? group.Key.Value : Guid.Empty;
                vmGroupJoinToTournament.Model.EntryPaymentMethod = "None";
                vmGroupJoinToTournament.Model.EntryPrice = 0;
                vmGroupJoinToTournament.Model.IncludesPrizePool = false;
                vmGroupJoinToTournament.Model.Name = group.Name ?? string.Empty;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        private async Task DeleteGroup(Guid? key)
        {
            if (key == null) return;
            vmGroupJoinToTournament.Model.Delete();
            await vmGroupJoinToTournament.SaveAsync();
        }

        protected override Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                if (_feePaid) _feePaid = false; // Reset fee paid flag after rendering
            }
            return base.OnAfterRenderAsync(firstRender);
        }

        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();
            // Every page _must_ initialize the state manager
            await StateManagerInstance.InitializeAsync();

            var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
            _renderMode = localRenderMode.ToString();

            if (localRenderMode is RenderModes.WasmInteractive or RenderModes.ServerInteractive)
            {
                IsInteractive = true;
                vmGroupJoinToTournament.ModelPropertyChanged += async (s, e) => await InvokeAsync(() => StateHasChanged());
                await vmGroup.RefreshAsync(() => groupEditPortal.FetchAsync(GroupKey));

                // Determine if current user is the group leader
                if (vmGroup.Model != null && vmGroup.Model.LeaderTIdentityUserId.Equals(await GetUserId()))
                {
                    _isLeader = true;
                }

                _listGameTypesAll = (await gameTypeListPortal.FetchAsync()).ToList();
                
                var tournamentListQueryPageObject = new TournamentListQueryPageObject()
                {
                    IsOpenForNewEntriesSearchTerm = true
                };
                var tournamentListJsonData = JsonConvert.SerializeObject(tournamentListQueryPageObject);
                _listTournaments = (await tournamentListPortal.FetchAsync(tournamentListJsonData, "")).ToList();
                // Remove tournaments that has no Group game type allowed
                _listTournaments.RemoveAll(t => GroupGameTypesForTournament(t, _listGameTypesAll).Count == 0);
                _listTournaments.OrderBy(t => t.Name);


                _listGameTypes = (await gameTypeListPortal.FetchAsync()).ToList();
                _bracketSizeList = (await bracketSizeListPortal.FetchAsync()).ToList();

                var groupToTournamentCriteria = new GroupToTournamentListQueryPageObject()
                {
                    SortBy = String.Empty,
                    Take = Int32.MaxValue,
                    Skip = 0,
                    GroupKeySearchTerm = GroupKey,
                };
                string mainJsonData = JsonConvert.SerializeObject(groupToTournamentCriteria);
                await vmGroupToTournamentList.RefreshAsync(() => groupToTournamentListPortal.FetchAsync(mainJsonData, ""));

                await vmGroupJoinToTournament.RefreshAsync(() => groupJoinToTournamentPortal.CreateAsync());

                SetModelDefaultValues(vmGroup.Model);

                await PaymentsInitialSetup();

                await NotifyWithNavigate();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private async Task PaymentsInitialSetup()
        {
            await vmPaymentRecordListForGroup.RefreshAsync(() =>
                                paymentRecordListForGroupPortal.FetchAsync(GroupKey));

            _joinedTournamentList = vmGroupToTournamentList.Model.Select(gtt => gtt.TTournamentKey).Distinct().ToList();

            _paidTournamentList = vmPaymentRecordListForGroup.Model
                .Where(pr => pr.TTournamentKey.HasValue && pr.PaymentType == PaymentType.OneTimeFee)
                .Select(pr => pr.TTournamentKey!.Value).Distinct().ToList();

            // In PaymentsInitialSetup():
            _paidTournamentGameTypeCombinations = vmPaymentRecordListForGroup.Model
                .Where(pr => pr.TGroupToTournamentKey.HasValue &&
                             pr.GTT_TTournamentKey.HasValue &&
                             pr.GTT_TGameTypeKey.HasValue &&
                             pr.PaymentType == PaymentType.OneTimeFee)
                .Select(pr => (pr.GTT_TTournamentKey!.Value, pr.GTT_TGameTypeKey!.Value))
                .Distinct()
                .ToList();

            _paidTournamentListWithDate = vmPaymentRecordListForGroup.Model
                .Where(pr => pr.TTournamentKey.HasValue && pr.PaymentType == PaymentType.OneTimeFee)
                .Select(pr => new TournamentIdWithPurchaseDate(pr.TTournamentKey!.Value, pr.DateTimePurchased))
                .OrderByDescending(element => element.PurchaseDate)
                .ToList();

            await GetSubscriptionValidTo();

            if (vmGroup.Model.IsPublic is false)
            {
                if (IsOneTimeFee())
                {
                    _tournamentListWithPaymentStatus = _listTournaments
                        .Select(t => new TournamentPaid(t,
                            vmPaymentRecordListForGroup.Model.Any(pr =>
                                pr.TTournamentKey == t.Key && pr.PaymentType == PaymentType.OneTimeFee)
                        ))
                        .ToList();
                }

                if (IsSubscriptionStandard())
                {
                    _tournamentListWithPaymentStatus = _listTournaments
                        .Select(t => new TournamentPaid(t, true))
                        .ToList();
                }

                if (IsSubscriptionFree())
                {
                    _tournamentListWithPaymentStatus = _listTournaments
                        .Select(t => new TournamentPaid(t, false))
                        .ToList();
                }

                if (GroupHasNoTournaments())
                {
                    _tournamentListWithPaymentStatus = _listTournaments
                        .Select(t => new TournamentPaid(t,
                            vmPaymentRecordListForGroup.Model.Any(pr =>
                                pr.TTournamentKey == t.Key && pr.PaymentType == PaymentType.OneTimeFee)
                        ))
                        .ToList();
                }
            }
            else
            {
                _tournamentListWithPaymentStatus = _listTournaments
                    .Select(t => new TournamentPaid(t, false))
                    .ToList();
            }
        }

        /// <summary>
        ///
        /// </summary>
        /// <returns></returns>
        private async Task ClickJoin()
        {
            // Fail fast if model is not loaded
            if (vmGroup?.Model == null) return;

            // Block join if subscription expired
            if (vmGroup.Model.IsSubscriptionExpired)
            {
                WarningMessage = Localizer["Error_SubscriptionExpired_CannotJoinTournament"];
                TNS.ShowError(WarningMessage);
                Logger.LogError("Error: {ErrorMessage}", WarningMessage);
                return;
            }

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
                        if (IsSubscriptionFree() ||
                            IsSubscriptionStandard() || 
                            (IsOneTimeFee() && IsTournamentOneTimeFeePaid()))
                        {
                            await GroupToTournamentJoinMethod();
                        }
                        else
                        {
                            // PerTournamentFee EDIT: Navigate directly to payment page with Base64URL encoded data
                            // DO NOT save GroupToTournament here - it will be created in webhook after payment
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
                            NavigationManagerInstance.NavigateTo($"/customer/stripePayment/PerTournament?d={token}");
                        }
                    }
                    else
                    {
                        await GroupToTournamentJoinMethod();
                    }
                }
                else
                {
                    await GroupToTournamentJoinMethod();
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
        private async Task GroupToTournamentJoinMethod()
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
        /// 
        /// </summary>
        private async Task NotifyWithNavigate()
        {
            // Check all relevant flags at once
            if (OneTimeFeePaid)
            {
                _feePaid = true;
                var firstPaid = _paidTournamentListWithDate.FirstOrDefault();
                if (firstPaid != null && firstPaid.TournamentId != Guid.Empty)
                {
                    vmGroupJoinToTournament.Model.TTournamentKey = firstPaid.TournamentId;
                }

                ShowNotifications();

                await JSRuntime.InvokeVoidAsync(
                    "window.history.replaceState", null, "",
                    NavigationManagerInstance.Uri.Split('?')[0]);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        private void ShowNotifications()
        {
            if (OneTimeFeePaid)
            {
                TNS.ShowSuccess("Successfully paid single tournament subscription . Please select game type");
            }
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
                       IsSubscriptionActive: false
                   } &&
                   vmGroup.Model.NumberOfMembers <= GroupMaxFreeMembers;
        }

        /// <summary>
        /// Returns true if selected tournament does not exist in GroupToTournament list for current group
        /// </summary>
        /// <returns></returns>
        private bool IsNewTournament()
        {
            Guid? tournamentKey = vmGroupJoinToTournament.Model?.TTournamentKey;

            return tournamentKey.HasValue &&
                   tournamentKey.Value != Guid.Empty &&
                   (_joinedTournamentList.Count == 0 ||
                    _joinedTournamentList.Contains(tournamentKey.Value) is false);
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

        // New validation method:
        private bool IsTournamentGameTypePaid(Guid tournamentKey, Guid gameTypeKey)
        {
            return _paidTournamentGameTypeCombinations.Any(x =>
                x.TournamentKey == tournamentKey && x.GameTypeKey == gameTypeKey);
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
        /// Returns true if the group is a private group with free subscription.
        /// </summary>
        /// <returns></returns>
        private bool GroupHasNoTournaments()
        {
            return vmGroupToTournamentList.Model.Count < 1;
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
        /// Try to fetch valid to days for subscription
        /// </summary>
        /// <returns></returns>
        private Task GetSubscriptionValidTo()
        {
            if (vmPaymentRecordListForGroup.Model == null ||
                vmPaymentRecordListForGroup.Model.All(pr => pr.PaymentType != PaymentType.Subscription)) return Task.CompletedTask;

            var subscriptionValidTo = vmPaymentRecordListForGroup?.Model
                .OrderByDescending(pr => pr.DateTimePurchased)
                .First(pr => pr.PaymentType == PaymentType.Subscription)
                .SubscriptionValidTo;

            Logger.LogInformation("----------------------------SubscriptionValidTo: {SubscriptionValidTo}",
                subscriptionValidTo);
            if (subscriptionValidTo != null)
            {
                _validToDays = (subscriptionValidTo.Value - DateTime.Now).Days;
            }

            return Task.CompletedTask;
        }

        /// <summary>
        /// Navigate to subscription payment page with Base64URL token.
        /// Used when subscription has expired and user clicks "Renew Subscription".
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