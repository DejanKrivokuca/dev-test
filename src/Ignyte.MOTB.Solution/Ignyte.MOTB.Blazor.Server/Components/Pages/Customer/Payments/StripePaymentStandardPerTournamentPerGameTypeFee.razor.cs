using Ignyte.MOTB.BusinessLayer.GroupToTournaments;
using Ignyte.MOTB.DataAccess.GroupToTournaments.Query;
using Ignyte.MOTB.DataAccess.Groups;
using Ignyte.MOTB.DataAccess.PaymentRecords;
using Ignyte.MOTB.DataAccess.PaymentRecords.Query;
using Ignyte.MOTB.RazorComponents.SharedClasses;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.QuickGrid;

using Newtonsoft.Json;

using Stripe;
using Stripe.Checkout;

using System.Text;

namespace Ignyte.MOTB.Blazor.Server.Components.Pages.Customer.Payments
{
    /// <summary>
    /// Payment page for PerTournamentPerGameType fee model.
    /// Charges per tournament AND per game type combination.
    /// </summary>
    public partial class StripePaymentStandardPerTournamentPerGameTypeFee : CustomComponentBase
    {
        // Token parameter (Base64 encoded PaymentSessionData) - all data comes through this
        [Parameter][SupplyParameterFromQuery(Name = "d")] public string? DataToken { get; set; }

        // Properties populated from DataToken
        private int Operation { get; set; }
        private Guid? GroupKey { get; set; }
        private string? GroupName { get; set; }
        private string? ShortGroupName { get; set; }
        private Guid? TournamentId { get; set; }
        private Guid? GameTypeKey { get; set; }
        private int? MaxEntriesPerPlayer { get; set; }


        // CREATE = Operation == 2 (Constants.StripeExtensions.GroupOperations.Create)
        // EDIT = Operation == 1 (Constants.StripeExtensions.GroupOperations.Edit)
        private bool IsCreateOperation => Operation == Constants.StripeExtensions.GroupOperations.Create;

        private Price OneTimeFeePrice { get; set; } = default!;

        private int quantity = -1;
        private decimal? totalAmount = 0m;

        private IEnumerable<GroupToTournament> _listOfElements = default!;

        // For PerTournamentPerGameType, we track (TournamentKey, GameTypeKey) combinations
        private List<(Guid TournamentKey, Guid GameTypeKey)> _unpaidActiveList = [];
        private List<(Guid TournamentKey, Guid GameTypeKey)> _paidActiveList = [];
        private List<(Guid TournamentKey, Guid GameTypeKey)> _inactiveList = [];
        private List<UnpaidTournamentGameType>? _unpaidPairsFromToken;

        private string _newTournamentName = string.Empty;
        private string _newGameTypeName = string.Empty;

