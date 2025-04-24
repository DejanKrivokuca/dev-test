using System.Configuration;
using Ignyte.MOTB.DataAccess.Groups;
using Ignyte.MOTB.DataAccess.PaymentRecords;
using Ignyte.MOTB.DataAccess.Settings;
using Ignyte.MOTB.RazorComponents.SharedClasses;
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
        private readonly IPaymentRecordDal _paymentRecordDal;
        private readonly ISettingDal _settingDal;
        public Guid? StripePlanYearlySubscription { get; set; }

        public StripeController(IConfiguration configuration, ILogger<StripeController> logger, IGroupDal groupDal, IPaymentRecordDal paymentRecordDal, ISettingDal settingDal)
        {
            _configuration = configuration;
            _logger = logger;
            _groupDal = groupDal;
            _paymentRecordDal = paymentRecordDal;
            _settingDal = settingDal;
        }

        [HttpPost("webhooks")]
        public async Task<IActionResult> WebHooks()
        {
            var json = await new StreamReader(HttpContext.Request.Body).ReadToEndAsync();
            var secret = _configuration.GetValue<string>(Constants.Payment.Stripe.WebhookSecret);

            try
            {
                var settingValue =  await _settingDal.FetchAsync(Constants.Settings.StripePlanYearlySubscriptionKey);
                if (settingValue != null)
                {
                    try
                    {
                        StripePlanYearlySubscription = Guid.Parse(settingValue.Value);
                    }
                    catch (Exception)
                    {
                        StripePlanYearlySubscription = null;
                    }
                }

                var stripeEvent = EventUtility.ConstructEvent(
                    json,
                    Request.Headers[Constants.StripeExtensions.Header.StripeSignature],
                    secret
                );

                // Handle the checkout.session.completed event
                if (stripeEvent.Type == EventTypes.CheckoutSessionCompleted)
                {
                    var session = stripeEvent.Data.Object as Session;

                    if (session?.Metadata != null)
                    {
                        var groupIdString = session.Metadata[Constants.StripeExtensions.Metadata.GroupID];
                        var userIdString = session.Metadata[Constants.StripeExtensions.Metadata.UserID];

                        var stripeId = session.Mode switch
                        {
                            "subscription" => session.SubscriptionId,
                            _ => session.Id
                        };

                        StripeConfiguration.ApiKey = _configuration.GetValue<string>(Constants.Payment.Stripe.SecretKey);
                        var service = new SubscriptionService();
                        Subscription subscription = await service.GetAsync(session.SubscriptionId);

                        var subscriptionItem = subscription.Items.First(item => item.Object.Equals(Constants.StripeExtensions.Object.SubscriptionItem));

                        var groupId = Guid.Parse(groupIdString);
                        var userId = Guid.Parse(userIdString);

                        var groupToUnlock = await _groupDal.FetchAsync(groupId);

                        if (groupToUnlock != null)
                        {
                            groupToUnlock.IsSubscriptionActive = true;
                            groupToUnlock.SubscrptionTStripePlanKey = StripePlanYearlySubscription ?? Guid.Empty;
                            await _groupDal.UpdateAsync(groupToUnlock);

                            var paymentRecord = new PaymentRecordDTO
                            {
                                TIdentityUserId = userId,
                                TGroupKey = groupId,
                                TStripePlanKey = StripePlanYearlySubscription ?? Guid.Empty, 
                                StripeId = stripeId,
                                StripeStatus = session.Status,
                                StripeAmount = session.AmountTotal is null ? 0 : session.AmountTotal.Value / 100m,
                                WasSuccess = session.Status.Equals(Constants.StripeExtensions.Status.Complete),
                                DateTimePurchased = session.Created,
                                SubscriptionValidTo = subscriptionItem?.CurrentPeriodEnd,
                            };
                            await _paymentRecordDal.InsertAsync(paymentRecord);
                        }
                        else
                        {
                            _logger.LogError("Group to update is null!!!");
                        }
                    }
                    else
                    {
                        _logger.LogError("Stripe session is null!!!");
                    }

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
            var secret = _configuration.GetValue<string>(Constants.Payment.Stripe.WebhookSecret);

            try
            {
                // Initialize the Stripe API with your secret key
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
