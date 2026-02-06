using Ignyte.MOTB.Blazor.Server.Services;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.AspNetCore.Mvc;
using Stripe;
using Stripe.Checkout;

namespace Ignyte.MOTB.Blazor.Server.Controllers
{
    [Route("api/[controller]")]
    public class StripeController : Controller
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<StripeController> _logger;
        private readonly IStripeService _stripeService;

        public StripeController(IConfiguration configuration, ILogger<StripeController> logger, IStripeService stripeService)
        {
            _configuration = configuration;
            _logger = logger;
            _stripeService = stripeService;
        }

        [HttpPost("webhooks")]
        public async Task<IActionResult> WebHooks()
        {
            var json = await new StreamReader(HttpContext.Request.Body).ReadToEndAsync();
            var secret = _configuration.GetValue<string>(Constants.Payment.Stripe.WebhookSecret);

            try
            {
                var stripeEvent = EventUtility.ConstructEvent(
                    json,
                    Request.Headers[Constants.StripeExtensions.Header.StripeSignature],
                    secret
                );

                if (stripeEvent.Type == EventTypes.CheckoutSessionCompleted)
                {
                    await _stripeService.HandleCheckoutSessionCompletedAsync(stripeEvent);
                }

                _logger.LogInformation("Stripe WebHook {EventType} {EventId}", stripeEvent.Type, stripeEvent.Id);

                return Ok();
            }
            catch (StripeException ex)
            {
                _logger.LogError("Exception on Stripe WebHook {ExceptionObject}", ex);
                return BadRequest();
            }
            catch (Exception ex)
            {
                _logger.LogError("Exception on Stripe WebHook {ExceptionObject}", ex);
                return BadRequest();
            }
        }

        [HttpGet("price/{priceId}")]
        public async Task<IActionResult> GetPrice(string priceId)
        {
            try
            {
                StripeConfiguration.ApiKey = _configuration.GetValue<string>(Constants.Payment.Stripe.SecretKey );
                var service = new PriceService();
                var subscriptionPrice = await service.GetAsync(priceId);

                return Ok(subscriptionPrice);
            }
            catch (StripeException ex)
            {
                _logger.LogError("Exception on Stripe WebHook {ExceptionObject}", ex);
                return BadRequest();
            }
        }
    }
}
