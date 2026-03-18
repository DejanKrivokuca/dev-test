using System.Reflection;
using Ignyte.MOTB.DataAccess.GroupToTournamentViews.Query;
using Ignyte.MOTB.DataLayer.Entities;

namespace Ignyte.MOTB.DataLayer.Tests.Entities;

[TestFixture]
public class GroupToTournamentViewCreatePredictTests
{
    private static string InvokeCreatePredict(GroupToTournamentViewListQueryPageObject queryPageObject)
    {
        var method = typeof(GroupToTournamentViewDLGDal).GetMethod(
            "CreatePredict",
            BindingFlags.NonPublic | BindingFlags.Static);

        Assert.That(method, Is.Not.Null, "CreatePredict method not found");
        return (string)method!.Invoke(null, [queryPageObject])!;
    }

    [Test]
    public void GroupIsPublicSearchTerm_Null_DoesNotAddIsPublicFilter()
    {
        var query = new GroupToTournamentViewListQueryPageObject
        {
            GroupIsPublicSearchTerm = null
        };

        var result = InvokeCreatePredict(query);

        Assert.That(result, Does.Not.Contain("IsPublic"));
    }

    [Test]
    public void GroupIsPublicSearchTerm_True_NoUser_FiltersOnlyPublicGroups()
    {
        var query = new GroupToTournamentViewListQueryPageObject
        {
            GroupIsPublicSearchTerm = true,
            CurrentUserIdSearchTerm = null
        };

        var result = InvokeCreatePredict(query);

        Assert.That(result, Does.Contain("[IsPublic] = 'True'"));
        Assert.That(result, Does.Not.Contain("TGroupToUser"));
        Assert.That(result, Does.Not.Contain("LeaderTIdentityUserId"));
    }

    [Test]
    public void GroupIsPublicSearchTerm_True_EmptyGuidUser_FiltersOnlyPublicGroups()
    {
        var query = new GroupToTournamentViewListQueryPageObject
        {
            GroupIsPublicSearchTerm = true,
            CurrentUserIdSearchTerm = Guid.Empty
        };

        var result = InvokeCreatePredict(query);

        Assert.That(result, Does.Contain("[IsPublic] = 'True'"));
        Assert.That(result, Does.Not.Contain("TGroupToUser"));
        Assert.That(result, Does.Not.Contain("LeaderTIdentityUserId"));
    }

    [Test]
    public void GroupIsPublicSearchTerm_True_WithUser_FiltersPublicOrMemberOrLeader()
    {
        var userId = Guid.NewGuid();
        var query = new GroupToTournamentViewListQueryPageObject
        {
            GroupIsPublicSearchTerm = true,
            CurrentUserIdSearchTerm = userId
        };

        var result = InvokeCreatePredict(query);

        // Should include public groups
        Assert.That(result, Does.Contain("[IsPublic] = 'True'"));
        // Should include membership subquery
        Assert.That(result, Does.Contain("TGroupToUser"));
        Assert.That(result, Does.Contain($"[TIdentityUserId] = '{userId}'"));
        // Should include leader check
        Assert.That(result, Does.Contain($"[LeaderTIdentityUserId] = '{userId}'"));
    }

    [Test]
    public void GroupIsPublicSearchTerm_True_WithUser_UsesOrConditions()
    {
        var userId = Guid.NewGuid();
        var query = new GroupToTournamentViewListQueryPageObject
        {
            GroupIsPublicSearchTerm = true,
            CurrentUserIdSearchTerm = userId
        };

        var result = InvokeCreatePredict(query);

        // All three conditions should be OR'd together
        var orCount = result.Split(" OR ").Length - 1;
        Assert.That(orCount, Is.EqualTo(2), "Expected two OR conditions (public OR member OR leader)");
    }

    [Test]
    public void GroupIsPublicSearchTerm_WithUser_CombinesWithOtherFilters()
    {
        var userId = Guid.NewGuid();
        var query = new GroupToTournamentViewListQueryPageObject
        {
            GroupIsSystemSearchTerm = false,
            GroupIsPublicSearchTerm = true,
            CurrentUserIdSearchTerm = userId
        };

        var result = InvokeCreatePredict(query);

        // Should have both IsSystem and IsPublic filters joined by AND
        Assert.That(result, Does.Contain("[IsSystem]"));
        Assert.That(result, Does.Contain("[IsPublic]"));
        Assert.That(result, Does.Contain(" AND "));
    }
}
