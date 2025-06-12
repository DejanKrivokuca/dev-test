using Ignyte.MOTB.BusinessLayer.BracketSizes;
using Ignyte.MOTB.BusinessLayer.GameTypes;
using Ignyte.MOTB.BusinessLayer.Groups;
using Ignyte.MOTB.BusinessLayer.GroupToTournaments;
using Ignyte.MOTB.BusinessLayer.PaymentRecords;
using Ignyte.MOTB.BusinessLayer.Tournaments;
using Ignyte.MOTB.DataAccess.PaymentRecords;
using Ignyte.MOTB.DataAccess.PaymentRecords.Query;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.QuickGrid;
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
        [Parameter] [SupplyParameterFromQuery(Name = "oneTimeFeePaid")] public bool OneTimeFeePaid { get; set; }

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
        private List<BracketSize> _bracketSizeList = [];
        private List<Guid> _paidTournamentList = [];
        private List<Guid> _joinedTournamentList = [];
        private List<TournamentIdWithPurchaseDate> _paidTournamentListWithDate = [];
        private List<TournamentPaid> _tournamentListWithPaymentStatus = [];
        
        private Guid SelectedTournament
        {
            get => vmGroupJoinToTournament.Model.TTournamentKey;
            set
            {
                if (vmGroupJoinToTournament.Model.TTournamentKey == value) return;
                
                vmGroupJoinToTournament.Model.TTournamentKey = value;
                var selectedTournament = _listTournaments.FirstOrDefault(tour => tour.Key == value);
                _selectedBracketSize =
                    _bracketSizeList.FirstOrDefault(bs => bs.Key == selectedTournament?.TBracketSizeKey);
                
                _feePaid = _tournamentListWithPaymentStatus.Any(x => x.Tournament?.Key == value && x.Paid);
                
                _showWarningForPayment =
                    _paidTournamentList.Contains(vmGroupJoinToTournament.Model.TTournamentKey) is false &&
                    (IsOneTimeFee() || (GroupHasNoTournaments() && vmGroup.Model.NumberOfMembers > GroupMaxFreeMembers))&& 
                    IsSubscriptionFree() is false &&
                    IsSubscriptionStandard() is false;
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
            vmGroupJoinToTournament.ModelPropertyChanged += async (s, e) => await InvokeAsync(() => StateHasChanged());

            if (localRenderMode is RenderModes.WasmInteractive or RenderModes.ServerInteractive)
            {
                IsInteractive = true;
                await vmGroup.RefreshAsync(() => groupEditPortal.FetchAsync(GroupKey));

                _listTournaments = (await tournamentListPortal.FetchAsync()).ToList();
                _listGameTypes = (await gameTypeListPortal.FetchAsync()).ToList();
                _bracketSizeList = (await bracketSizeListPortal.FetchAsync()).ToList();

                await vmGroupToTournamentListForGroup.RefreshAsync(() =>
                    groupToTournamentListForGroupPortal.FetchAsync(GroupKey));

                await vmGroupJoinToTournament.RefreshAsync(() => groupJoinToTournamentPortal.CreateAsync());

                await vmPaymentRecordListForGroup.RefreshAsync(() =>
                    paymentRecordListForGroupPortal.FetchAsync(GroupKey));
                
                _joinedTournamentList = vmGroupToTournamentListForGroup.Model
                    .Select(gtt => gtt.TTournamentKey).Distinct().ToList();

                _paidTournamentList = vmPaymentRecordListForGroup.Model
                    .Where(pr => pr.TTournamentKey.HasValue && pr.PaymentType == PaymentType.OneTimeFee)
                    .Select(pr => pr.TTournamentKey!.Value).Distinct().ToList();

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


                await NotifyWithNavigate();
            }
        }

        protected override async Task OnParametersSetAsync()
        {
            if (GroupKey.HasValue)
            {
                if (vmGroupJoinToTournament.Model != null)
                {
                    vmGroupJoinToTournament.Model.TGroupKey = GroupKey.Value;

                    if (vmGroup.Model != null)
                    {
                        vmGroupJoinToTournament.Model.EntryPaymentMethod = "None";
                        vmGroupJoinToTournament.Model.EntryPrice = 0;
                        vmGroupJoinToTournament.Model.IncludesPrizePool = false;
                        vmGroupJoinToTournament.Model.Name = vmGroup.Model.Name;
                    }
                }
            }
            await base.OnParametersSetAsync();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private async Task ClickJoin()
        {
            if (vmGroupToTournamentListForGroup.Model.Any(group =>
                    group.TTournamentKey == vmGroupJoinToTournament.Model.TTournamentKey &&
                    group.TGameTypeKey == vmGroupJoinToTournament.Model.TGameTypeKey)
               )
            {
                WarningMessage = $"The Tournament already exists.";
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
                            IsSubscriptionExtended() ||
                            (IsOneTimeFee() && IsTournamentOneTimeFeePaid()))
                        {
                            await GroupToTournamentJoinMethod();
                        }
                        else
                        {
                            NavigationManagerInstance
                                .NavigateTo(
                                    $"/customer/upgradesubscriptionfromfree/{GroupKey}?tournament={vmGroupJoinToTournament.Model.TTournamentKey}");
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
                TNS.ShowSuccess("Successfully paid one time fee. Please select game type");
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
                       IsSubscriptionActive: false,
                       IsExtendedSubscriptionActive: false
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

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private bool IsOneTimeFee()
        {

            bool hasOneTimeFeeTournaments = _paidTournamentList is { Count: > 0 };
            return hasOneTimeFeeTournaments && vmGroup.Model is { IsSubscriptionActive: false, IsExtendedSubscriptionActive: false };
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
    }
}