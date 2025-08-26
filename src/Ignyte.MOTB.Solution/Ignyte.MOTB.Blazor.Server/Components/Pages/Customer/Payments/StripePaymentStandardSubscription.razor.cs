using Ignyte.MOTB.DataAccess.PaymentRecords;
using Ignyte.MOTB.RazorComponents.SharedClasses;

using Microsoft.AspNetCore.Components;

using Stripe;
using Stripe.Checkout;

namespace Ignyte.MOTB.Blazor.Server.Components.Pages.Customer.Payments
{
    public partial class StripePaymentStandardSubscription : CustomComponentBase
    {
        [Parameter] public Guid? GroupKey { get; set; }
        private Price SubscriptionPrice { get; set; } = default!;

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

                await vmStripePlan.RefreshAsync(() => stripePlanPortal.FetchAsync(StripePlanStandardYearlySubscription));
                if (vmStripePlan.Exception != null)
                {
                    Logger.LogError(vmStripePlan.Exception, "Failed to fetch group data.");
                    TNS.ShowError($"Failed to fetch stripe plan data: {vmStripePlan.Exception.Message}");
                    return;
                }

                // Initialize the Stripe API with your secret key
                StripeConfiguration.ApiKey = Configuration.GetValue<string>(Constants.Payment.Stripe.SecretKey);
                var service = new PriceService();
                SubscriptionPrice = await service.GetAsync(vmStripePlan.Model.StripeKey);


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

            var domain = NavigationManagerInstance.BaseUri;
            var options = new SessionCreateOptions
            {
                LineItems = new List<SessionLineItemOptions>
                {
                    new()
                    {
                        // Provide the exact Price ID (for example, price_1234) of the product you want to sell
                        Price = vmStripePlan.Model.StripeKey,
                        Quantity = 1,
                    },
                },
                Metadata = new Dictionary<string, string>
                {
                    [Constants.StripeExtensions.Metadata.GroupIDKey] = $"{GroupKey}",
                    [Constants.StripeExtensions.Metadata.UserIDKey] = $"{vmGroup.Model.LeaderTIdentityUserId}",
                    [Constants.StripeExtensions.Metadata.SubscriptionTypeKey] = Constants.StripeExtensions.Type.Standard,
                    [Constants.StripeExtensions.Metadata.TournamentIDListKey] = "",
                    [Constants.StripeExtensions.Metadata.PaymentTypeKey] = nameof(PaymentType.Subscription),
                },
                Mode = Constants.StripeExtensions.Mode.Subscription,
                SuccessUrl = domain +
                             NavigationManagerInstance
                                 .GetUriWithQueryParameters($"customer/editgroup/{GroupKey}",
                                     new Dictionary<string, object?>
                                     {
                                         ["subscribed"] = true
                                     }),
                CancelUrl = domain + "customer/OrderError"
            };
            var service = new SessionService();
            var session = await service.CreateAsync(options);
            NavigationManagerInstance.NavigateTo(session.Url);
        }
    }
}
