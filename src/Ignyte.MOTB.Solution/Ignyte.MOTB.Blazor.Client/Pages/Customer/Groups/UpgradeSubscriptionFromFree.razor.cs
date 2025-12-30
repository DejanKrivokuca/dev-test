using Ignyte.MOTB.Blazor.Client.Components;
using Ignyte.MOTB.Blazor.Client.Pages.Customer.Groups.Section;
using Ignyte.MOTB.BusinessLayer.Groups;
using Ignyte.MOTB.RazorComponents.RenderModeElements;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.AspNetCore.Components;

using Newtonsoft.Json;
using Stripe;

namespace Ignyte.MOTB.Blazor.Client.Pages.Customer.Groups
{
    public partial class UpgradeSubscriptionFromFree : CustomComponentBase
    {
        [Parameter] public Guid? GroupKey { get; set; }
        [Parameter] public List<Group> Groups { get; set; } = new List<Group>();
        [Parameter][SupplyParameterFromQuery(Name = "tournament")] public Guid TournamentKey { get; set; }

        private string _renderMode = "unknown";

        public HttpClient Http { get; set; }

        private string SelectedPricing { get; set; } = Constants.StripeExtensions.Type.Unlimited;

        public bool IsInteractive { get; set; }


        private List<SubscriptionOption> _subscriptionOptions;

        public UpgradeSubscriptionFromFree()
        {
            _subscriptionOptions = [];
            this.Http = new HttpClient();
        }

        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();
            await StateManagerInstance.InitializeAsync();

            _subscriptionOptions =
            [
                new SubscriptionOption
                {
                    SubscriptionType = Constants.StripeExtensions.Type.PerTournamentPerGameTypeFee,
                    MembersUpTo = -1,
                    Price = await GetPriceForSubscription(StripePlanTournamentPerGameTypeFee)
                },

                new SubscriptionOption
                {
                    SubscriptionType = Constants.StripeExtensions.Type.Unlimited,
                    MembersUpTo = GroupMaxStandardSubscriptionMembers,
                    Price = await GetPriceForSubscription(StripePlanUnlimitedSubscription)
                }
            ];

            var localRenderMode = RenderModeProviderInstance.GetRenderMode(this);
            _renderMode = localRenderMode.ToString();


            if (localRenderMode is RenderModes.WasmInteractive or RenderModes.ServerInteractive)
            {
                IsInteractive = true;
            }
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

                if (stripePlanKey == StripePlanTournamentPerGameTypeFee)
                {
                    return
                        $"<h5><sup><span class=\"sup-text\">{currencySign}</span></sup>{amountDecimal}/<sub><span class=\"sub-text\">Tournament Per Game Mode</span></sub></h5>".AsMarkup();
                }
                else
                {
                    return
                        $"<h5><sup><span class=\"sup-text\">{currencySign}</span></sup>{amountDecimal}/<sub><span class=\"sub-text\">Year</span></sub></h5>".AsMarkup();
                }

            }
            catch (Exception ex)
            {
                Logger.LogError("Failed to fetch group data.{ExceptionObject}", ex);
                TNS.ShowError($"Failed to fetch stripe plan data {ex.Message}");
                return Constants.StripeExtensions.StripePlanNotAvailable.AsMarkup();
            }
        }

        private Task UpgradeMethod()
        {
            try
            {
                switch (SelectedPricing)
                {
                    case Constants.StripeExtensions.Type.Free:
                        // free → just go to dashboard
                        NavigationManagerInstance.NavigateTo("/customer/dashboard");
                        break;

                    case Constants.StripeExtensions.Type.PerTournamentPerGameTypeFee:
                        // per-tournament-per-game-type-fee → checkout with Base64URL token
                        {
                            var paymentData = new PaymentSessionData
                            {
                                Type = PaymentDataType.TournamentPerGameType,
                                Operation = Constants.StripeExtensions.GroupOperations.Edit,
                                GroupKey = GroupKey,
                                TournamentId = TournamentKey == Guid.Empty ? null : TournamentKey
                            };
                            var token = PaymentTokenHelper.Encode(paymentData);
                            NavigationManagerInstance.NavigateTo($"/customer/stripePayment/PerTournamentPerGameType?d={token}");
                        }
                        break;

                    case Constants.StripeExtensions.Type.Unlimited:
                        // standard → subscription checkout with Base64URL token
                        {
                            var paymentData = new PaymentSessionData
                            {
                                Type = PaymentDataType.Subscription,
                                Operation = Constants.StripeExtensions.GroupOperations.Edit,
                                GroupKey = GroupKey
                            };
                            var token = PaymentTokenHelper.Encode(paymentData);
                            NavigationManagerInstance.NavigateTo($"/customer/stripePayment/Subscription?d={token}");
                        }
                        break;
                }

                Logger.LogInformation("Subscription successful.");
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error subscribing.");
                TNS.ShowError("An error occurred subscribing.");
            }

            return Task.CompletedTask;
        }
    }
}
