using Ignyte.MOTB.Blazor.Server.Services;
using Ignyte.MOTB.DataAccess.Groups;
using Ignyte.MOTB.DataAccess.GroupToTournaments;
using Ignyte.MOTB.DataAccess.PaymentRecords;
using Ignyte.MOTB.DataAccess.Settings;
using Ignyte.MOTB.DataAccess.Users;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using NSubstitute;
using Stripe;
using Stripe.Checkout;
using static Ignyte.MOTB.RazorComponents.SharedClasses.Constants;
using PaymentType = Ignyte.MOTB.DataAccess.PaymentRecords.PaymentType;

namespace Ignyte.MOTB.Blazor.Server.Tests.Services;

[TestFixture]
public class StripeServiceTests
{
    private IConfiguration _configuration = null!;
    private ILogger<StripeService> _logger = null!;
    private IGroupDal _groupDal = null!;
    private IGroupToTournamentDal _groupToTournamentDal = null!;
    private IPaymentRecordDal _paymentRecordDal = null!;
    private ISettingDal _settingDal = null!;
    private IUserDal _userDal = null!;
    private StripeService _sut = null!;

    private static readonly Guid TestUserId = Guid.NewGuid();
    private static readonly Guid TestGroupId = Guid.NewGuid();
    private static readonly Guid TestStripePlanKey = Guid.NewGuid();

    [SetUp]
    public void SetUp()
    {
        _configuration = Substitute.For<IConfiguration>();
        _logger = Substitute.For<ILogger<StripeService>>();
        _groupDal = Substitute.For<IGroupDal>();
        _groupToTournamentDal = Substitute.For<IGroupToTournamentDal>();
        _paymentRecordDal = Substitute.For<IPaymentRecordDal>();
        _settingDal = Substitute.For<ISettingDal>();
        _userDal = Substitute.For<IUserDal>();

        _sut = new StripeService(
            _configuration,
            _logger,
            _groupDal,
            _groupToTournamentDal,
            _paymentRecordDal,
            _settingDal,
            _userDal);
    }

    [Test]
    public async Task HandleCheckoutSessionCompletedAsync_NullSession_ReturnsEarly()
    {
        var stripeEvent = new Event
        {
            Data = new EventData { Object = null }
        };

        await _sut.HandleCheckoutSessionCompletedAsync(stripeEvent);

        await _groupDal.DidNotReceive().FetchAsync(Arg.Any<Guid>());
        await _paymentRecordDal.DidNotReceive().InsertAsync(Arg.Any<PaymentRecordDTO>());
    }

    [Test]
    public async Task HandleCheckoutSessionCompletedAsync_NullMetadata_ReturnsEarly()
    {
        var session = CreateSession(metadata: null!);
        var stripeEvent = new Event
        {
            Data = new EventData { Object = session }
        };

        await _sut.HandleCheckoutSessionCompletedAsync(stripeEvent);

        await _groupDal.DidNotReceive().FetchAsync(Arg.Any<Guid>());
        await _paymentRecordDal.DidNotReceive().InsertAsync(Arg.Any<PaymentRecordDTO>());
    }

    [Test]
    public async Task HandleCheckoutSessionCompletedAsync_Subscription_InsertsPaymentRecordBeforeGroupUpdate()
    {
        // Arrange
        var callOrder = new List<string>();

        var group = new GroupDTO
        {
            Key = TestGroupId,
            LeaderTIdentityUserId = TestUserId
        };

        var session = CreateSubscriptionSession();
        var stripeEvent = new Event
        {
            Data = new EventData { Object = session }
        };

        _groupDal.FetchAsync(TestGroupId).Returns(group);

        _settingDal.FetchAsync(Settings.StripePlanUnlimitedSubscriptionKey)
            .Returns(new SettingDTO { Value = TestStripePlanKey.ToString() });

        _paymentRecordDal.InsertAsync(Arg.Any<PaymentRecordDTO>())
            .Returns(ci =>
            {
                callOrder.Add("InsertPaymentRecord");
                return new PaymentRecordDTO
                {
                    PaymentType = PaymentType.Subscription,
                    StripeId = session.Id,
                    StripeStatus = "complete"
                };
            });

        _groupDal.UpdateAsync(Arg.Any<GroupDTO>())
            .Returns(ci =>
            {
                callOrder.Add("UpdateGroup");
                return ci.Arg<GroupDTO>();
            });

        // Act
        await _sut.HandleCheckoutSessionCompletedAsync(stripeEvent);

        // Assert - payment record must be inserted BEFORE group is updated
        Assert.That(callOrder, Has.Count.EqualTo(2));
        Assert.That(callOrder[0], Is.EqualTo("InsertPaymentRecord"));
        Assert.That(callOrder[1], Is.EqualTo("UpdateGroup"));
    }

