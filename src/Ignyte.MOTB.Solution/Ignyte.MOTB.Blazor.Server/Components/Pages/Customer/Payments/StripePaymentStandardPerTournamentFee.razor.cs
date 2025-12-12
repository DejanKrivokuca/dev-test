using Ignyte.MOTB.BusinessLayer.GroupToTournaments;
using Ignyte.MOTB.DataAccess.GroupToTournaments.Query;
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
    public partial class StripePaymentStandardPerTournamentFee : CustomComponentBase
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
        private List<Guid> _unpaidActiveTournamentList = [];
        private List<Guid> _paidActiveTournamentList = [];
        private List<Guid> _inactiveTournamentList = [];
        private string _newTournamentName = string.Empty;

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

                // Fetch Stripe plan first (needed for both Create and Edit)
                await vmStripePlan.RefreshAsync(() => stripePlanPortal.FetchAsync(StripePlanStandardPerTournamentFee));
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
                    // Just need to load the tournament name for display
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

                    // For create operation, we have 1 tournament to pay for
                    _unpaidActiveTournamentList = new List<Guid> { TournamentId ?? Guid.Empty };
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
                var activeTournamentList = _listOfElements.Select(x => x.TTournamentKey).Distinct().ToList();

                var paidTournamentList = vmPaymentRecordList.Model
                    .Where(pr => pr.TTournamentKey.HasValue && pr.PaymentType == PaymentType.OneTimeFee)
                    .Select(pr => pr.TTournamentKey!.Value).ToList();

                _unpaidActiveTournamentList = activeTournamentList
                    .Where(tid => paidTournamentList.Contains(tid) is false)
                    .ToList();

                // For EDIT operation with new tournament from token (not yet in DB)
                // Add the new tournament to unpaid list so it gets included in quantity and payment
                if (TournamentId.HasValue && TournamentId != Guid.Empty)
                {
                    if (!_unpaidActiveTournamentList.Contains(TournamentId.Value))
                    {
                        _unpaidActiveTournamentList.Add(TournamentId.Value);  // Add to unpaid list for payment
                        activeTournamentList.Add(TournamentId.Value);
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
                }

                _paidActiveTournamentList = activeTournamentList
                    .Where(tid => paidTournamentList.Contains(tid))
                    .ToList();

                _inactiveTournamentList = vmInactiveTournamentListForGroup.Model
                    .Where(element => element.TTournamentKey != Guid.Empty)
                    .Select(x => x.TTournamentKey)
                    .Distinct()
                    .ToList();

                quantity = _unpaidActiveTournamentList.Distinct().Count();
                totalAmount = (OneTimeFeePrice.UnitAmountDecimal * quantity)/100;

                StateHasChanged();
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
        /// <returns></returns>
        private MarkupString PrepareUnpaidActiveMarkup()
        {
            StringBuilder markupBuilder = new StringBuilder();
            markupBuilder.Append("<ul class=\"list-group\">");

            // For Create operation, show the new tournament name directly (no existing group data)
            if (IsCreateOperation)
            {
                if (!string.IsNullOrEmpty(_newTournamentName))
                {
                    markupBuilder.Append($"<li class=\"list-group-item\">{_newTournamentName}</li>");
                }
            }
            else
            {
                // Edit operation - first show the NEW tournament from token (if any)
                // This tournament is not yet associated with the group in DB, so it won't be in vmActiveTournamentListForGroup
                if (TournamentId.HasValue && TournamentId != Guid.Empty && !string.IsNullOrEmpty(_newTournamentName))
                {
                    markupBuilder.Append($"<li class=\"list-group-item\">{_newTournamentName}</li>");
                }

                // Then show other unpaid tournaments from existing group data
                foreach (var tournamentKey in _unpaidActiveTournamentList)
                {
                    // Skip the new tournament from token - already displayed above
                    if (TournamentId.HasValue && tournamentKey == TournamentId.Value)
                    {
                        continue;
                    }

                    var tournament = vmActiveTournamentListForGroup.Model?.FirstOrDefault(element => element.TTournamentKey == tournamentKey);
                    if (tournament != null)
                    {
                        markupBuilder.Append($"<li class=\"list-group-item\">{tournament.TournamentName}</li>");
                    }
                }
            }

            markupBuilder.Append("</ul>");
            return markupBuilder.ToString().AsMarkup();
        }


        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private MarkupString PreparePaidActiveMarkup()
        {
            StringBuilder markupBuilder = new StringBuilder();
            markupBuilder.Append("<ul class=\"list-group\">");
            // For Create operation, _paidActiveTournamentList is empty so this won't iterate
            foreach (var tournamentKey in _paidActiveTournamentList)
            {
                var tournament = vmActiveTournamentListForGroup.Model?.FirstOrDefault(element => element.TTournamentKey == tournamentKey);
                if (tournament != null)
                {
                    markupBuilder.Append($"<li class=\"list-group-item\">{tournament.TournamentName}</li>");
                }
            }
            markupBuilder.Append("</ul>");
            return markupBuilder.ToString().AsMarkup();
        }


        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private MarkupString PrepareInactiveMarkup()
        {
            StringBuilder markupBuilder = new StringBuilder();
            markupBuilder.Append("<ul class=\"list-group\">");
            // For Create operation, _inactiveTournamentList is empty so this won't iterate
            foreach (var tournamentKey in _inactiveTournamentList)
            {
                var tournament = vmInactiveTournamentListForGroup.Model?.FirstOrDefault(element => element.TTournamentKey == tournamentKey);
                if (tournament != null)
                {
                    markupBuilder.Append($"<li class=\"list-group-item\">{tournament.TournamentName}</li>");
                }
            }
            markupBuilder.Append("</ul>");
            return markupBuilder.ToString().AsMarkup();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        private async Task FetchOneTimeFeePrice()
        {
            // Initialize the Stripe API with your secret key
            StripeConfiguration.ApiKey = Configuration.GetValue<string>(Constants.Payment.Stripe.SecretKey);
            var service = new PriceService();
            OneTimeFeePrice = await service.GetAsync(vmStripePlan.Model.StripeKey);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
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
        /// 
        /// </summary>
        /// <returns></returns>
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
        /// 
        /// </summary>
        /// <returns></returns>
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
        ///
        /// </summary>
        /// <returns></returns>
        private async Task Checkout()
        {
            Logger.LogInformation("checking out!");

            var domain = NavigationManagerInstance.BaseUri;

            // Determine operation type and build metadata
            var groupOperation = IsCreateOperation
                ? Constants.StripeExtensions.GroupOperations.Create
                : Constants.StripeExtensions.GroupOperations.Edit;

            var tournamentListJson = JsonConvert.SerializeObject(_unpaidActiveTournamentList);

            var metadata = new Dictionary<string, string>
            {
                [Constants.StripeExtensions.Metadata.GroupOperation] = $"{groupOperation}",
                [Constants.StripeExtensions.Metadata.SubscriptionTypeKey] = Constants.StripeExtensions.Type.PerTournamentFee,
                [Constants.StripeExtensions.Metadata.TournamentIDListKey] = tournamentListJson,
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
                successUrl = domain + "customer/editgroup/checkout-success?session_id={CHECKOUT_SESSION_ID}&oneTimeFeePaid=true";
            }
            else
            {
                // EDIT operation metadata - include data needed to create GroupToTournament in webhook
                metadata[Constants.StripeExtensions.Metadata.GroupIDKey] = $"{GroupKey}";
                metadata[Constants.StripeExtensions.Metadata.UserIDKey] = $"{vmGroup.Model.LeaderTIdentityUserId}";
                // Pass tournament data for GroupToTournament creation in webhook
                metadata[Constants.StripeExtensions.Metadata.TournamentIDKey] = $"{TournamentId}";
                metadata[Constants.StripeExtensions.Metadata.TGameTypeKey] = $"{GameTypeKey}";
                metadata[Constants.StripeExtensions.Metadata.MaxEntriesPerPlayer] = $"{MaxEntriesPerPlayer}";

                successUrl = domain +
                    NavigationManagerInstance
                        .GetUriWithQueryParameters($"customer/editgroup/{GroupKey}",
                            new Dictionary<string, object?>
                            {
                                ["oneTimeFeePaid"] = true
                            });
            }

            var options = new SessionCreateOptions
            {
                LineItems =
                [
                    new SessionLineItemOptions
                    {
                        // Provide the exact Price ID (for example, price_1234) of the product you want to sell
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
                                    ["paymentCancelled"] = true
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
                                    ["paymentCancelled"] = true
                                }));
            }
        }
    }
}
