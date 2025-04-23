using System.Configuration;
using Ignyte.MOTB.BusinessLayer.Entries;

using Ignyte.MOTB.DataAccess.Entries.Query;
using Ignyte.MOTB.RazorComponents.SharedClasses;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.DataProtection.KeyManagement;
using Microsoft.Identity.Client;

using Newtonsoft.Json;
using Stripe;
using Stripe.Checkout;

namespace Ignyte.MOTB.Blazor.Server.Components.Pages.Customer.Payments
{
    public partial class StripePayment : CustomComponentBase
    {
        [Parameter] public Guid? Key { get; set; }
        private Price SubscriptionPrice { get; set; } = default!;

        protected override async Task OnInitializedAsync()
        {
            try
            {
                await base.OnInitializedAsync();
                // Every page _must_ initialize the state manager
                await StateManagerInstance.InitializeAsync();

                // Initialize the Stripe API with your secret key
                StripeConfiguration.ApiKey = Configuration.GetValue<string>("Payment:Stripe:SecretKey");
                var service = new PriceService();
                SubscriptionPrice = await service.GetAsync(StripeGroupSubscriptionPrice);
                await vmGroup.RefreshAsync(() => groupEditPortal.FetchAsync(Key));
                if (vmGroup.Exception != null)
                {
                    Logger.LogError(vmGroup.Exception, "Failed to fetch group data.");
                    TNS.ShowError($"Failed to fetch group data: {vmGroup.Exception.Message}");
                    return;
                }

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
                        Price = StripeGroupSubscriptionPrice,
                        Quantity = 1,
                    },
                },
                ClientReferenceId = $"{Key}",
                Metadata = new Dictionary<string, string>
                {
                    ["GroupID"] = $"{Key}",
                    ["UserID"] = $"{vmGroup.Model.LeaderTIdentityUserId}"
                },
                Mode = "subscription",
                SuccessUrl = domain +
                             NavigationManagerInstance
                                 .GetUriWithQueryParameters($"customer/editgroup/{Key}",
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