        protected override async Task OnInitializedAsync()
        {
            try
            {
                await base.OnInitializedAsync();
                // Every page _must_ initialize the state manager
                await StateManagerInstance.InitializeAsync();

                // Decode token - all payment data comes through this
                if (!string.IsNullOrEmpty(DataToken))
                {
                    var data = PaymentTokenHelper.Decode(DataToken);
                    if (data != null)
                    {
                        Operation = data.Operation;
                        GroupKey = data.GroupKey;
                        GroupName = data.GroupName;
                        ShortGroupName = data.ShortGroupName;
                        TournamentId = data.TournamentId;
                        GameTypeKey = data.GameTypeKey;
                        MaxEntriesPerPlayer = data.MaxEntriesPerPlayer;
                        _unpaidPairsFromToken = data.UnpaidPairs;
                    }
                    else
                    {
                        // Invalid token - redirect back
                        Logger.LogWarning("Invalid payment data token received.");
                        NavigationManagerInstance.NavigateTo("/customer/groups?error=invalid_data");
                        return;
                    }
                }
                else
                {
                    // No token provided - redirect back
                    Logger.LogWarning("No payment data token provided.");
                    NavigationManagerInstance.NavigateTo("/customer/groups?error=missing_data");
                    return;
                }

                // Fetch Stripe plan for PerTournamentPerGameType
                await vmStripePlan.RefreshAsync(() => stripePlanPortal.FetchAsync(StripePlanTournamentPerGameTypeFee));
                if (vmStripePlan.Exception != null)
                {
                    Logger.LogError(vmStripePlan.Exception, "Failed to fetch data.");
                    TNS.ShowError($"Failed to fetch stripe plan data: {vmStripePlan.Exception.Message}");
                    return;
                }

                await FetchOneTimeFeePrice();

                if (IsCreateOperation)
                {
                    // CREATE operation - group doesn't exist yet
                    // Just need to load the tournament and game type names for display
                    if (TournamentId.HasValue && TournamentId != Guid.Empty)
                    {
                        await vmTournament.RefreshAsync(() => tournamentPortal.FetchAsync(TournamentId.Value));
                        if (vmTournament.Exception != null)
                        {
                            Logger.LogError(vmTournament.Exception, "Failed to fetch tournament data.");
                            TNS.ShowError($"Failed to fetch tournament {vmTournament.Exception.Message}");
                        }
                        else
                        {
                            _newTournamentName = vmTournament.Model.Name;
                        }
                    }

                    if (GameTypeKey.HasValue && GameTypeKey != Guid.Empty)
                    {
                        await vmGameType.RefreshAsync(() => gameTypePortal.FetchAsync(GameTypeKey.Value));
                        if (vmGameType.Exception != null)
                        {
                            Logger.LogError(vmGameType.Exception, "Failed to fetch game mode data.");
                            TNS.ShowError($"Failed to fetch game type {vmGameType.Exception.Message}");
                        }
                        else
                        {
                            _newGameTypeName = vmGameType.Model.Name;
                        }
                    }

                    // For create operation, we have 1 tournament+gametype to pay for
                    _unpaidActiveList = [(TournamentId ?? Guid.Empty, GameTypeKey ?? Guid.Empty)];
                    quantity = 1;
                    totalAmount = (OneTimeFeePrice.UnitAmountDecimal * quantity) / 100;

                    StateHasChanged();
                    return;
                }

                // EDIT operation - existing logic for when group already exists
                await vmGroup.RefreshAsync(() => groupEditPortal.FetchAsync(GroupKey));
                if (vmGroup.Exception != null)
                {
                    Logger.LogError(vmGroup.Exception, "Failed to fetch group data.");
                    TNS.ShowError($"Failed to fetch group data: {vmGroup.Exception.Message}");
                    return;
                }
                await FetchPaymentRecordList();
                await FetchActiveTournamentsForGroup();
                await FetchInactiveTournamentsForGroup();

                _listOfElements =
                    vmActiveTournamentListForGroup.Model.Where(element => element.TTournamentKey != Guid.Empty).ToList();

                // Get all active (Tournament, GameType) combinations
                var activeList = _listOfElements
                    .Select(x => (x.TTournamentKey, x.TGameTypeKey))
                    .Distinct()
                    .ToList();

                // Get paid (Tournament, GameType) combinations via TGroupToTournamentKey
                var paidGroupToTournamentKeys = vmPaymentRecordList.Model
                    .Where(pr => pr.TGroupToTournamentKey.HasValue && pr.PaymentType == PaymentType.OneTimeFee)
                    .Select(pr => pr.TGroupToTournamentKey!.Value)
                    .ToList();

                // Find the (Tournament, GameType) pairs that correspond to paid GroupToTournament keys
                var paidPairs = _listOfElements
                    .Where(gtt => gtt.Key.HasValue && paidGroupToTournamentKeys.Contains(gtt.Key.Value))
                    .Select(gtt => (gtt.TTournamentKey, gtt.TGameTypeKey))
                    .Distinct()
                    .ToList();

                _unpaidActiveList = activeList
                    .Where(pair => !paidPairs.Contains(pair))
                    .ToList();

                // Use unpaid pairs from token if available (already populated from decoded token above)
                if (_unpaidPairsFromToken != null && _unpaidPairsFromToken.Count > 0)
                {
                    quantity = _unpaidPairsFromToken.Count;
                }

                // For EDIT operation with new tournament+gametype from token (not yet in DB)
                // Add the new combination to unpaid list so it gets included in quantity and payment
                if (TournamentId.HasValue && TournamentId != Guid.Empty &&
                    GameTypeKey.HasValue && GameTypeKey != Guid.Empty)
                {
                    var newPair = (TournamentId.Value, GameTypeKey.Value);
                    if (!_unpaidActiveList.Contains(newPair))
                    {
                        _unpaidActiveList.Add(newPair);
                        activeList.Add(newPair);
                    }

                    await vmTournament.RefreshAsync(() => tournamentPortal.FetchAsync(TournamentId.Value));
                    if (vmTournament.Exception != null)
                    {
                        Logger.LogError(vmTournament.Exception, "Failed to fetch tournament data.");
                        TNS.ShowError($"Failed to fetch tournament {vmTournament.Exception.Message}");
                    }
                    else
                    {
                        _newTournamentName = vmTournament.Model.Name;
                    }

                    await vmGameType.RefreshAsync(() => gameTypePortal.FetchAsync(GameTypeKey.Value));
                    if (vmGameType.Exception != null)
                    {
                        Logger.LogError(vmGameType.Exception, "Failed to fetch game mode data.");
                        TNS.ShowError($"Failed to fetch game type {vmGameType.Exception.Message}");
                    }
                    else
                    {
                        _newGameTypeName = vmGameType.Model.Name;
                    }
                }

                _paidActiveList = activeList
                    .Where(pair => paidPairs.Contains(pair))
                    .ToList();

                _inactiveList = vmInactiveTournamentListForGroup.Model
                    .Where(element => element.TTournamentKey != Guid.Empty)
                    .Select(x => (x.TTournamentKey, x.TGameTypeKey))
                    .Distinct()
                    .ToList();

                quantity = _unpaidActiveList.Count;
                totalAmount = (OneTimeFeePrice.UnitAmountDecimal * quantity) / 100;

                StateHasChanged();
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Initialization failed.");
                TNS.ShowError($"Initialization failed: {ex.Message}");
            }
        }

