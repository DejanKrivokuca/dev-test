using Ignyte.MOTB.DataAccess.Groups;
using Ignyte.MOTB.DataAccess.PaymentRecords;
using Ignyte.MOTB.DataAccess.Settings;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Stripe;
using Stripe.Checkout;
using static Ignyte.MOTB.RazorComponents.SharedClasses.Constants.StripeExtensions.Metadata;
using PaymentType = Ignyte.MOTB.DataAccess.PaymentRecords.PaymentType;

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
        private Guid? StripePlanKey { get; set; } = null;


        // 1. Prepare a lookup from subscription type to settings key
        private static readonly IReadOnlyDictionary<string, Guid> StripePlanKeyDictionary = new Dictionary<string, Guid>
        {
            [Constants.StripeExtensions.Type.Extended] = Constants.Settings.StripePlanExtendedYearlySubscriptionKey,
            [Constants.StripeExtensions.Type.Standard] = Constants.Settings.StripePlanStandardYearlySubscriptionKey,
            [Constants.StripeExtensions.Type.PerTournamentFee] = Constants.Settings.StripePlanStandardPerTournamentFeeKey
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
                        var groupIdString = GetMetadataValue(session, GroupIDKey);
                        var userIdString = GetMetadataValue(session, UserIDKey);
                        var tournamentIdListString = GetMetadataValue(session, TournamentIDListKey);
                        var subscriptionTypeString = GetMetadataValue(session, SubscriptionTypeKey);
                        var paymentTypeString = GetMetadataValue(session, PaymentTypeKey);

                        var tournamentIdList = new List<Guid>();
                        if (string.IsNullOrEmpty(tournamentIdListString) is false)
                        {
                            tournamentIdList = JsonConvert.DeserializeObject<List<Guid>>(tournamentIdListString);
                        }

                        var groupId = Guid.Parse(groupIdString);
                        var userId = Guid.Parse(userIdString);

                        var paymentType = string.IsNullOrEmpty(paymentTypeString) ? PaymentType.Unknown :
                            Enum.TryParse<PaymentType>(paymentTypeString, out var parsedType) ? parsedType :
                            PaymentType.Unknown;
                        var groupToUnlock = await _groupDal.FetchAsync(groupId);

                        var stripeId = session.Mode switch
                        {
                            "subscription" => session.SubscriptionId,
                            "payment" => session.Id, // For one-time payments, use the session ID directly
                            _ => session.Id
                        };
                        
                        if (StripePlanKeyDictionary.TryGetValue(subscriptionTypeString, out var settingsKey))
                        {
                            var setting = await _settingDal.FetchAsync(settingsKey);
                            if (setting?.Value != null && Guid.TryParse(setting?.Value, out var planId))
                            {
                                StripePlanKey = planId;
                            }
                            else
                            {
                                StripePlanKey = null;
                            }
                        }
                        else
                        {
                            StripePlanKey = null;
                        }

                        StripeConfiguration.ApiKey =
                            _configuration.GetValue<string>(Constants.Payment.Stripe.SecretKey);

                        SubscriptionItem? subscriptionItem = null;
                        if (paymentType == PaymentType.Subscription)
                        {
                            var service = new SubscriptionService();
                            var subscription = await service.GetAsync(session.SubscriptionId);

                            subscriptionItem = subscription.Items.First(item =>
                                item.Object.Equals(Constants.StripeExtensions.Object.SubscriptionItem));
                        }
                        
                        if (groupToUnlock != null)
                        {
                            if (tournamentIdList != null)
                            {
                                switch (paymentType)
                                {
                                    case PaymentType.Subscription:
                                    {
                                        groupToUnlock.SubscriptionTStripePlanKey = StripePlanKey;
                                        groupToUnlock.IsSubscriptionActive = true;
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

                                        await InsertPaymentRecord(userId, null, groupId, paymentType, stripeId, session, 1, subscriptionItem);
                                        break;
                                    }
                                    case PaymentType.OneTimeFee:
                                    {
                                        groupToUnlock.IsSubscriptionActive = false;
                                        groupToUnlock.IsExtendedSubscriptionActive = false;

                                        await _groupDal.UpdateAsync(groupToUnlock);

                                        foreach (var tournamentId in tournamentIdList)
                                        {
                                            await InsertPaymentRecord(userId, tournamentId, groupId, paymentType, stripeId, session, tournamentIdList.Count, subscriptionItem);
                                        }

                                        break;
                                    }
                                    case PaymentType.Unknown:
                                        break;
                                    default:
                                        throw new ArgumentOutOfRangeException();
                                }
                            }
                            else
                            {
                                _logger.LogError("TournamentIdList empty!!!");
                            }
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


        /// <summary>
        /// 
        /// </summary>
        /// <param name="session"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        private static string GetMetadataValue(Session session, string key)
        {
            return session.Metadata != null && session.Metadata.TryGetValue(key, out var value) ? value : "";
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="tournamentId"></param>
        /// <param name="groupId"></param>
        /// <param name="paymentType"></param>
        /// <param name="stripeId"></param>
        /// <param name="session"></param>
        /// <param name="count"></param>
        /// <param name="subscriptionItem"></param>
        /// <returns></returns>
        private async Task InsertPaymentRecord(Guid userId, Guid? tournamentId, Guid groupId, PaymentType paymentType,
            string stripeId, Session session, int count, SubscriptionItem? subscriptionItem)
        {
            var paymentRecord = new PaymentRecordDTO
            {
                TIdentityUserId = userId,
                TTournamentKey = tournamentId,
                TGroupKey = groupId,
                TStripePlanKey = StripePlanKey ?? Guid.Empty,
                PaymentType = paymentType,
                StripeId = stripeId,
                StripeStatus = session.Status,
                StripeAmount = session.AmountTotal is null
                    ? 0
                    : (session.AmountTotal.Value / 100m) / count,
                WasSuccess = session.Status.Equals(Constants.StripeExtensions.Status.Complete),
                DateTimePurchased = session.Created,
                SubscriptionValidTo = subscriptionItem?.CurrentPeriodEnd,
            };
            await _paymentRecordDal.InsertAsync(paymentRecord);
        }
    }
}
