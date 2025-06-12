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
        private List<Guid> _unpaidTournamentList = [];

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


                await vmGroupToTournamentListForGroup.RefreshAsync(() =>
                    groupToTournamentListForGroupPortal.FetchAsync(GroupKey));
                
                await vmStripePlan.RefreshAsync(() => stripePlanPortal.FetchAsync(StripePlanStandardPerTournamentFee));
                if (vmStripePlan.Exception != null)
                {
                    Logger.LogError(vmStripePlan.Exception, "Failed to fetch data.");
                    TNS.ShowError($"Failed to fetch stripe plan data: {vmStripePlan.Exception.Message}");
                    return;
                }

                // Initialize the Stripe API with your secret key
                StripeConfiguration.ApiKey = Configuration.GetValue<string>(Constants.Payment.Stripe.SecretKey);
                var service = new PriceService();
                OneTimeFeePrice = await service.GetAsync(vmStripePlan.Model.StripeKey);

                _listOfElements =
                    vmGroupToTournamentListForGroup.Model.Where(element => element.TTournamentKey != Guid.Empty).ToList();

                var paidTournamentList = vmPaymentRecordList.Model
                    .Where(pr => pr.TTournamentKey.HasValue && pr.PaymentType == PaymentType.OneTimeFee)
                    .Select(pr => pr.TTournamentKey!.Value).ToList();

                var tournamentList = _listOfElements.Select(x => x.TTournamentKey).Distinct().ToList();

                if (TournamentKey.Equals(Guid.Empty) is false)
                {
                    tournamentList.Add(TournamentKey); // Ensure the new tournament is included
                }

                _unpaidTournamentList = tournamentList
                    .Where(tid => paidTournamentList.Contains(tid) is false)
                    .ToList();

                quantity = _unpaidTournamentList.Distinct().Count();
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
        private async Task Checkout()
        {
            Logger.LogInformation("checking out!");

            var tournamentListJson = JsonConvert.SerializeObject(_unpaidTournamentList);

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
                                 .GetUriWithQueryParameters($"customer/jointournament/{GroupKey}",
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
