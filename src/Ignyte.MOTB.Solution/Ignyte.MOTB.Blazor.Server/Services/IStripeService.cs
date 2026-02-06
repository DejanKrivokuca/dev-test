using Stripe;

namespace Ignyte.MOTB.Blazor.Server.Services
{
    public interface IStripeService
    {
        Task HandleCheckoutSessionCompletedAsync(Event stripeEvent);
    }
}
