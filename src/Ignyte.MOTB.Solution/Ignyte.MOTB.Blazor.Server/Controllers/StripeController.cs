using Ignyte.MOTB.DataAccess.Groups;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Stripe;
using Stripe.Checkout;

namespace Ignyte.MOTB.Blazor.Server.Controllers
{
    [Route("api/[controller]")]
    public class StripeController : Controller
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<StripeController> _logger;
        private readonly IGroupDal _groupDal;

        public StripeController(IConfiguration configuration, ILogger<StripeController> logger, IGroupDal groupDal)
        {
            _configuration = configuration;
            _logger = logger;
            _groupDal = groupDal;
        }

        [HttpPost("webhooks")]
        public async Task<IActionResult> WebHooks()
        {
            var json = await new StreamReader(HttpContext.Request.Body).ReadToEndAsync();
            var secret = _configuration.GetValue<string>("Payment:Stripe:WebhookSecret");

            try
            {
                var stripeEvent = EventUtility.ConstructEvent(
                    json,
                    Request.Headers["Stripe-Signature"],
                    secret
                );

                // Handle the checkout.session.completed event
                if (stripeEvent.Type == EventTypes.CheckoutSessionCompleted)
                {
                    var session = stripeEvent.Data.Object as Session;
                    var options = new SessionGetOptions();
                    options.AddExpand("line_items");

                    var service = new SessionService();
                    // Retrieve the session. If you require line items in the response, you may include them by expanding line_items.
                    var sessionWithLineItems = await service.GetAsync(session?.Id, options);
                    StripeList<LineItem> lineItems = sessionWithLineItems.LineItems;
                    _logger.LogInformation("line Items {LineItems}", JsonConvert.SerializeObject(lineItems, Formatting.Indented, new JsonSerializerSettings{ MaxDepth = 5}));
                    _logger.LogInformation("client_reference_id: {ClientReferenceId}", sessionWithLineItems.ClientReferenceId);

                    var groupToUnlock = await _groupDal.FetchAsync(new Guid(sessionWithLineItems.ClientReferenceId));

                    groupToUnlock.IsSubscriptionActive = true;
                    await _groupDal.UpdateAsync(groupToUnlock);

                    // do something here based on the order's line items!
                }

                _logger.LogInformation("Stripe WebHook {EventType} {EventId}", stripeEvent.Type, stripeEvent.Id);

                return Ok();
            }
            catch (StripeException ex)
            {
                _logger.LogError("Exception on Stripe WebHook {ExceptionObject}", ex);
                return BadRequest();
            }
        }


        [HttpGet("price/{priceId}")]
        public async Task<IActionResult> GetPrice(string priceId)
        {
            var json = await new StreamReader(HttpContext.Request.Body).ReadToEndAsync();
            var secret = _configuration.GetValue<string>("Payment:Stripe:WebhookSecret");

            try
            {
                // Initialize the Stripe API with your secret key
                StripeConfiguration.ApiKey = _configuration.GetValue<string>("Payment:Stripe:SecretKey");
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
