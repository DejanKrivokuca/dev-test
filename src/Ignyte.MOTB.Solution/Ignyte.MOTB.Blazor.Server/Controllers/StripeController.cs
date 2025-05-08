using Ignyte.MOTB.DataAccess.Groups;
using Ignyte.MOTB.DataAccess.PaymentRecords;
using Ignyte.MOTB.DataAccess.Settings;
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
        private readonly IGroupDal _groupDal;
        private readonly IPaymentRecordDal _paymentRecordDal;
        private readonly ISettingDal _settingDal;
        public Guid? StripePlanYearlySubscription { get; set; } = null;


        // 1. Prepare a lookup from subscription type to settings key
        private static readonly IReadOnlyDictionary<string, Guid> SubscriptionKeys = new Dictionary<string, Guid>
        {
            [Constants.StripeExtensions.Type.Extended] = Constants.Settings.StripePlanExtendedYearlySubscriptionKey,
            [Constants.StripeExtensions.Type.Standard] = Constants.Settings.StripePlanStandardYearlySubscriptionKey
        };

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
                var stripeEvent = EventUtility.ConstructEvent(
                    json,
                    Request.Headers[Constants.StripeExtensions.Header.StripeSignature],
                    secret
                );

                if (stripeEvent.Type == EventTypes.CheckoutSessionCompleted)
                {
                    var session = stripeEvent.Data.Object as Session;

                    if (session?.Metadata != null)
                    {
                        var groupIdString = session.Metadata[Constants.StripeExtensions.Metadata.GroupID];
                        var userIdString = session.Metadata[Constants.StripeExtensions.Metadata.UserID];
                        var subscriptionTypeString = session.Metadata[Constants.StripeExtensions.Metadata.SubscriptionType];

                        var stripeId = session.Mode switch
                        {
                            "subscription" => session.SubscriptionId,
                            _ => session.Id
                        };


                        if (SubscriptionKeys.TryGetValue(subscriptionTypeString, out var settingsKey))
                        {
                            var setting = await _settingDal.FetchAsync(settingsKey);
                            if (setting?.Value != null && Guid.TryParse(setting?.Value, out var planId))
                            {
                                StripePlanYearlySubscription = planId;
                            }
                            else
                            {
                                StripePlanYearlySubscription = null;
                            }
                        }
                        else
                        {
                            StripePlanYearlySubscription = null;
                        }

                        StripeConfiguration.ApiKey = _configuration.GetValue<string>(Constants.Payment.Stripe.SecretKey);
                        var service = new SubscriptionService();
                        var subscription = await service.GetAsync(session.SubscriptionId);

                        var subscriptionItem = subscription.Items.First(item => item.Object.Equals(Constants.StripeExtensions.Object.SubscriptionItem));

                        var groupId = Guid.Parse(groupIdString);
                        var userId = Guid.Parse(userIdString);

                        var groupToUnlock = await _groupDal.FetchAsync(groupId);

                        if (groupToUnlock != null)
                        {
                            groupToUnlock.IsSubscriptionActive = true;
                            groupToUnlock.SubscriptionTStripePlanKey = StripePlanYearlySubscription;

                            switch (subscriptionTypeString)
                            {
                                case Constants.StripeExtensions.Type.Standard:
                                    groupToUnlock.IsSubscriptionActive = true;
                                    groupToUnlock.IsExtendedSubscriptionActive = false;
                                    break;
                                case Constants.StripeExtensions.Type.Extended:
                                    groupToUnlock.IsSubscriptionActive = false;
                                    groupToUnlock.IsExtendedSubscriptionActive = true;
                                    break;
                            }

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
