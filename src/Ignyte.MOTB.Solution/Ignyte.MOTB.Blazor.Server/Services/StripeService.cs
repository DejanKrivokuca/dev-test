using Ignyte.MOTB.DataAccess.Groups;
using Ignyte.MOTB.DataAccess.GroupToTournaments;
using Ignyte.MOTB.DataAccess.PaymentRecords;
using Ignyte.MOTB.DataAccess.Settings;
using Ignyte.MOTB.DataAccess.Users;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Newtonsoft.Json;
using Stripe;
using Stripe.Checkout;
using static Ignyte.MOTB.RazorComponents.SharedClasses.Constants.StripeExtensions.Metadata;
using PaymentType = Ignyte.MOTB.DataAccess.PaymentRecords.PaymentType;

namespace Ignyte.MOTB.Blazor.Server.Services
{
    /// <summary>
    /// Handles Stripe webhook events for payment processing, including subscription and one-time fee flows.
    /// Manages group creation/update, payment record insertion, and GroupToTournament associations.
    /// </summary>
    public class StripeService : IStripeService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<StripeService> _logger;
        private readonly IGroupDal _groupDal;
        private readonly IGroupToTournamentDal _groupToTournamentDal;
        private readonly IPaymentRecordDal _paymentRecordDal;
        private readonly ISettingDal _settingDal;
        private readonly IUserDal _userDal;

        // 1. Prepare a lookup from subscription type to settings key
        private static readonly IReadOnlyDictionary<string, Guid> StripePlanKeyDictionary = new Dictionary<string, Guid>
        {
            [Constants.StripeExtensions.Type.Unlimited] = Constants.Settings.StripePlanUnlimitedSubscriptionKey,
            [Constants.StripeExtensions.Type.PerTournamentPerGameTypeFee] = Constants.Settings.StripePlanTournamentPerGameTypeFeeKey
        };

        private sealed record CheckoutContext
        {
            public required Guid UserId { get; init; }
            public required int GroupOperation { get; init; }
            public required PaymentType PaymentType { get; init; }
            public required string StripeId { get; init; }
            public required string SubscriptionType { get; init; }
            public required Session Session { get; init; }
            public Guid? TournamentId { get; init; }
            public Guid? GameTypeKey { get; init; }
            public int? MaxEntriesPerPlayer { get; init; }
            public List<Guid> TournamentIdList { get; init; } = [];
            public string GroupIdString { get; init; } = "";
            public string GroupName { get; init; } = "";
            public string ShortGroupName { get; init; } = "";
            public bool IsEditWithTournament =>
                GroupOperation == Constants.StripeExtensions.GroupOperations.Edit
                && TournamentId.HasValue && GameTypeKey.HasValue && MaxEntriesPerPlayer.HasValue;
        }

        public StripeService(IConfiguration configuration, ILogger<StripeService> logger, IGroupDal groupDal, IGroupToTournamentDal groupToTournamentDal, IPaymentRecordDal paymentRecordDal, ISettingDal settingDal, IUserDal userDal)
        {
            _configuration = configuration;
            _logger = logger;
            _groupDal = groupDal;
            _groupToTournamentDal = groupToTournamentDal;
            _paymentRecordDal = paymentRecordDal;
            _settingDal = settingDal;
            _userDal = userDal;
        }

