using Ignyte.MOTB.Blazor.Server.Services;
using Ignyte.MOTB.DataAccess.PaymentRecords;
using Ignyte.MOTB.RazorComponents.SharedClasses;

using Microsoft.AspNetCore.Components;

using Stripe;
using Stripe.Checkout;

namespace Ignyte.MOTB.Blazor.Server.Components.Pages.Customer.Payments
{
    public partial class StripePaymentStandardSubscription : CustomComponentBase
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

        private Price SubscriptionPrice { get; set; } = default!;

        private Guid? userId;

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

                userId = await GetUserId();
                if (GroupKey != null)
                {
                    await vmGroup.RefreshAsync(() => groupEditPortal.FetchAsync(GroupKey));
                    if (vmGroup.Exception != null)
                    {
                        Logger.LogError(vmGroup.Exception, "Failed to fetch group data.");
                        TNS.ShowError($"Failed to fetch group data: {vmGroup.Exception.Message}");
                        return;
                    }

                    if (vmGroup.Model != null)
                    {
                        userId = vmGroup.Model.LeaderTIdentityUserId;
                    }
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
                Metadata = BuildMetadata(),
                Mode = Constants.StripeExtensions.Mode.Subscription,
                // For Create: Use {CHECKOUT_SESSION_ID} placeholder - Stripe auto-replaces with actual session ID
                // For Edit: Use actual GroupKey since group already exists
                SuccessUrl = IsCreateOperation
                    ? domain + "customer/editgroup/checkout-success?session_id={CHECKOUT_SESSION_ID}&subscribed=true"
                    : domain + $"customer/editgroup/{GroupKey}?subscribed=true",
                CancelUrl = domain + "customer/OrderError"
            };
            var service = new SessionService();
            var session = await service.CreateAsync(options);
            NavigationManagerInstance.NavigateTo(session.Url);
        }

        /// <summary>
        /// Builds metadata dictionary for Stripe checkout session.
        /// Includes tournament data for EDIT operations with new tournament (upgrade scenario).
        /// </summary>
        private Dictionary<string, string> BuildMetadata()
        {
            var metadata = new Dictionary<string, string>
            {
                [Constants.StripeExtensions.Metadata.GroupIDKey] = $"{GroupKey}",
                [Constants.StripeExtensions.Metadata.GroupName] = $"{GroupName}",
                [Constants.StripeExtensions.Metadata.ShortGroupName] = $"{ShortGroupName}",
                [Constants.StripeExtensions.Metadata.UserIDKey] = $"{userId}",
                [Constants.StripeExtensions.Metadata.GroupOperation] = $"{(IsCreateOperation ? Constants.StripeExtensions.GroupOperations.Create : Constants.StripeExtensions.GroupOperations.Edit)}",
                [Constants.StripeExtensions.Metadata.SubscriptionTypeKey] = Constants.StripeExtensions.Type.Standard,
                [Constants.StripeExtensions.Metadata.TournamentIDListKey] = "",
                [Constants.StripeExtensions.Metadata.PaymentTypeKey] = nameof(PaymentType.Subscription),
            };

            // For EDIT operation with new tournament (upgrade scenario):
            // Include tournament data so webhook can create GroupToTournament after payment
            if (!IsCreateOperation && TournamentId.HasValue && TournamentId != Guid.Empty)
            {
                metadata[Constants.StripeExtensions.Metadata.TournamentIDKey] = $"{TournamentId}";
                metadata[Constants.StripeExtensions.Metadata.TGameTypeKey] = $"{GameTypeKey}";
                metadata[Constants.StripeExtensions.Metadata.MaxEntriesPerPlayer] = $"{MaxEntriesPerPlayer}";
            }

            return metadata;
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