        /// <summary>
        /// Prepares markup for unpaid active tournament+gametype combinations
        /// </summary>
        private MarkupString PrepareUnpaidActiveMarkup()
        {
            StringBuilder markupBuilder = new StringBuilder();
            markupBuilder.Append("<ul class=\"list-group\">");

            // For Create operation, show the new tournament+gametype directly
            if (IsCreateOperation)
            {
                if (!string.IsNullOrEmpty(_newTournamentName) && !string.IsNullOrEmpty(_newGameTypeName))
                {
                    markupBuilder.Append($"<li class=\"list-group-item\">{_newTournamentName} - {_newGameTypeName}</li>");
                }
            }
            else
            {
                // Edit operation - first show the NEW tournament+gametype from token (if any)
                if (TournamentId.HasValue && TournamentId != Guid.Empty &&
                    GameTypeKey.HasValue && GameTypeKey != Guid.Empty &&
                    !string.IsNullOrEmpty(_newTournamentName) && !string.IsNullOrEmpty(_newGameTypeName))
                {
                    markupBuilder.Append($"<li class=\"list-group-item\">{_newTournamentName} - {_newGameTypeName}</li>");
                }

                // Then show other unpaid combinations from existing group data
                foreach (var (tournamentKey, gameTypeKey) in _unpaidActiveList)
                {
                    // Skip the new combination from token - already displayed above
                    if (TournamentId.HasValue && tournamentKey == TournamentId.Value &&
                        GameTypeKey.HasValue && gameTypeKey == GameTypeKey.Value)
                    {
                        continue;
                    }

                    var gtt = vmActiveTournamentListForGroup.Model?.FirstOrDefault(
                        element => element.TTournamentKey == tournamentKey && element.TGameTypeKey == gameTypeKey);
                    if (gtt != null)
                    {
                        markupBuilder.Append($"<li class=\"list-group-item\">{gtt.TournamentName} - {gtt.GameTypeName}</li>");
                    }
                }
            }

            markupBuilder.Append("</ul>");
            return markupBuilder.ToString().AsMarkup();
        }

        /// <summary>
        /// Prepares markup for paid active tournament+gametype combinations
        /// </summary>
        private MarkupString PreparePaidActiveMarkup()
        {
            StringBuilder markupBuilder = new StringBuilder();
            markupBuilder.Append("<ul class=\"list-group\">");

            foreach (var (tournamentKey, gameTypeKey) in _paidActiveList)
            {
                var gtt = vmActiveTournamentListForGroup.Model?.FirstOrDefault(
                    element => element.TTournamentKey == tournamentKey && element.TGameTypeKey == gameTypeKey);
                if (gtt != null)
                {
                    markupBuilder.Append($"<li class=\"list-group-item\">{gtt.TournamentName} - {gtt.GameTypeName}</li>");
                }
            }

            markupBuilder.Append("</ul>");
            return markupBuilder.ToString().AsMarkup();
        }

