namespace Ignyte.MOTB.RazorComponents.SharedClasses;

/// <summary>
/// Data model for payment navigation - holds all parameters needed for Stripe payment pages.
/// Serialized to Base64 URL-safe token for clean URL navigation.
/// </summary>
public class PaymentSessionData
{
    /// <summary>
    /// Type of payment: Subscription or TournamentPerGameType
    /// </summary>
    public PaymentDataType Type { get; set; }

    /// <summary>
    /// Operation type: Edit (1) or Create (2) - matches Constants.StripeExtensions.GroupOperations
    /// </summary>
    public int Operation { get; set; }

    /// <summary>
    /// Group name for CREATE operations
    /// </summary>
    public string? GroupName { get; set; }

    /// <summary>
    /// Short group name for CREATE operations
    /// </summary>
    public string? ShortGroupName { get; set; }

    /// <summary>
    /// Tournament ID for TournamentPerGameType payment
    /// </summary>
    public Guid? TournamentId { get; set; }

    /// <summary>
    /// Game type key for TournamentPerGameType payment
    /// </summary>
    public Guid? GameTypeKey { get; set; }

    /// <summary>
    /// Max entries per player for TournamentPerGameType payment
    /// </summary>
    public int? MaxEntriesPerPlayer { get; set; }

    /// <summary>
    /// Group key for EDIT operations (when group already exists)
    /// </summary>
    public Guid? GroupKey { get; set; }

    /// <summary>
    /// All unpaid tournament-gametype pairs that need payment
    /// Used when switching from Free to PerTournamentPerGameTypeFee
    /// </summary>
    public List<UnpaidTournamentGameType>? UnpaidPairs { get; set; }
}

/// <summary>
/// Type of payment flow
/// </summary>
public enum PaymentDataType
{
    /// <summary>
    /// Unlimited yearly subscription payment
    /// </summary>
    Subscription = 0,

    /// <summary>
    /// Per-tournament one-time fee payment
    /// </summary>
    TournamentPerGameType = 1
}
