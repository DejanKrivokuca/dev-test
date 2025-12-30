using Ignyte.MOTB.Blazor.Client.Components;

using Microsoft.AspNetCore.Components;

namespace Ignyte.MOTB.Blazor.Client.Services;

public interface ISubscriptionOptionService
{
    /// <summary>
    /// Creates Free subscription option
    /// </summary>
    SubscriptionOption CreateFreeOption(MarkupString? price, int membersUpTo);

    /// <summary>
    /// Creates PerTournamentPerGameTypeFee subscription option
    /// </summary>
    SubscriptionOption CreateTournamentPerGameTypeOption(MarkupString? price, int membersUpTo);

    /// <summary>
    /// Creates Unlimited subscription option
    /// </summary>
    SubscriptionOption CreateUnlimitedSubscriptionOption(MarkupString? price, int membersUpTo);
}