        /// <summary>
        /// Prepares markup for inactive tournament+gametype combinations
        /// </summary>
        private MarkupString PrepareInactiveMarkup()
        {
            StringBuilder markupBuilder = new StringBuilder();
            markupBuilder.Append("<ul class=\"list-group\">");

            foreach (var (tournamentKey, gameTypeKey) in _inactiveList)
            {
                var gtt = vmInactiveTournamentListForGroup.Model?.FirstOrDefault(
                    element => element.TTournamentKey == tournamentKey && element.TGameTypeKey == gameTypeKey);
                if (gtt != null)
                {
                    markupBuilder.Append($"<li class=\"list-group-item\">{gtt.TournamentName} - {gtt.GameTypeName}</li>");
                }
            }

            markupBuilder.Append("</ul>");
            return markupBuilder.ToString().AsMarkup();
        }

        /// <summary>
        /// Fetches the Stripe price for the PerTournamentPerGameType plan
        /// </summary>
        private async Task FetchOneTimeFeePrice()
        {
            StripeConfiguration.ApiKey = Configuration.GetValue<string>(Constants.Payment.Stripe.SecretKey);
            var service = new PriceService();
            OneTimeFeePrice = await service.GetAsync(vmStripePlan.Model.StripeKey);
        }

        /// <summary>
        /// Fetches payment records for the group
        /// </summary>
        private async Task FetchPaymentRecordList()
        {
            var paymentRecordListQueryPageObject = new PaymentRecordListQueryPageObject()
            {
                Skip = 0,
                Take = int.MaxValue,
                SortBy = "DateTimePurchased",
                SortDirection = SortDirection.Descending,
                UserIdSearchTerm = vmGroup.Model?.LeaderTIdentityUserId ?? Guid.Empty,
                GroupIdSearchTerm = vmGroup.Model?.Key ?? Guid.Empty,
                PaymentTypeSearchTerm = string.Empty
            };

            var jsonData = JsonConvert.SerializeObject(paymentRecordListQueryPageObject);
            await vmPaymentRecordList.RefreshAsync(() => paymentRecordListPortal.FetchAsync(jsonData, ""));
        }

        /// <summary>
        /// Fetches inactive tournaments for the group
        /// </summary>
        private async Task FetchInactiveTournamentsForGroup()
        {
            var inactiveTournamentListForGroupQueryPageObject = new GroupToTournamentListQueryPageObject()
            {
                Skip = 0,
                Take = int.MaxValue,
                GroupKeySearchTerm = GroupKey,
                EntryInputActiveSearchTerm = false
            };
            var jsonDatInactiveTournamentForGroup = JsonConvert.SerializeObject(inactiveTournamentListForGroupQueryPageObject);

            await vmInactiveTournamentListForGroup.RefreshAsync(() =>
                groupToTournamentListForGroupPortal.FetchAsync(jsonDatInactiveTournamentForGroup, ""));
        }