        /// <summary>
        /// Entry point for the Stripe <c>checkout.session.completed</c> webhook event.
        /// Parses session metadata, resolves the target group, and delegates to the appropriate
        /// payment handler based on <see cref="PaymentType"/> (Subscription or OneTimeFee).
        /// </summary>
        /// <param name="stripeEvent">The Stripe webhook event containing the completed checkout session.</param>
        public async Task HandleCheckoutSessionCompletedAsync(Event stripeEvent)
        {
            var session = stripeEvent.Data.Object as Session;
            var ctx = ParseCheckoutContext(session);
            if (ctx is null)
                return;

            var (groupToUnlock, groupId) = await ResolveGroupAsync(ctx);
            if (groupToUnlock is null)
            {
                _logger.LogError("Group to update is null!!!");
                return;
            }

            var stripePlanKey = await ResolveStripePlanKeyAsync(ctx.SubscriptionType);
            var subscriptionItem = await FetchSubscriptionItemAsync(ctx.PaymentType, ctx.Session);

            if (ctx.TournamentIdList is null)
            {
                _logger.LogError("TournamentIdList empty!!!");
                return;
            }

            switch (ctx.PaymentType)
            {
                case PaymentType.Subscription:
                    await HandleSubscriptionPaymentAsync(ctx, groupToUnlock, groupId, stripePlanKey, subscriptionItem);
                    break;
                case PaymentType.OneTimeFee:
                    await HandleOneTimeFeePaymentAsync(ctx, groupToUnlock, groupId, stripePlanKey, subscriptionItem);
                    break;
                case PaymentType.Unknown:
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        /// <summary>
        /// Extracts and validates all metadata fields from a Stripe checkout session into a <see cref="CheckoutContext"/>.
        /// Returns <c>null</c> if the session or its metadata is missing.
        /// </summary>
        /// <param name="session">The Stripe checkout session to parse.</param>
        /// <returns>A populated <see cref="CheckoutContext"/>, or <c>null</c> if the session is invalid.</returns>
        private CheckoutContext? ParseCheckoutContext(Session? session)
        {
            if (session?.Metadata is null)
            {
                _logger.LogError("Stripe session is null!!!");
                return null;
            }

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

            // Always use session.Id (cs_*) for StripeId - enables post-checkout lookup
            // Note: subscription.Id (sub_*) is still available via subscription object if needed for Stripe API calls
            var stripeId = session.Id;

            return new CheckoutContext
            {
                UserId = userId,
                GroupOperation = groupOperation,
                PaymentType = paymentType,
                StripeId = stripeId,
                SubscriptionType = subscriptionTypeString,
                Session = session,
                TournamentId = string.IsNullOrEmpty(tournamentIdString) ? null : Guid.Parse(tournamentIdString),
                GameTypeKey = string.IsNullOrEmpty(gameTypeKeyString) ? null : Guid.Parse(gameTypeKeyString),
                MaxEntriesPerPlayer = string.IsNullOrEmpty(maxEntriesPerPlayerString) ? null : int.Parse(maxEntriesPerPlayerString),
                TournamentIdList = tournamentIdList ?? [],
                GroupIdString = groupIdString,
                GroupName = groupNameString,
                ShortGroupName = shortGroupNameString,
            };
        }

        /// <summary>
        /// Resolves the target group for the checkout. For Edit operations, fetches the existing group.
        /// For Create operations, inserts a new private group with the requesting user as leader.
        /// </summary>
        /// <param name="ctx">The checkout context containing group operation type and metadata.</param>
        /// <returns>A tuple of the resolved group DTO (or <c>null</c> if not found) and its key.</returns>
        private async Task<(GroupDTO?, Guid)> ResolveGroupAsync(CheckoutContext ctx)
        {
            GroupDTO? groupToUnlock = null;
            var groupId = Guid.Empty;

            if (ctx.GroupOperation == Constants.StripeExtensions.GroupOperations.Edit)
            {
                // Edit existing group - parse GUID and fetch
                groupId = Guid.Parse(ctx.GroupIdString);
                groupToUnlock = await _groupDal.FetchAsync(groupId);
            }
            else if (ctx.GroupOperation == Constants.StripeExtensions.GroupOperations.Create)
            {
                // Get username for CreatedBy field
                var user = await _userDal.FetchAsync(ctx.UserId);
                var createdByUsername = user?.Username ?? ctx.UserId.ToString();

                var newGroup = new GroupDTO
                {
                    Name = ctx.GroupName,
                    ShortName = ctx.ShortGroupName,
                    IsPublic = false,
                    LeaderTIdentityUserId = ctx.UserId,
                    SubscriptionTStripePlanKey = null, // Will be set during UpdateAsync after payment
                    IsOfficial = false,
                    IsSystem = false,
                    CreatedBy = createdByUsername
                };

                groupToUnlock = await _groupDal.InsertPrivateGroupAsync(newGroup);
                groupId = groupToUnlock.Key ?? Guid.Empty;
                _logger.LogInformation(
                    "Created new private group ({SubscriptionType}) {GroupName} with Key {GroupId} by {CreatedBy}",
                    ctx.SubscriptionType, ctx.GroupName, groupId, createdByUsername);
            }

            return (groupToUnlock, groupId);
        }

        /// <summary>
        /// Looks up the Stripe plan key (GUID) for the given subscription type by reading from application settings.
        /// </summary>
        /// <param name="subscriptionType">The subscription type string (e.g., Unlimited, PerTournamentPerGameTypeFee).</param>
        /// <returns>The Stripe plan key GUID, or <c>null</c> if the type is unrecognized or the setting is missing.</returns>
        private async Task<Guid?> ResolveStripePlanKeyAsync(string subscriptionType)
        {
            if (StripePlanKeyDictionary.TryGetValue(subscriptionType, out var settingsKey))
            {
                var setting = await _settingDal.FetchAsync(settingsKey);
                if (setting?.Value != null && Guid.TryParse(setting?.Value, out var planId))
                {
                    return planId;
                }

                return null;
            }

            return null;
        }

        /// <summary>
        /// Fetches the Stripe subscription item for a subscription payment. Configures the Stripe API key
        /// and retrieves the subscription item matching the <c>subscription_item</c> object type.
        /// Returns <c>null</c> for non-subscription payments, if no matching item is found, or on API failure.
        /// </summary>
        /// <param name="paymentType">The payment type; only <see cref="PaymentType.Subscription"/> triggers a fetch.</param>
        /// <param name="session">The Stripe checkout session containing the subscription ID.</param>
        /// <returns>The matching <see cref="SubscriptionItem"/>, or <c>null</c> if not applicable or unavailable.</returns>
        private async Task<SubscriptionItem?> FetchSubscriptionItemAsync(PaymentType paymentType, Session session)
        {
            StripeConfiguration.ApiKey =
                _configuration.GetValue<string>(Constants.Payment.Stripe.SecretKey);

            SubscriptionItem? subscriptionItem = null;
            if (paymentType == PaymentType.Subscription)
            {
                try
                {
                    var service = new SubscriptionService();
                    var subscription = await service.GetAsync(session.SubscriptionId);

                    subscriptionItem = subscription.Items.FirstOrDefault(item =>
                        item.Object.Equals(Constants.StripeExtensions.Object.SubscriptionItem));

                    if (subscriptionItem is null)
                    {
                        _logger.LogWarning(
                            "No subscription item found for SubscriptionId {SubscriptionId} on session {SessionId}",
                            session.SubscriptionId, session.Id);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex,
                        "Failed to fetch subscription item for SubscriptionId {SubscriptionId} on session {SessionId}",
                        session.SubscriptionId, session.Id);
                }
            }

            return subscriptionItem;
        }

        /// <summary>
        /// Handles the Unlimited subscription payment flow. Inserts the payment record (with a fallback
        /// for <c>SubscriptionValidTo</c> if the subscription item is unavailable) <b>before</b> updating
        /// the group's <c>SubscriptionTStripePlanKey</c> to prevent inconsistent state.
        /// Optionally creates a GroupToTournament record for upgrade scenarios.
        /// </summary>
        /// <param name="ctx">The checkout context with user, group, and session details.</param>
        /// <param name="groupToUnlock">The group DTO to update with the subscription plan key.</param>
        /// <param name="groupId">The group's unique identifier.</param>
        /// <param name="stripePlanKey">The resolved Stripe plan key to assign to the group.</param>
        /// <param name="subscriptionItem">The Stripe subscription item (may be <c>null</c> if fetch failed).</param>
        private async Task HandleSubscriptionPaymentAsync(
            CheckoutContext ctx,
            GroupDTO groupToUnlock,
            Guid groupId,
            Guid? stripePlanKey,
            SubscriptionItem? subscriptionItem)
        {
            // Fallback: if subscriptionItem is null, resolve SubscriptionValidTo from the subscription's first item
            var subscriptionValidTo = subscriptionItem?.CurrentPeriodEnd;
            if (subscriptionValidTo is null && !string.IsNullOrEmpty(ctx.Session.SubscriptionId))
            {
                _logger.LogWarning(
                    "SubscriptionItem was null for session {SessionId}; falling back to first subscription item's CurrentPeriodEnd",
                    ctx.Session.Id);
                var subscriptionService = new SubscriptionService();
                var subscription = await subscriptionService.GetAsync(ctx.Session.SubscriptionId);
                subscriptionValidTo = subscription.Items?.Data?.FirstOrDefault()?.CurrentPeriodEnd;
            }

            if (subscriptionValidTo is null)
            {
                _logger.LogWarning(
                    "SubscriptionValidTo is null for session {SessionId}. Payment record will have no expiry date.",
                    ctx.Session.Id);
            }

            // Insert payment record BEFORE updating group to avoid inconsistent state.
            // If this fails, the group still has its old SubscriptionTStripePlanKey (safe state).
            await InsertPaymentRecord(
                ctx.UserId,
                null,
                null,
                groupId,
                ctx.PaymentType,
                ctx.StripeId,
                ctx.Session,
                1,
                subscriptionValidTo,
                stripePlanKey);

            groupToUnlock.SubscriptionTStripePlanKey = stripePlanKey;
            groupToUnlock.IsSubscriptionActive = true;
            switch (ctx.SubscriptionType)
            {
                case Constants.StripeExtensions.Type.Unlimited:
                    groupToUnlock.IsSubscriptionActive = true;
                    break;
            }

            await _groupDal.UpdateAsync(groupToUnlock);

            // For Unlimited EDIT with new tournament (upgrade scenario):
            // Create GroupToTournament AFTER payment is confirmed
            if (ctx.IsEditWithTournament)
            {
                var newGTT = await CreateGroupToTournamentForEditAsync(ctx, groupId);
                _logger.LogInformation(
                    "Created GroupToTournament for Unlimited upgrade: Group {GroupId}, Tournament {TournamentId}, by {CreatedBy}",
                    groupId, ctx.TournamentId!.Value, newGTT.CreatedBy);
            }
        }

        /// <summary>
        /// Handles the per-tournament one-time fee payment flow. Processes unpaid tournament-gametype pairs
        /// from session metadata (or falls back to legacy single-tournament flow), creating GroupToTournament
        /// records and payment records for each. Updates the group <b>after</b> all payment records are inserted
        /// to prevent inconsistent state. Sets <c>SubscriptionTStripePlanKey</c> to <c>null</c> since
        /// per-tournament fees don't use subscriptions.
        /// </summary>
        /// <param name="ctx">The checkout context with user, group, and session details.</param>
        /// <param name="groupToUnlock">The group DTO to update after payment processing.</param>
        /// <param name="groupId">The group's unique identifier.</param>
        /// <param name="stripePlanKey">The resolved Stripe plan key (unused for one-time fees).</param>
        /// <param name="subscriptionItem">The Stripe subscription item (typically <c>null</c> for one-time fees).</param>
        private async Task HandleOneTimeFeePaymentAsync(
            CheckoutContext ctx,
            GroupDTO groupToUnlock,
            Guid groupId,
            Guid? stripePlanKey,
            SubscriptionItem? subscriptionItem)
        {
            // Try to get unpaid pairs from new chunked metadata format
            var unpaidPairs = StripeMetadataHelper.GetUnpaidPairsFromMetadata(ctx.Session.Metadata);

            if (unpaidPairs != null && unpaidPairs.Count > 0)
            {
                // NEW: Process ALL unpaid pairs from metadata
                var user = await _userDal.FetchAsync(ctx.UserId);
                var createdByUsername = user?.Username ?? ctx.UserId.ToString();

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
                        ctx.UserId,
                        pair.TournamentKey,
                        gttKey,
                        groupId,
                        ctx.PaymentType,
                        ctx.StripeId,
                        ctx.Session,
                        unpaidPairs.Count,
                        subscriptionItem?.CurrentPeriodEnd,
                        stripePlanKey);
                }
            }
            else
            {
                // BACKWARD COMPATIBILITY: Old single-tournament flow
                // For CREATE operation: GroupToTournamentKey is already set by InsertPrivateGroupJoinToTournamentAsync
                Guid? newGroupToTournamentKey = groupToUnlock.TGroupToTournamentKey;

                // For EDIT operation: Create GroupToTournament record AFTER payment is confirmed
                if (ctx.IsEditWithTournament)
                {
                    var newGTT = await CreateGroupToTournamentForEditAsync(ctx, groupId);
                    newGroupToTournamentKey = newGTT.Key;
                    _logger.LogInformation(
                        "Created GroupToTournament for EDIT operation: Group {GroupId}, Tournament {TournamentId}, by {CreatedBy}",
                        groupId, ctx.TournamentId!.Value, newGTT.CreatedBy);
                }

                _logger.LogInformation(
                    "PerTournamentPerGameTypeFee (legacy): Setting TGroupToTournamentKey={GTTKey} in payment record for Group {GroupId}",
                    newGroupToTournamentKey, groupId);

                foreach (var tournamentId in ctx.TournamentIdList)
                {
                    await InsertPaymentRecord(
                        ctx.UserId,
                        tournamentId,
                        newGroupToTournamentKey,
                        groupId,
                        ctx.PaymentType,
                        ctx.StripeId,
                        ctx.Session,
                        ctx.TournamentIdList.Count,
                        subscriptionItem?.CurrentPeriodEnd,
                        stripePlanKey);
                }
            }

            // Update group AFTER payment records are inserted to avoid inconsistent state.
            // PerTournamentPerGroupTypeFee doesn't use StripePlan subscription - set to null to avoid FK constraint error
            groupToUnlock.SubscriptionTStripePlanKey = null;
            await _groupDal.UpdateAsync(groupToUnlock);
        }

