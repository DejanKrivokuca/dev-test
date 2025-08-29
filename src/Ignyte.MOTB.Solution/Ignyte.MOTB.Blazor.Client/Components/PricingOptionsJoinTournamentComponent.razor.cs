using Ignyte.MOTB.Blazor.Client.Pages.Customer.Groups;
using Ignyte.MOTB.BusinessLayer.BracketSizes;
using Ignyte.MOTB.BusinessLayer.GameTypes;
using Ignyte.MOTB.BusinessLayer.Groups;
using Ignyte.MOTB.BusinessLayer.GroupToTournaments;
using Ignyte.MOTB.BusinessLayer.PaymentRecords;
using Ignyte.MOTB.BusinessLayer.Tournaments;
using Ignyte.MOTB.DataAccess.GroupToTournaments.Query;
using Ignyte.MOTB.DataAccess.PaymentRecords;
using Ignyte.MOTB.DataAccess.PaymentRecords.Query;
using Ignyte.MOTB.DataAccess.Tournaments.Query;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.QuickGrid;
using Microsoft.JSInterop;

using Newtonsoft.Json;

using Stripe;

using System.Collections.Generic;
using System.Net.WebSockets;

namespace Ignyte.MOTB.Blazor.Client.Components
{
    public partial class PricingOptionsJoinTournamentComponent : CustomComponentBase
    {
        [Parameter] public Guid? GroupKey { get; set; }
        [Parameter] public string SelectedPricing { get; set; } = Constants.StripeExtensions.Type.None;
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

        private List<Guid> _paidTournamentList = [];
        private List<Guid> _joinedTournamentList = [];

        private bool _tournamentSelected = false;
        private bool _gameTypeSelected = false;
        private bool _maxEntriesPerPlayerSelected = false;
        private int _validToDays = -1;
        private string _renderMode = "unknown";

        public PricingOptionsJoinTournamentComponent()
        {
            _subscriptionOptions = [];
            this.Http = new HttpClient();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tournamentKey"></param>
        /// <returns></returns>
        private async Task TournamentChanged(Guid tournamentKey)
        {
            var selectedTournament = _listTournaments.FirstOrDefault(t => t.Key == tournamentKey);
            if (selectedTournament != null)
            {
                vmGroupJoinToTournament.Model.TTournamentKey = tournamentKey;
                // Update game type list based on selected tournament
                _listGameTypes = GroupGameTypesForTournament(selectedTournament, _listGameTypesAll);
                StateHasChanged();

                _tournamentSelected = tournamentKey != Guid.Empty;
                SelectedTournamentKey = tournamentKey;
                await ValidSelectionChanged.InvokeAsync(GetValidSelectionState());
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="subscriptionOption"></param>
        /// <returns></returns>
        private async Task OnPricingChanged(SubscriptionOption subscriptionOption)
        {
            SelectedPricing = subscriptionOption?.SubscriptionType ?? Constants.StripeExtensions.Type.None;
            await vmGroupJoinToTournament.RefreshAsync(() => groupJoinToTournamentPortal.CreateAsync());
            _tournamentSelected = false;
            _gameTypeSelected = false;
            _maxEntriesPerPlayerSelected = false;

            await ValidSelectionChanged.InvokeAsync(GetValidSelectionState());
            await PricingChanged.InvokeAsync(SelectedPricing);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="gameTypeKey"></param>
        /// <returns></returns>
        private async Task GameTypeKeyChanged(Guid gameTypeKey)
        {
            vmGroupJoinToTournament.Model.TGameTypeKey = gameTypeKey;
            SelectedGameTypeKey = gameTypeKey;
            
            _gameTypeSelected = gameTypeKey != Guid.Empty;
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

            vmGroupJoinToTournament.ModelPropertyChanged += async (s, e) => await InvokeAsync(() => StateHasChanged());
            
            if (localRenderMode is RenderModes.WasmInteractive or RenderModes.ServerInteractive)
            {
                IsInteractive = true;
                await vmGroup.RefreshAsync(() => groupEditPortal.FetchAsync(GroupKey));
                _listGameTypesAll = (await gameTypeListPortal.FetchAsync()).ToList();
                _listGameTypes = (await gameTypeListPortal.FetchAsync()).ToList();

                var tournamentListQueryPageObject = new TournamentListQueryPageObject()
                {
                    IsOpenForNewEntriesSearchTerm = true
                };
                var tournamentListJsonData = JsonConvert.SerializeObject(tournamentListQueryPageObject);
                _listTournaments = (await tournamentListPortal.FetchAsync(tournamentListJsonData, "")).ToList();

                await FetchPaymentRecordListAsync();

                _paidTournamentList = vmPaymentRecordList.Model
                    .Where(pr => pr.TTournamentKey.HasValue && pr.PaymentType == PaymentType.OneTimeFee)
                    .Select(pr => pr.TTournamentKey!.Value).Distinct().ToList();

                var groupToTournamentCriteria = new GroupToTournamentListQueryPageObject()
                {
                    SortBy = string.Empty,
                    Take = int.MaxValue,
                    Skip = 0,
                    GroupKeySearchTerm = GroupKey ?? Guid.Empty,
                    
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
                
                _subscriptionOptions = await GetSubscriptionOptions(IsFreeOption);
                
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
            var returnState = false;
            if (IsSubscriptionStandard())
            {
                returnState = _tournamentSelected && _gameTypeSelected && _maxEntriesPerPlayerSelected ;
            }
            else
            {
                returnState = _tournamentSelected && _gameTypeSelected && _maxEntriesPerPlayerSelected && SelectedPricing != Constants.StripeExtensions.Type.None;
            }

            return returnState;
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="isFreeOption"></param>
        /// <returns></returns>
        private async Task<List<SubscriptionOption>> GetSubscriptionOptions(bool isFreeOption)
        {
            List<SubscriptionOption> returnValue = [];

            if (IsSubscriptionFree())
            {
                returnValue =
                [
                    new SubscriptionOption
                    {
                        PaymentOptionName = "Free",
                        Description =
                            $"Play for free in Official tournaments and public groups. Free private groups up to {GroupMaxFreeMembers} members",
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
            }

            if (IsOneTimeFee())
            {
                returnValue =
                [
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
            }

            if (GroupHasNoTournaments() && vmGroup.Model.NumberOfMembers > GroupMaxFreeMembers)
            {
                returnValue =
                [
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
            }

            if (IsSubscriptionStandard())
            {
                returnValue = [];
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
        /// Returns true if selected tournament does not exist in GroupToTournament list for current group
        /// </summary>
        /// <returns></returns>
        private bool IsNewTournament()
        {
            Guid? tournamentKey = vmGroupJoinToTournament.Model?.TTournamentKey;

            var returnValue = tournamentKey.HasValue &&
                              tournamentKey.Value != Guid.Empty &&
                              (_joinedTournamentList.Count == 0 ||
                               _joinedTournamentList.Contains(tournamentKey.Value) is false);
            return returnValue;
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
        private bool IsOneTimeFeePaid()
        {
            return vmGroup.Model.AllActiveTournamentsPaid && vmGroup.Model is { IsSubscriptionActive: false, IsExtendedSubscriptionActive: false };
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
        /// <param name="index"></param>
        /// <param name="subscriptionType"></param>
        /// <returns></returns>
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