        /// <summary>
        /// Fetches active tournaments for the group
        /// </summary>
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
        /// Creates Stripe checkout session and navigates to payment
        /// </summary>
        private async Task Checkout()
        {
            Logger.LogInformation("Checking out for PerTournamentPerGameType!");

            var domain = NavigationManagerInstance.BaseUri;

            // Determine operation type and build metadata
            var groupOperation = IsCreateOperation
                ? Constants.StripeExtensions.GroupOperations.Create
                : Constants.StripeExtensions.GroupOperations.Edit;

            var metadata = new Dictionary<string, string>
            {
                [Constants.StripeExtensions.Metadata.GroupOperation] = $"{groupOperation}",
                [Constants.StripeExtensions.Metadata.SubscriptionTypeKey] = Constants.StripeExtensions.Type.PerTournamentPerGameTypeFee,
                [Constants.StripeExtensions.Metadata.PaymentTypeKey] = nameof(PaymentType.OneTimeFee)
            };

            string successUrl;

            if (IsCreateOperation)
            {
                // CREATE operation metadata
                var userId = await GetUserId();
                metadata[Constants.StripeExtensions.Metadata.GroupName] = GroupName ?? "";
                metadata[Constants.StripeExtensions.Metadata.ShortGroupName] = ShortGroupName ?? "";
                metadata[Constants.StripeExtensions.Metadata.UserIDKey] = $"{userId}";
                metadata[Constants.StripeExtensions.Metadata.TournamentIDKey] = $"{TournamentId}";
                metadata[Constants.StripeExtensions.Metadata.TGameTypeKey] = $"{GameTypeKey}";
                metadata[Constants.StripeExtensions.Metadata.MaxEntriesPerPlayer] = $"{MaxEntriesPerPlayer}";

                // For create: Use {CHECKOUT_SESSION_ID} placeholder - Stripe auto-replaces with actual session ID
                successUrl = domain + "customer/editgroup/checkout-success?session_id={CHECKOUT_SESSION_ID}&oneTimeFeePaid=true&paymentType=PerTournamentPerGameType";
            }
            else
            {
                // EDIT operation metadata - include data needed to create GroupToTournament in webhook
                metadata[Constants.StripeExtensions.Metadata.GroupIDKey] = $"{GroupKey}";
                metadata[Constants.StripeExtensions.Metadata.UserIDKey] = $"{vmGroup.Model.LeaderTIdentityUserId}";
                // Pass tournament+gametype data for GroupToTournament creation in webhook
                metadata[Constants.StripeExtensions.Metadata.TournamentIDKey] = $"{TournamentId}";
                metadata[Constants.StripeExtensions.Metadata.TGameTypeKey] = $"{GameTypeKey}";
                metadata[Constants.StripeExtensions.Metadata.MaxEntriesPerPlayer] = $"{MaxEntriesPerPlayer}";

                successUrl = domain +
                    NavigationManagerInstance
                        .GetUriWithQueryParameters($"customer/editgroup/{GroupKey}",
                            new Dictionary<string, object?>
                            {
                                ["oneTimeFeePaid"] = true,
                                ["paymentType"] = "PerTournamentPerGameType"
                            });
            }

            // Add all unpaid pairs to metadata with automatic chunking for Stripe limits
            // If _unpaidPairsFromToken is null, create a single pair for backward compatibility
            var pairsToSend = _unpaidPairsFromToken ?? new List<UnpaidTournamentGameType>
            {
                new()
                {
                    TournamentKey = TournamentId ?? Guid.Empty,
                    GameTypeKey = GameTypeKey ?? Guid.Empty,
                    MaxEntriesPerPlayer = MaxEntriesPerPlayer ?? 1,
                    ExistingGTTKey = null
                }
            };
            StripeMetadataHelper.AddUnpaidPairsToMetadata(metadata, pairsToSend);

            var options = new SessionCreateOptions
            {
                LineItems =
                [
                    new SessionLineItemOptions
                    {
                        Price = vmStripePlan.Model.StripeKey,
                        Quantity = quantity,
                    }
                ],
                Metadata = metadata,
                Mode = Constants.StripeExtensions.Mode.Payment,
                SuccessUrl = successUrl,
                CancelUrl = domain + "customer/OrderError"
            };
            var service = new SessionService();
            var session = await service.CreateAsync(options);
            NavigationManagerInstance.NavigateTo(session.Url);
        }

        /// <summary>
        /// Handles payment cancellation
        /// </summary>
        private void PaymentCancelled()
        {
            if (IsCreateOperation)
            {
                NavigationManagerInstance
                    .NavigateTo(
                        NavigationManagerInstance
                            .GetUriWithQueryParameters($"/customer/dashboard",
                                new Dictionary<string, object?>
                                {
                                    ["paymentCancelled"] = true,
                                    ["paymentType"] = "PerTournamentPerGameType"
                                }));
            }
            else
            {
                NavigationManagerInstance
                    .NavigateTo(
                        NavigationManagerInstance
                            .GetUriWithQueryParameters($"customer/editgroup/{GroupKey}",
                                new Dictionary<string, object?>
                                {
                                    ["paymentCancelled"] = true,
                                    ["paymentType"] = "PerTournamentPerGameType"
                                }));
            }
        }
    }
}