        /// <summary>
        /// Creates a new GroupToTournament record for an Edit operation after payment is confirmed.
        /// Used when a group is being edited to add a new tournament association.
        /// </summary>
        /// <param name="ctx">The checkout context containing tournament, game type, and max entries info.</param>
        /// <param name="groupId">The group's unique identifier.</param>
        /// <returns>The newly created <see cref="GroupToTournamentDTO"/>.</returns>
        private async Task<GroupToTournamentDTO> CreateGroupToTournamentForEditAsync(CheckoutContext ctx, Guid groupId)
        {
            // Get username for CreatedBy field
            var user = await _userDal.FetchAsync(ctx.UserId);
            var createdByUsername = user?.Username ?? ctx.UserId.ToString();

            var groupToTournament = new GroupToTournamentDTO
            {
                TGroupKey = groupId,
                TTournamentKey = ctx.TournamentId!.Value,
                TGameTypeKey = ctx.GameTypeKey!.Value,
                MaxEntriesPerPlayer = ctx.MaxEntriesPerPlayer!.Value,
                CreatedBy = createdByUsername
            };

            var newGTT = await _groupToTournamentDal.InsertGroupToTournamentAsync(groupToTournament);
            return newGTT;
        }

        /// <summary>
        /// Safely retrieves a metadata value from a Stripe session by key.
        /// Returns an empty string if the metadata dictionary is null or the key is not found.
        /// </summary>
        /// <param name="session">The Stripe checkout session.</param>
        /// <param name="key">The metadata key to look up.</param>
        /// <returns>The metadata value, or an empty string if not found.</returns>
        private static string GetMetadataValue(Session session, string key)
        {
            return session.Metadata != null && session.Metadata.TryGetValue(key, out var value) ? value : "";
        }

