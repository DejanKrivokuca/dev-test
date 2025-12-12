namespace Ignyte.MOTB.RazorComponents.SharedClasses;

/// <summary>
/// Data model for payment navigation - holds all parameters needed for Stripe payment pages.
/// Serialized to Base64 URL-safe token for clean URL navigation.
/// </summary>
public class PaymentSessionData
{
    /// <summary>
    /// Type of payment: Subscription or PerTournament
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
    /// Tournament ID for PerTournament payment
    /// </summary>
    public Guid? TournamentId { get; set; }

    /// <summary>
    /// Game type key for PerTournament payment
    /// </summary>
    public Guid? GameTypeKey { get; set; }

    /// <summary>
    /// Max entries per player for PerTournament payment
    /// </summary>
    public int? MaxEntriesPerPlayer { get; set; }

    /// <summary>
    /// Group key for EDIT operations (when group already exists)
    /// </summary>
    public Guid? GroupKey { get; set; }
}

/// <summary>
/// Type of payment flow
/// </summary>
public enum PaymentDataType
{
    /// <summary>
    /// Standard yearly subscription payment
    /// </summary>
    Subscription = 0,

    /// <summary>
    /// Per-tournament one-time fee payment
    /// </summary>
    PerTournament = 1
}
