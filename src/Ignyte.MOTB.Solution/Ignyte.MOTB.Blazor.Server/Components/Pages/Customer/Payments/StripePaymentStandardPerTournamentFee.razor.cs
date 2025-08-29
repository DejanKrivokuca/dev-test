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
        [Parameter] public Guid? GroupKey { get; set; }
        [Parameter][SupplyParameterFromQuery(Name = "tournament")] public Guid TournamentKey { get; set; } //New tournament to be joined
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

                await vmStripePlan.RefreshAsync(() => stripePlanPortal.FetchAsync(StripePlanStandardPerTournamentFee));
                if (vmStripePlan.Exception != null)
                {
                    Logger.LogError(vmStripePlan.Exception, "Failed to fetch data.");
                    TNS.ShowError($"Failed to fetch stripe plan data: {vmStripePlan.Exception.Message}");
                    return;
                }

                await FetchOneTimeFeePrice();

               _listOfElements =
                    vmActiveTournamentListForGroup.Model.Where(element => element.TTournamentKey != Guid.Empty).ToList();
                var activeTournamentList = _listOfElements.Select(x => x.TTournamentKey).Distinct().ToList();

                var paidTournamentList = vmPaymentRecordList.Model
                    .Where(pr => pr.TTournamentKey.HasValue && pr.PaymentType == PaymentType.OneTimeFee)
                    .Select(pr => pr.TTournamentKey!.Value).ToList();

                _unpaidActiveTournamentList = activeTournamentList
                    .Where(tid => paidTournamentList.Contains(tid) is false)
                    .ToList();

                if (!TournamentKey.Equals(Guid.Empty))
                {
                    if (!_unpaidActiveTournamentList.Contains(TournamentKey))
                    {
                        activeTournamentList.Add(TournamentKey);
                    }
                    await vmTournament.RefreshAsync(() => tournamentPortal.FetchAsync(TournamentKey));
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

            if (!TournamentKey.Equals(Guid.Empty) && !_unpaidActiveTournamentList.Contains(TournamentKey))
            {
                markupBuilder.Append($"<li class=\"list-group-item\">{_newTournamentName}</li>");
            }

            foreach (var tournamentKey in _unpaidActiveTournamentList)
            {
                var tournament = vmActiveTournamentListForGroup.Model.FirstOrDefault(element => element.TTournamentKey == tournamentKey);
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
        private MarkupString PreparePaidActiveMarkup()
        {
            StringBuilder markupBuilder = new StringBuilder();
            markupBuilder.Append("<ul class=\"list-group\">");
            foreach (var tournamentKey in _paidActiveTournamentList)
            {
                var tournament = vmActiveTournamentListForGroup.Model.FirstOrDefault(element => element.TTournamentKey == tournamentKey);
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
            foreach (var tournamentKey in _inactiveTournamentList)
            {
                var tournament = vmInactiveTournamentListForGroup.Model.FirstOrDefault(element => element.TTournamentKey == tournamentKey);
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

            var tournamentListJson = JsonConvert.SerializeObject(_unpaidActiveTournamentList);

            var domain = NavigationManagerInstance.BaseUri;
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
                Metadata = new Dictionary<string, string>
                {
                    [Constants.StripeExtensions.Metadata.GroupIDKey] = $"{GroupKey}",
                    [Constants.StripeExtensions.Metadata.UserIDKey] = $"{vmGroup.Model.LeaderTIdentityUserId}",
                    [Constants.StripeExtensions.Metadata.SubscriptionTypeKey] = Constants.StripeExtensions.Type.PerTournamentFee,
                    [Constants.StripeExtensions.Metadata.TournamentIDListKey] = tournamentListJson,
                    [Constants.StripeExtensions.Metadata.PaymentTypeKey] = nameof(PaymentType.OneTimeFee)
                },
                Mode = Constants.StripeExtensions.Mode.Payment,
                SuccessUrl = domain +
                             NavigationManagerInstance
                                 .GetUriWithQueryParameters($"customer/editgroup/{GroupKey}",
                                     new Dictionary<string, object?>
                                     {
                                         ["oneTimeFeePaid"] = true
                                     }),
                CancelUrl = domain + "customer/OrderError"
            };
            var service = new SessionService();
            var session = await service.CreateAsync(options);
            NavigationManagerInstance.NavigateTo(session.Url);
        }
    }
}
