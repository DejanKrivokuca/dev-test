using Ignyte.MOTB.Blazor.Client.Pages.Customer.Groups;
using Ignyte.MOTB.BusinessLayer.BracketSizes;
using Ignyte.MOTB.BusinessLayer.GameTypes;
using Ignyte.MOTB.BusinessLayer.Groups;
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

using System.Collections.Generic;
using System.Net.WebSockets;
using Microsoft.Extensions.Localization;
using Ignyte.MOTB.Blazor.Client.Resources;

namespace Ignyte.MOTB.Blazor.Client.Components
{
    public partial class PricingOptionsCreateEditComponent : CustomComponentBase
    {
        [Parameter] public Guid? GroupKey { get; set; }
        [Parameter] public string SelectedPricing { get; set; } = Constants.StripeExtensions.Type.Free;
        [Parameter][SupplyParameterFromQuery(Name = "tournament")] public Guid TournamentKey { get; set; }
        [Parameter][SupplyParameterFromQuery(Name = "oneTimeFeePaid")] public bool OneTimeFeePaid { get; set; }
        [Parameter] public EventCallback<string> PricingChanged { get; set; }
        [Parameter] public EventCallback<bool> ValidSelectionChanged { get; set; }
        [Parameter] public bool IsFreeOption { get; set; } = false;
        [Parameter] public bool GroupInTournament { get; set; } = false;
        private string WarningMessage { get; set; } = "";
        public Guid? SelectedTournamentKey { get; set; }
        public Guid? SelectedGameTypeKey { get; set; }
        public int? MaxEntriesPerPlayer { get; set; }
        public HttpClient Http { get; set; }
        public bool IsInteractive { get; set; }

        private List<SubscriptionOption> _subscriptionOptions;
        private List<Tournament> _listTournaments = [];
        private List<GameType> _listGameTypes = [];
        private List<GameType> _listGameTypesAll = [];
        private List<TournamentPaid> _tournamentListWithPaymentStatus = [];
        private bool _showPerTournamentPricingNotification = false;

        private bool _tournamentSelected = false;
        private bool _gameTypeSelected = false;
        private bool _maxEntriesPerPlayerSelected = false;
        private int _validToDays = -1;
        private string _renderMode = "unknown";

        public PricingOptionsCreateEditComponent()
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
            
            _showPerTournamentPricingNotification = subscriptionOption?.SubscriptionType == Constants.StripeExtensions.Type.PerTournamentFee;
            