        /// <summary>
        /// Inserts a payment record into the database. Computes the per-item amount by dividing the
        /// session total by <paramref name="count"/>. Converts Stripe's amount from cents to dollars.
        /// </summary>
        /// <param name="userId">The paying user's identity key.</param>
        /// <param name="tournamentId">The tournament key (null for subscription payments).</param>
        /// <param name="groupToTournamentKey">The GroupToTournament key (null for subscription payments).</param>
        /// <param name="groupId">The group's unique identifier.</param>
        /// <param name="paymentType">Whether this is a Subscription or OneTimeFee payment.</param>
        /// <param name="stripeId">The Stripe session ID (<c>cs_*</c>) used for post-checkout lookup.</param>
        /// <param name="session">The Stripe checkout session with amount and status info.</param>
        /// <param name="count">The number of items in this checkout, used to split the total amount.</param>
        /// <param name="subscriptionValidTo">The subscription expiry date, or <c>null</c> for one-time fees.</param>
        /// <param name="stripePlanKey">The Stripe plan key GUID to associate with the payment record.</param>
        private async Task InsertPaymentRecord(
            Guid userId,
            Guid? tournamentId,
            Guid? groupToTournamentKey,
            Guid groupId,
            PaymentType paymentType,
            string stripeId,
            Session session,
            int count,
            DateTime? subscriptionValidTo,
            Guid? stripePlanKey)
        {
            var paymentRecord = new PaymentRecordDTO
            {
                TIdentityUserId = userId,
                TTournamentKey = tournamentId,
                TGroupToTournamentKey = groupToTournamentKey,
                TGroupKey = groupId,
                TStripePlanKey = stripePlanKey ?? Guid.Empty,
                PaymentType = paymentType,
                StripeId = stripeId,
                StripeStatus = session.Status,
                StripeAmount = session.AmountTotal is null
                    ? 0
                    : (session.AmountTotal.Value / 100m) / count,
                WasSuccess = session.Status.Equals(Constants.StripeExtensions.Status.Complete),
                DateTimePurchased = session.Created,
                SubscriptionValidTo = subscriptionValidTo,
            };
            await _paymentRecordDal.InsertAsync(paymentRecord);
        }
    }
}