    [Test]
    public async Task HandleCheckoutSessionCompletedAsync_Subscription_SetsGroupSubscriptionPlanKey()
    {
        // Arrange
        var group = new GroupDTO
        {
            Key = TestGroupId,
            LeaderTIdentityUserId = TestUserId,
            SubscriptionTStripePlanKey = null
        };

        var session = CreateSubscriptionSession();
        var stripeEvent = new Event
        {
            Data = new EventData { Object = session }
        };

        _groupDal.FetchAsync(TestGroupId).Returns(group);

        _settingDal.FetchAsync(Settings.StripePlanUnlimitedSubscriptionKey)
            .Returns(new SettingDTO { Value = TestStripePlanKey.ToString() });

        _paymentRecordDal.InsertAsync(Arg.Any<PaymentRecordDTO>())
            .Returns(new PaymentRecordDTO
            {
                PaymentType = PaymentType.Subscription,
                StripeId = "cs_test",
                StripeStatus = "complete"
            });

        _groupDal.UpdateAsync(Arg.Any<GroupDTO>()).Returns(ci => ci.Arg<GroupDTO>());

        // Act
        await _sut.HandleCheckoutSessionCompletedAsync(stripeEvent);

        // Assert
        await _groupDal.Received(1).UpdateAsync(Arg.Is<GroupDTO>(g =>
            g.SubscriptionTStripePlanKey == TestStripePlanKey &&
            g.IsSubscriptionActive == true));
    }

    [Test]
    public async Task HandleCheckoutSessionCompletedAsync_OneTimeFee_InsertsPaymentRecordBeforeGroupUpdate()
    {
        // Arrange
        var callOrder = new List<string>();
        var tournamentId = Guid.NewGuid();

        var group = new GroupDTO
        {
            Key = TestGroupId,
            LeaderTIdentityUserId = TestUserId
        };

        var session = CreateOneTimeFeeSession(tournamentId);
        var stripeEvent = new Event
        {
            Data = new EventData { Object = session }
        };

        _groupDal.FetchAsync(TestGroupId).Returns(group);

        _settingDal.FetchAsync(Settings.StripePlanTournamentPerGameTypeFeeKey)
            .Returns(new SettingDTO { Value = TestStripePlanKey.ToString() });

        _paymentRecordDal.InsertAsync(Arg.Any<PaymentRecordDTO>())
            .Returns(ci =>
            {
                callOrder.Add("InsertPaymentRecord");
                return new PaymentRecordDTO
                {
                    PaymentType = PaymentType.OneTimeFee,
                    StripeId = session.Id,
                    StripeStatus = "complete"
                };
            });

        _groupDal.UpdateAsync(Arg.Any<GroupDTO>())
            .Returns(ci =>
            {
                callOrder.Add("UpdateGroup");
                return ci.Arg<GroupDTO>();
            });

        // Act
        await _sut.HandleCheckoutSessionCompletedAsync(stripeEvent);

        // Assert - payment record must be inserted BEFORE group is updated
        Assert.That(callOrder, Has.Count.EqualTo(2));
        Assert.That(callOrder[0], Is.EqualTo("InsertPaymentRecord"));
        Assert.That(callOrder[1], Is.EqualTo("UpdateGroup"));
    }

    [Test]
    public async Task HandleCheckoutSessionCompletedAsync_OneTimeFee_SetsSubscriptionPlanKeyToNull()
    {
        // Arrange
        var tournamentId = Guid.NewGuid();

        var group = new GroupDTO
        {
            Key = TestGroupId,
            LeaderTIdentityUserId = TestUserId,
            SubscriptionTStripePlanKey = TestStripePlanKey // previously had a plan
        };

        var session = CreateOneTimeFeeSession(tournamentId);
        var stripeEvent = new Event
        {
            Data = new EventData { Object = session }
        };

        _groupDal.FetchAsync(TestGroupId).Returns(group);

        _settingDal.FetchAsync(Settings.StripePlanTournamentPerGameTypeFeeKey)
            .Returns(new SettingDTO { Value = TestStripePlanKey.ToString() });

        _paymentRecordDal.InsertAsync(Arg.Any<PaymentRecordDTO>())
            .Returns(new PaymentRecordDTO
            {
                PaymentType = PaymentType.OneTimeFee,
                StripeId = "cs_test",
                StripeStatus = "complete"
            });

        _groupDal.UpdateAsync(Arg.Any<GroupDTO>()).Returns(ci => ci.Arg<GroupDTO>());

        // Act
        await _sut.HandleCheckoutSessionCompletedAsync(stripeEvent);

        // Assert - one-time fee should set SubscriptionTStripePlanKey to null
        await _groupDal.Received(1).UpdateAsync(Arg.Is<GroupDTO>(g =>
            g.SubscriptionTStripePlanKey == null));
    }

