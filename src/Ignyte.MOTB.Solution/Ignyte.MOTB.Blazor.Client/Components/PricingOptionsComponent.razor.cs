using Ignyte.MOTB.Blazor.Client.Pages.Admin.Tournaments;
using Ignyte.MOTB.Blazor.Client.Pages.Customer.Groups;
using Ignyte.MOTB.Blazor.Client.Pages.Customer.Groups.Section;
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
using Microsoft.JSInterop;

using Newtonsoft.Json;

using Stripe;

namespace Ignyte.MOTB.Blazor.Client.Components
{
    public partial class PricingOptionsComponent : CustomComponentBase
    {
        [Parameter] public Guid? GroupKey { get; set; }
        [Parameter] public string SelectedPricing { get; set; } = Constants.StripeExtensions.Type.Free;
        [Parameter][SupplyParameterFromQuery(Name = "tournament")] public Guid TournamentKey { get; set; }
        [Parameter][SupplyParameterFromQuery(Name = "oneTimeFeePaid")] public bool OneTimeFeePaid { get; set; }
        [Parameter] public EventCallback<string> PricingChanged { get; set; }
        [Parameter] public EventCallback<bool> ValidSelectionChanged { get; set; }
        private string WarningMessage { get; set; } = "";
        public Guid? SelectedTournamentKey { get; set; }
        public Guid? SelectedGameTypeKey { get; set; }
        public int? MaxEntriesPerPlayer { get; set; }
        public HttpClient Http { get; set; }
        public bool IsInteractive { get; set; }

        private Guid? GroupToTournamentKey => vmGroupJoinToTournament.Model?.Key;
        private BracketSize? _selectedBracketSize = null;
        private List<SubscriptionOption> _subscriptionOptions;
        private List<Tournament> _listTournaments = [];
        private List<GameType> _listGameTypes = [];
        private List<GameType> _listGameTypesAll = [];
        private List<BracketSize> _bracketSizeList = [];
        private List<Guid> _paidTournamentList = [];
        private List<Guid> _joinedTournamentList = [];
        private List<TournamentIdWithPurchaseDate> _paidTournamentListWithDate = [];
        private List<TournamentPaid> _tournamentListWithPaymentStatus = [];
        
        private string _renderMode = "unknown";
        private bool _tournamentSelected = false;
        private bool _gameTypeSelected = false;
        private bool _maxEntriesPerPlayerSelected = false;
        private bool _showWarningForPayment;
        private bool _feePaid;
        private int _validToDays = -1;
        