            if (subscriptionOption?.SubscriptionType == Constants.StripeExtensions.Type.PerTournamentFee && GroupHasNoTournaments())
            {

                await ValidSelectionChanged.InvokeAsync(GetValidSelectionState());
            }
            else
            {
                await ValidSelectionChanged.InvokeAsync(SelectedPricing != Constants.StripeExtensions.Type.None);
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

        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();
            await StateManagerInstance.InitializeAsync();


            var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
            _renderMode = localRenderMode.ToString();

            if (localRenderMode is RenderModes.WasmInteractive or RenderModes.ServerInteractive)
            {
                IsInteractive = true;
                _subscriptionOptions = await GetSubscriptionOptions(IsFreeOption);

                vmGroupJoinToTournament.ModelPropertyChanged += async (s, e) => await InvokeAsync(() => StateHasChanged());
                await vmGroup.RefreshAsync(() => groupEditPortal.FetchAsync(GroupKey));
                
                _listGameTypesAll = (await gameTypeListPortal.FetchAsync()).ToList();
                _listGameTypes = (await gameTypeListPortal.FetchAsync()).ToList();

                var tournamentListQueryPageObject = new TournamentListQueryPageObject()
                {
                    IsOpenForNewEntriesSearchTerm = true
                };
                var tournamentListJsonData = JsonConvert.SerializeObject(tournamentListQueryPageObject);
                _listTournaments = (await tournamentListPortal.FetchAsync(tournamentListJsonData, "")).ToList();

                var groupToTournamentCriteria = new GroupToTournamentListQueryPageObject()
                {
                    SortBy = string.Empty,
                    Take = int.MaxValue,
                    Skip = 0,
                    GroupKeySearchTerm = GroupKey ?? Guid.Empty
                };
                string mainJsonData = JsonConvert.SerializeObject(groupToTournamentCriteria);

                await vmGroupJoinToTournament.RefreshAsync(() => groupJoinToTournamentPortal.CreateAsync());

                SetModelDefaultValues(vmGroup.Model);

                // Remove tournaments that has no Group game type allowed
                _listTournaments.RemoveAll(t => GroupGameTypesForTournament(t, _listGameTypesAll).Count == 0);

                _listTournaments = _listTournaments.OrderBy(t => t.Name).ToList();

                if (GroupKey != null)
                {
                    await PaymentsInitialSetup();
                }
                
                //Initially none option is selected
                await ValidSelectionChanged.InvokeAsync(false);
            }
        }


        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private bool GetValidSelectionState()
        {
                return _tournamentSelected && _gameTypeSelected && _maxEntriesPerPlayerSelected;
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="isFreeOption"></param>
        /// <returns></returns>
        private async Task<List<SubscriptionOption>> GetSubscriptionOptions(bool isFreeOption)
        {
            List<SubscriptionOption> returnValue;
            
            if (isFreeOption)
            {
                returnValue =
                [
                    new SubscriptionOption
                    {
                        PaymentOptionName = Localizer["Pricing_SingleTournament"],
                        Description = Localizer["Pricing_SingleTournamentDescription"],
                        SubscriptionType = Constants.StripeExtensions.Type.PerTournamentFee,
                        MembersUpTo = -1,
                        Price = await GetPriceForSubscription(StripePlanStandardPerTournamentFee),
                        ActiveOptions =
                            [
                                Localizer["Pricing_OneSport"],
                                Localizer["Pricing_OneTournament"],
                                Localizer["Pricing_OneGameMode"],
                                Localizer["Pricing_UnlimitedMembers"]
                            ]
                    },

                    new SubscriptionOption
                    {
                        PaymentOptionName = Localizer["Pricing_Unlimited"],
                        Description = Localizer["Pricing_UnlimitedEverything"],
                        SubscriptionType = Constants.StripeExtensions.Type.Standard,
                        MembersUpTo = GroupMaxStandardSubscriptionMembers,
                        Price = await GetPriceForSubscription(StripePlanStandardYearlySubscription),
                        ActiveOptions =
                            [
                                Localizer["Pricing_AllSports"],
                                Localizer["Pricing_UnlimitedTournaments"],
                                Localizer["Pricing_AllGameTypes"],
                                Localizer["Pricing_UnlimitedMembers"]
                            ]
                    }
                ];
            }
            else
            {
                returnValue =
                [
                    new SubscriptionOption
                    {
                        PaymentOptionName = Localizer["Pricing_Free"],
                        Description = string.Format(Localizer["Pricing_FreeDescription"], GroupMaxFreeMembers),
                        SubscriptionType = Constants.StripeExtensions.Type.Free,
                        MembersUpTo = GroupMaxFreeMembers,
                        Price = await GetPriceForSubscription(),
                        ActiveOptions =
                            [
                                Localizer["Pricing_AllSports"],
                                Localizer["Pricing_AllTournaments"],
                                Localizer["Pricing_AllGameMode"],
                                string.Format(Localizer["Pricing_UpToMembers"], GroupMaxFreeMembers)
                            ]
                    },
                    new SubscriptionOption
                    {
                        PaymentOptionName = Localizer["Pricing_SingleTournament"],
                        Description = Localizer["Pricing_SingleTournamentDescription"],
                        SubscriptionType = Constants.StripeExtensions.Type.PerTournamentFee,
                        MembersUpTo = -1,
                        Price = await GetPriceForSubscription(StripePlanStandardPerTournamentFee),
                        ActiveOptions =
                            [
                                Localizer["Pricing_OneSport"],
                                Localizer["Pricing_OneTournament"],
                                Localizer["Pricing_OneGameMode"],
                                Localizer["Pricing_UnlimitedMembers"]
                            ]
                    },

                    new SubscriptionOption
                    {
                        PaymentOptionName = Localizer["Pricing_Unlimited"],
                        Description = Localizer["Pricing_UnlimitedEverything"],
                        SubscriptionType = Constants.StripeExtensions.Type.Standard,
                        MembersUpTo = GroupMaxStandardSubscriptionMembers,
                        Price = await GetPriceForSubscription(StripePlanStandardYearlySubscription),
                        ActiveOptions =
                            [
                                Localizer["Pricing_AllSports"],
                                Localizer["Pricing_UnlimitedTournaments"],
                                Localizer["Pricing_AllGameTypes"],
                                Localizer["Pricing_UnlimitedMembers"]
                            ]
                    }
                ];
            }

            return returnValue;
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
                    TNS.ShowError(Localizer["Error_FailedToFetchStripePlan"]);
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
                TNS.ShowError(string.Format(Localizer["Error_FailedToFetchStripePlanWithMessage"], ex.Message));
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
        /// Returns true if the group is a private group with free subscription.
        /// </summary>
        /// <returns></returns>
        private bool IsSubscriptionFree()
        {
            return vmGroup.Model.AllActiveTournamentsPaid is false &&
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

            return vmGroup.Model.AllActiveTournamentsPaid && vmGroup.Model is { IsSubscriptionActive: false, IsExtendedSubscriptionActive: false };
        }

        /// <summary>
        /// Returns true if the group is a private group with free subscription.
        /// </summary>
        /// <returns></returns>
        private bool GroupHasNoTournaments()
        {
            var hasNoTournaments = true;

            if (vmGroup.Model != null)
            {
                hasNoTournaments = vmGroup.Model.NumberOfTournaments < 1;
            }
            else
            {
                hasNoTournaments = true;
            }

            return hasNoTournaments;
        }

        /// <summary>
        /// Returns true if the group is a private group with free subscription.
        /// </summary>
        /// <returns></returns>
        private bool GroupHasNoActiveTournaments()
        {
            var hasNoActiveTournaments = true;
            if (vmGroup.Model != null)
            {
                hasNoActiveTournaments = vmGroup.Model.NumberOfActiveTournaments < 1;
            }
            else
            {
                hasNoActiveTournaments = true;
            }
            return hasNoActiveTournaments;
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