    [Test]
    public async Task HandleCheckoutSessionCompletedAsync_NullGroup_ReturnsEarly()
    {
        // Arrange
        var session = CreateSubscriptionSession();
        var stripeEvent = new Event
        {
            Data = new EventData { Object = session }
        };

        _groupDal.FetchAsync(TestGroupId).Returns((GroupDTO)null!);

        // Act
        await _sut.HandleCheckoutSessionCompletedAsync(stripeEvent);

        // Assert
        await _paymentRecordDal.DidNotReceive().InsertAsync(Arg.Any<PaymentRecordDTO>());
        await _groupDal.DidNotReceive().UpdateAsync(Arg.Any<GroupDTO>());
    }

    #region Helper Methods

    private Session CreateSession(Dictionary<string, string> metadata)
    {
        return new Session
        {
            Id = "cs_test_" + Guid.NewGuid().ToString("N")[..8],
            Metadata = metadata,
            Status = StripeExtensions.Status.Complete,
            AmountTotal = 1200,
            Created = DateTime.UtcNow
        };
    }

    private Session CreateSubscriptionSession()
    {
        var metadata = new Dictionary<string, string>
        {
            [StripeExtensions.Metadata.GroupIDKey] = TestGroupId.ToString(),
            [StripeExtensions.Metadata.GroupName] = "Test Group",
            [StripeExtensions.Metadata.ShortGroupName] = "TG",
            [StripeExtensions.Metadata.UserIDKey] = TestUserId.ToString(),
            [StripeExtensions.Metadata.TournamentIDListKey] = JsonConvert.SerializeObject(new List<Guid>()),
            [StripeExtensions.Metadata.TournamentIDKey] = "",
            [StripeExtensions.Metadata.TGameTypeKey] = "",
            [StripeExtensions.Metadata.MaxEntriesPerPlayer] = "",
            [StripeExtensions.Metadata.SubscriptionTypeKey] = StripeExtensions.Type.Unlimited,
            [StripeExtensions.Metadata.PaymentTypeKey] = PaymentType.Subscription.ToString(),
            [StripeExtensions.Metadata.GroupOperation] = StripeExtensions.GroupOperations.Edit.ToString()
        };

        return new Session
        {
            Id = "cs_test_" + Guid.NewGuid().ToString("N")[..8],
            Metadata = metadata,
            Status = StripeExtensions.Status.Complete,
            AmountTotal = 1200,
            Created = DateTime.UtcNow,
            SubscriptionId = null // null to avoid Stripe API calls in tests
        };
    }

    private Session CreateOneTimeFeeSession(Guid tournamentId)
    {
        var metadata = new Dictionary<string, string>
        {
            [StripeExtensions.Metadata.GroupIDKey] = TestGroupId.ToString(),
            [StripeExtensions.Metadata.GroupName] = "Test Group",
            [StripeExtensions.Metadata.ShortGroupName] = "TG",
            [StripeExtensions.Metadata.UserIDKey] = TestUserId.ToString(),
            [StripeExtensions.Metadata.TournamentIDListKey] = JsonConvert.SerializeObject(new List<Guid> { tournamentId }),
            [StripeExtensions.Metadata.TournamentIDKey] = "",
            [StripeExtensions.Metadata.TGameTypeKey] = "",
            [StripeExtensions.Metadata.MaxEntriesPerPlayer] = "",
            [StripeExtensions.Metadata.SubscriptionTypeKey] = StripeExtensions.Type.PerTournamentPerGameTypeFee,
            [StripeExtensions.Metadata.PaymentTypeKey] = PaymentType.OneTimeFee.ToString(),
            [StripeExtensions.Metadata.GroupOperation] = StripeExtensions.GroupOperations.Edit.ToString()
        };

        return new Session
        {
            Id = "cs_test_" + Guid.NewGuid().ToString("N")[..8],
            Metadata = metadata,
            Status = StripeExtensions.Status.Complete,
            AmountTotal = 500,
            Created = DateTime.UtcNow,
            SubscriptionId = null
        };
    }

    #endregion
}