        public PricingOptionsComponent()
        {
            _subscriptionOptions = [];
            this.Http = new HttpClient();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="args"></param>
        /// <returns></returns>
        private async Task TournamentChanged(ChangeEventArgs args)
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
                        // Update tournament paid fee status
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
                        
                        _tournamentSelected = tournamentKey != Guid.Empty;
                        SelectedTournamentKey = tournamentKey;
                        await ValidSelectionChanged.InvokeAsync(GetValidSelectionState());
                    }
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="subscriptionOption"></param>
        /// <returns></returns>
        private async Task OnPricingChanged(SubscriptionOption subscriptionOption)
        {
            SelectedPricing = subscriptionOption?.SubscriptionType ?? Constants.StripeExtensions.Type.Free;
            await vmGroupJoinToTournament.RefreshAsync(() => groupJoinToTournamentPortal.CreateAsync());
            _tournamentSelected = false;
            _gameTypeSelected = false;
            _maxEntriesPerPlayerSelected = false;

            if (subscriptionOption?.SubscriptionType == Constants.StripeExtensions.Type.PerTournamentFee)
            {
                await ValidSelectionChanged.InvokeAsync(GetValidSelectionState());
            }
            else
            {
                await ValidSelectionChanged.InvokeAsync(true);
            }
            
            await PricingChanged.InvokeAsync(SelectedPricing);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tGameTypeKey"></param>
        /// <returns></returns>
        private async Task GameTypeKeyChanged(Guid tGameTypeKey)
        {
            vmGroupJoinToTournament.Model.TGameTypeKey = tGameTypeKey;
            SelectedGameTypeKey = tGameTypeKey;
            
            _gameTypeSelected = tGameTypeKey != Guid.Empty;
            await ValidSelectionChanged.InvokeAsync(GetValidSelectionState());
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="maxEntriesPerPlayer"></param>
        /// <returns></returns>
        private async Task MaxEntriesPerPlayerChanged(int maxEntriesPerPlayer)
        {
            vmGroupJoinToTournament.Model.MaxEntriesPerPlayer = maxEntriesPerPlayer;
            MaxEntriesPerPlayer = maxEntriesPerPlayer;
            
            _maxEntriesPerPlayerSelected = maxEntriesPerPlayer > 0;
            await ValidSelectionChanged.InvokeAsync(GetValidSelectionState());
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private bool GetValidSelectionState()
        {
            if (GroupKey != null)
            {
                return vmGroupJoinToTournament.Model.IsSavable;
            }
            else
            {
                return _tournamentSelected && _gameTypeSelected && _maxEntriesPerPlayerSelected;
            }
        }
        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();
            await StateManagerInstance.InitializeAsync();


            var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
            _renderMode = localRenderMode.ToString();

            if (localRenderMode is RenderModes.WasmInteractive or RenderModes.ServerInteractive)
            {
                IsInteractive = true;
                _subscriptionOptions =
            [
                new SubscriptionOption
                {
                    PaymentOptionName = "Free",
                    Description = $"Play for free in Official tournaments and public groups. Free private groups up to {GroupMaxFreeMembers} members",
                    SubscriptionType = Constants.StripeExtensions.Type.Free,
                    MembersUpTo = GroupMaxFreeMembers,
                    Price = await GetPriceForSubscription(),
                    ActiveOptions =
                        ["All Sports", "All Tournaments", "All Game Mode", $"Up to {GroupMaxFreeMembers} members"]
                },
                new SubscriptionOption
                {
                    PaymentOptionName = "Single Tournament",
                    Description =
                        $"Purchase unlimited access per Tournament for a private group",
                    SubscriptionType = Constants.StripeExtensions.Type.PerTournamentFee,
                    MembersUpTo = -1,
                    Price = await GetPriceForSubscription(StripePlanStandardPerTournamentFee),
                    ActiveOptions =
                        ["One Sport", "One Tournament", "One Game Mode", $"Unlimited Members"]
                },

                new SubscriptionOption
                {
                    PaymentOptionName = "Unlimited",
                    Description = "Unlimited Everything",
                    SubscriptionType = Constants.StripeExtensions.Type.Standard,
                    MembersUpTo = GroupMaxStandardSubscriptionMembers,
                    Price = await GetPriceForSubscription(StripePlanStandardYearlySubscription),
                    ActiveOptions =
                        ["All Sports", "Unlimited Tournaments", "All Game Types", $"Unlimited Members"]
                }
            ];

                vmGroupJoinToTournament.ModelPropertyChanged += async (s, e) => await InvokeAsync(() => StateHasChanged());
                await vmGroup.RefreshAsync(() => groupEditPortal.FetchAsync());
                _listGameTypesAll = (await gameTypeListPortal.FetchAsync()).ToList();
                _listGameTypes = (await gameTypeListPortal.FetchAsync()).ToList();
                _bracketSizeList = (await bracketSizeListPortal.FetchAsync()).ToList();

                var groupToTournamentCriteria = new GroupToTournamentListQueryPageObject()
                {
                    SortBy = string.Empty,
                    Take = int.MaxValue,
                    Skip = 0,
                };
                string mainJsonData = JsonConvert.SerializeObject(groupToTournamentCriteria);
                await vmGroupToTournamentList.RefreshAsync(() => groupToTournamentListPortal.FetchAsync(mainJsonData, ""));

                await vmGroupJoinToTournament.RefreshAsync(() => groupJoinToTournamentPortal.CreateAsync());

                SetModelDefaultValues(vmGroup.Model);


                var tournamentListQueryPageObject = new TournamentListQueryPageObject()
                {
                    IsOpenForNewEntries = true
                };
                var tournamentListJsonData = JsonConvert.SerializeObject(tournamentListQueryPageObject);
                _listTournaments = (await tournamentListPortal.FetchAsync(tournamentListJsonData, "")).ToList();
                // Remove tournaments that has no Group game type allowed
                _listTournaments.RemoveAll(t => GroupGameTypesForTournament(t, _listGameTypesAll).Count == 0);

                _listTournaments = _listTournaments.OrderBy(t => t.Name).ToList();

                if (GroupKey != null)
                {
                    await PaymentsInitialSetup();
                }

                await NotifyWithNavigate();
                
                //Initially free option is selected
                await ValidSelectionChanged.InvokeAsync(true);
            }
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="tournament"></param>
        /// <param name="gameTypesAllList"></param>
        /// <returns></returns>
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

        /// <summary>
        /// 
        /// </summary>
        /// <param name="group"></param>
        private void SetModelDefaultValues(Group? group)
        {
            if (group == null) return;
            
            vmGroupJoinToTournament.Model.TGroupKey = group.Key ?? Guid.Empty;
            vmGroupJoinToTournament.Model.EntryPaymentMethod = "None";
            vmGroupJoinToTournament.Model.EntryPrice = 0;
            vmGroupJoinToTournament.Model.IncludesPrizePool = false;
            vmGroupJoinToTournament.Model.Name = group.Name ?? string.Empty;
        }

        /// <summary>
        /// Get the price for the subscription plan
        /// </summary>
        /// <param name="stripePlanKey"></param>
        /// <returns></returns>
        /// <exception cref="ApplicationException"></exception>
        private async Task<MarkupString> GetPriceForSubscription(Guid? stripePlanKey = null)
        {
            try
            {
                if (stripePlanKey == null)
                {
                    return
                        $"<h5>{Constants.StripeExtensions.Type.Free.ToPascalCase()}</h5>".AsMarkup();
                }

                Price? stripePlanPrice = null;
                var stripePlan = await stripePlanPortal.FetchAsync(stripePlanKey);

                if (stripePlan == null)
                {
                    Logger.LogError("Failed to fetch group data.");
                    TNS.ShowError($"Failed to fetch stripe plan data");
                    return Constants.StripeExtensions.StripePlanNotAvailable.AsMarkup();
                }

                await InvokeAsync(async () =>
                {
                    var response =
                        await Http.GetAsync(
                            $"{NavigationManagerInstance.BaseUri}api/stripe/price/{stripePlan.StripeKey}");

                    if (response.IsSuccessStatusCode)
                    {
                        stripePlanPrice =
                            JsonConvert.DeserializeObject<Price>(await response.Content.ReadAsStringAsync());
                    }
                    else
                    {
                        // Handle failure (e.g., show an error message)
                        var error = await response.Content.ReadAsStringAsync();
                        throw new ApplicationException($"Error sending invite: {error}");
                    }

                });

                if (stripePlanPrice == null) return Constants.StripeExtensions.Type.Free.ToPascalCase().AsMarkup();

                // use your new extension here:
                var currencySign = stripePlanPrice.Currency.ToCurrencySign();
                var amountDecimal = stripePlanPrice.UnitAmountDecimal / 100;

                if (stripePlanKey == StripePlanStandardPerTournamentFee)
                {
                    return
                        $"{currencySign} {amountDecimal} <span>/ Tournament</span>".AsMarkup();

                }
                else
                {
                    return
                        $"{currencySign} {amountDecimal} <span>/ Year</span>".AsMarkup();
                }

            }
            catch (Exception ex)
            {
                Logger.LogError("Failed to fetch group data.{ExceptionObject}", ex);
                TNS.ShowError($"Failed to fetch stripe plan data {ex.Message}");
                return Constants.StripeExtensions.StripePlanNotAvailable.AsMarkup();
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
            return vmGroupToTournamentList.Model.Count < 1;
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

        private string CardCssClass(int index, string? subscriptionType)
        {
            var activeCardCss = "";
            if (subscriptionType != null && SelectedPricing == subscriptionType)
            {
                activeCardCss = " poc-active";
            }
            return
                $"pricing-option-card{(index > 0 && _subscriptionOptions != null && index < _subscriptionOptions.Count - 1 ? " poc-center-card" : "")}{activeCardCss}";
        }
    }
}
