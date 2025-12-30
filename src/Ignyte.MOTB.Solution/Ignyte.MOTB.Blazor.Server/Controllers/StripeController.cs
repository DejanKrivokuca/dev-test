using Ignyte.MOTB.DataAccess.Groups;
using Ignyte.MOTB.DataAccess.GroupToTournaments;
using Ignyte.MOTB.DataAccess.PaymentRecords;
using Ignyte.MOTB.DataAccess.Settings;
using Ignyte.MOTB.DataAccess.Users;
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
        private readonly IGroupToTournamentDal _groupToTournamentDal;
        private readonly IPaymentRecordDal _paymentRecordDal;
        private readonly ISettingDal _settingDal;
        private readonly IUserDal _userDal;
        private Guid? StripePlanKey { get; set; } = null;


        // 1. Prepare a lookup from subscription type to settings key
        private static readonly IReadOnlyDictionary<string, Guid> StripePlanKeyDictionary = new Dictionary<string, Guid>
        {
            [Constants.StripeExtensions.Type.Unlimited] = Constants.Settings.StripePlanUnlimitedSubscriptionKey,
            [Constants.StripeExtensions.Type.PerTournamentPerGameTypeFee] = Constants.Settings.StripePlanTournamentPerGameTypeFeeKey
        };

        public StripeController(IConfiguration configuration, ILogger<StripeController> logger, IGroupDal groupDal, IGroupToTournamentDal groupToTournamentDal, IPaymentRecordDal paymentRecordDal, ISettingDal settingDal, IUserDal userDal)
        {
            _configuration = configuration;
            _logger = logger;
            _groupDal = groupDal;
            _groupToTournamentDal = groupToTournamentDal;
            _paymentRecordDal = paymentRecordDal;
            _settingDal = settingDal;
            _userDal = userDal;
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
                        var groupNameString = GetMetadataValue(session, GroupName);
                        var shortGroupNameString = GetMetadataValue(session, ShortGroupName);
                        var groupOperationString = GetMetadataValue(session, GroupOperation);
                        var userIdString = GetMetadataValue(session, UserIDKey);
                        var tournamentIdListString = GetMetadataValue(session, TournamentIDListKey);
                        var tournamentIdString = GetMetadataValue(session, TournamentIDKey);
                        var gameTypeKeyString = GetMetadataValue(session, TGameTypeKey);
                        var maxEntriesPerPlayerString = GetMetadataValue(session, MaxEntriesPerPlayer);
                        var subscriptionTypeString = GetMetadataValue(session, SubscriptionTypeKey);
                        var paymentTypeString = GetMetadataValue(session, PaymentTypeKey);

                        var tournamentIdList = new List<Guid>();
                        if (string.IsNullOrEmpty(tournamentIdListString) is false)
                        {
                            tournamentIdList = JsonConvert.DeserializeObject<List<Guid>>(tournamentIdListString);
                        }

                        // Parse groupOperation and userId FIRST (before trying to parse GroupId)
                        var groupOperation = int.Parse(groupOperationString);
                        var userId = Guid.Parse(userIdString);

                        var paymentType = string.IsNullOrEmpty(paymentTypeString) ? PaymentType.Unknown :
                            Enum.TryParse<PaymentType>(paymentTypeString, out var parsedType) ? parsedType :
                            PaymentType.Unknown;

                        // Handle group based on operation type
                        GroupDTO? groupToUnlock = null;
                        Guid groupId = Guid.Empty;

                        if (groupOperation == Constants.StripeExtensions.GroupOperations.Edit)
                        {
                            // Edit existing group - parse GUID and fetch
                            groupId = Guid.Parse(groupIdString);
                            groupToUnlock = await _groupDal.FetchAsync(groupId);
                        }
                        else if (groupOperation == Constants.StripeExtensions.GroupOperations.Create)
                        {
                            // Get username for CreatedBy field
                            var user = await _userDal.FetchAsync(userId);
                            var createdByUsername = user?.Username ?? userId.ToString();


                            var newGroup = new GroupDTO
                            {
                                Name = groupNameString,
                                ShortName = shortGroupNameString,
                                IsPublic = false,
                                LeaderTIdentityUserId = userId,
                                SubscriptionTStripePlanKey = null, // Will be set during UpdateAsync after payment
                                IsOfficial = false,
                                IsSystem = false,
                                CreatedBy = createdByUsername
                            };

                            groupToUnlock = await _groupDal.InsertPrivateGroupAsync(newGroup);
                            groupId = groupToUnlock.Key ?? Guid.Empty;
                            _logger.LogInformation(
                                "Created new private group ({SubscriptionType}) {GroupName} with Key {GroupId} by {CreatedBy}",
                                subscriptionTypeString, groupNameString, groupId, createdByUsername);

                        }

                        // Always use session.Id (cs_*) for StripeId - enables post-checkout lookup
                        // Note: subscription.Id (sub_*) is still available via subscription object if needed for Stripe API calls
                        var stripeId = session.Id;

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
                                            case Constants.StripeExtensions.Type.Unlimited:
                                                groupToUnlock.IsSubscriptionActive = true;
                                                break;
                                        }

                                        await _groupDal.UpdateAsync(groupToUnlock);

                                        // For Unlimited EDIT with new tournament (upgrade scenario):
                                        // Create GroupToTournament AFTER payment is confirmed
                                        if (groupOperation == Constants.StripeExtensions.GroupOperations.Edit &&
                                            !string.IsNullOrEmpty(tournamentIdString) &&
                                            !string.IsNullOrEmpty(gameTypeKeyString) &&
                                            !string.IsNullOrEmpty(maxEntriesPerPlayerString))
                                        {
                                            var editTournamentId = Guid.Parse(tournamentIdString);
                                            var editGameTypeKey = Guid.Parse(gameTypeKeyString);
                                            var editMaxEntries = int.Parse(maxEntriesPerPlayerString);

                                            // Get username for CreatedBy field
                                            var user = await _userDal.FetchAsync(userId);
                                            var createdByUsername = user?.Username ?? userId.ToString();

                                            var groupToTournament = new GroupToTournamentDTO
                                            {
                                                TGroupKey = groupId,
                                                TTournamentKey = editTournamentId,
                                                TGameTypeKey = editGameTypeKey,
                                                MaxEntriesPerPlayer = editMaxEntries,
                                                CreatedBy = createdByUsername
                                            };

                                            await _groupToTournamentDal.InsertGroupToTournamentAsync(groupToTournament);
                                            _logger.LogInformation(
                                                "Created GroupToTournament for Unlimited upgrade: Group {GroupId}, Tournament {TournamentId}, by {CreatedBy}",
                                                groupId, editTournamentId, createdByUsername);
                                        }

                                        await InsertPaymentRecord(
                                            userId,
                                            null,
                                            null,
                                            groupId,
                                            paymentType,
                                            stripeId,
                                            session,
                                            1,
                                            subscriptionItem);
                                        break;
                                    }
                                    case PaymentType.OneTimeFee:
                                    {
                                        // PerTournamentPerGroupTypeFee doesn't use StripePlan subscription - set to null to avoid FK constraint error
                                        groupToUnlock.SubscriptionTStripePlanKey = null;

                                        await _groupDal.UpdateAsync(groupToUnlock);

                                        // Try to get unpaid pairs from new chunked metadata format
                                        var unpaidPairs = StripeMetadataHelper.GetUnpaidPairsFromMetadata(session.Metadata);

                                        if (unpaidPairs != null && unpaidPairs.Count > 0)
                                        {
                                            // NEW: Process ALL unpaid pairs from metadata
                                            var user = await _userDal.FetchAsync(userId);
                                            var createdByUsername = user?.Username ?? userId.ToString();

                                            _logger.LogInformation(
                                                "Processing {Count} unpaid tournament-gametype pairs for Group {GroupId}",
                                                unpaidPairs.Count, groupId);

                                            foreach (var pair in unpaidPairs)
                                            {
                                                Guid gttKey;

                                                if (pair.ExistingGTTKey.HasValue && pair.ExistingGTTKey.Value != Guid.Empty)
                                                {
                                                    // GTT already exists (was free join) - just use existing key
                                                    gttKey = pair.ExistingGTTKey.Value;
                                                    _logger.LogInformation(
                                                        "Using existing GTT {GTTKey} for Tournament {TournamentId}, GameType {GameTypeKey}",
                                                        gttKey, pair.TournamentKey, pair.GameTypeKey);
                                                }
                                                else
                                                {
                                                    // Create NEW GTT record
                                                    var groupToTournament = new GroupToTournamentDTO
                                                    {
                                                        TGroupKey = groupId,
                                                        TTournamentKey = pair.TournamentKey,
                                                        TGameTypeKey = pair.GameTypeKey,
                                                        MaxEntriesPerPlayer = pair.MaxEntriesPerPlayer,
                                                        CreatedBy = createdByUsername
                                                    };
                                                    var newGTT = await _groupToTournamentDal.InsertGroupToTournamentAsync(groupToTournament);
                                                    gttKey = newGTT.Key ?? Guid.Empty;
                                                    _logger.LogInformation(
                                                        "Created new GTT {GTTKey} for Tournament {TournamentId}, GameType {GameTypeKey}",
                                                        gttKey, pair.TournamentKey, pair.GameTypeKey);
                                                }

                                                // Create PaymentRecord for this GTT
                                                await InsertPaymentRecord(
                                                    userId,
                                                    pair.TournamentKey,
                                                    gttKey,
                                                    groupId,
                                                    paymentType,
                                                    stripeId,
                                                    session,
                                                    unpaidPairs.Count,
                                                    subscriptionItem);
                                            }
                                        }
                                        else
                                        {
                                            // BACKWARD COMPATIBILITY: Old single-tournament flow
                                            // For CREATE operation: GroupToTournamentKey is already set by InsertPrivateGroupJoinToTournamentAsync
                                            Guid? newGroupToTournamentKey = groupToUnlock.TGroupToTournamentKey;

                                            // For EDIT operation: Create GroupToTournament record AFTER payment is confirmed
                                            if (groupOperation == Constants.StripeExtensions.GroupOperations.Edit &&
                                                !string.IsNullOrEmpty(tournamentIdString) &&
                                                !string.IsNullOrEmpty(gameTypeKeyString) &&
                                                !string.IsNullOrEmpty(maxEntriesPerPlayerString))
                                            {
                                                var editTournamentId = Guid.Parse(tournamentIdString);
                                                var editGameTypeKey = Guid.Parse(gameTypeKeyString);
                                                var editMaxEntries = int.Parse(maxEntriesPerPlayerString);

                                                var user = await _userDal.FetchAsync(userId);
                                                var createdByUsername = user?.Username ?? userId.ToString();

                                                var groupToTournament = new GroupToTournamentDTO
                                                {
                                                    TGroupKey = groupId,
                                                    TTournamentKey = editTournamentId,
                                                    TGameTypeKey = editGameTypeKey,
                                                    MaxEntriesPerPlayer = editMaxEntries,
                                                    CreatedBy = createdByUsername
                                                };

                                                var newGTT = await _groupToTournamentDal.InsertGroupToTournamentAsync(groupToTournament);
                                                newGroupToTournamentKey = newGTT.Key;
                                                _logger.LogInformation(
                                                    "Created GroupToTournament for EDIT operation: Group {GroupId}, Tournament {TournamentId}, by {CreatedBy}",
                                                    groupId, editTournamentId, createdByUsername);
                                            }

                                            _logger.LogInformation(
                                                "PerTournamentPerGameTypeFee (legacy): Setting TGroupToTournamentKey={GTTKey} in payment record for Group {GroupId}",
                                                newGroupToTournamentKey, groupId);

                                            foreach (var tournamentId in tournamentIdList)
                                            {
                                                await InsertPaymentRecord(
                                                    userId,
                                                    tournamentId,
                                                    newGroupToTournamentKey,
                                                    groupId,
                                                    paymentType,
                                                    stripeId,
                                                    session,
                                                    tournamentIdList.Count,
                                                    subscriptionItem);
                                            }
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
        /// <param name="groupToTournamentKey"></param>
        /// <param name="groupId"></param>
        /// <param name="paymentType"></param>
        /// <param name="stripeId"></param>
        /// <param name="session"></param>
        /// <param name="count"></param>
        /// <param name="subscriptionItem"></param>
        /// <returns></returns>
        private async Task InsertPaymentRecord(
            Guid userId, 
            Guid? tournamentId,
            Guid? groupToTournamentKey,
            Guid groupId, 
            PaymentType paymentType,
            string stripeId, 
            Session session, 
            int count, 
            SubscriptionItem? subscriptionItem)
        {
            var paymentRecord = new PaymentRecordDTO
            {
                TIdentityUserId = userId,
                TTournamentKey = tournamentId,
                TGroupToTournamentKey = groupToTournamentKey,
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
