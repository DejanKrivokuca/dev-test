using Ignyte.MOTB.Blazor.Client.Components;
using Ignyte.MOTB.Blazor.Client.Resources;
using Ignyte.MOTB.RazorComponents.SharedClasses;

using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;

namespace Ignyte.MOTB.Blazor.Client.Services;

public class SubscriptionOptionService : ISubscriptionOptionService
{
    private readonly IStringLocalizer<SharedResources> _localizer;

    public SubscriptionOptionService(IStringLocalizer<SharedResources> localizer)
    {
        _localizer = localizer;
    }

    /// <summary>
    /// Creates Free subscription option
    /// </summary>
    public SubscriptionOption CreateFreeOption(MarkupString? price, int membersUpTo)
    {
        return new SubscriptionOption
        {
            PaymentOptionName = _localizer["Pricing_Free"],
            Description = string.Format(_localizer["Pricing_FreeDescription"], membersUpTo),
            SubscriptionType = Constants.StripeExtensions.Type.Free,
            MembersUpTo = membersUpTo,
            Price = price,
            ActiveOptions =
            [
                _localizer["Pricing_AllSports"], 
                _localizer["Pricing_AllTournaments"], 
                _localizer["Pricing_AllGameMode"],
                string.Format(_localizer["Pricing_UpToMembers"], membersUpTo)
            ]
        };
    }

    /// <summary>
    /// Creates PerTournamentPerGameTypeFee subscription option
    /// </summary>
    public SubscriptionOption CreateTournamentPerGameTypeOption(MarkupString? price, int membersUpTo)
    {
        return new SubscriptionOption
        {
            PaymentOptionName = _localizer["Pricing_TournamentPerGameType"],
            Description = _localizer["Pricing_TournamentPerGameTypeDescription"],
            SubscriptionType = Constants.StripeExtensions.Type.PerTournamentPerGameTypeFee,
            MembersUpTo = membersUpTo,
            Price = price,
            ActiveOptions =
            [
                _localizer["Pricing_OneSport"], 
                _localizer["Pricing_OneTournament"], 
                _localizer["Pricing_OneGameMode"], 
                _localizer["Pricing_UnlimitedMembers"]
            ]
        };
    }

    /// <summary>
    /// Creates Unlimited subscription option
    /// </summary>
    public SubscriptionOption CreateUnlimitedSubscriptionOption(MarkupString? price, int membersUpTo)
    {
        return new SubscriptionOption
        {
            PaymentOptionName = _localizer["Pricing_Unlimited"],
            Description = _localizer["Pricing_UnlimitedEverything"],
            SubscriptionType = Constants.StripeExtensions.Type.Unlimited,
            MembersUpTo = membersUpTo,
            Price = price,
            ActiveOptions =
            [
                _localizer["Pricing_AllSports"], 
                _localizer["Pricing_UnlimitedTournaments"], 
                _localizer["Pricing_AllGameTypes"], 
                _localizer["Pricing_UnlimitedMembers"]
            ]
        };
    }
}