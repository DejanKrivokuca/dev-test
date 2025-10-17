namespace Ignyte.MOTB.Blazor.Server.Configuration;

/// <summary>
/// Defines strategies for AI-powered team selection during fake user entry generation.
/// Each strategy offers different trade-offs between performance, API usage, and team variation.
/// </summary>
public enum TeamSelectionStrategy
{
    /// <summary>
    /// <b>No AI - Random Selection Only</b>
    /// <para>Uses fallback random team selection without any AI calls.</para>
    /// <para><b>Performance:</b> Fastest (~3 seconds for 60 entries)</para>
    /// <para><b>API Calls:</b> 0</para>
    /// <para><b>Variation:</b> High - every entry gets completely random teams</para>
    /// <para><b>Use When:</b> Speed is critical, or testing without API costs</para>
    /// </summary>
    Fallback = 0,

    /// <summary>
    /// <b>AI Batch Per User</b>
    /// <para>Generates one AI team selection per unique user, reused for all their entries.</para>
    /// <para><b>Performance:</b> Fast (~5 seconds for 20 users with 60 total entries)</para>
    /// <para><b>API Calls:</b> Number of unique users (e.g., 20 users = 1 batch of 20 requests)</para>
    /// <para><b>Variation:</b> Medium - same teams across a user's entries, different between users</para>
    /// <para><b>Use When:</b> You want AI-selected teams with good performance</para>
    /// <para><b>Behavior:</b> User "Alice" with 3 entries will have the same AI-selected teams in all 3 entries</para>
    /// </summary>
    BatchPerUser = 1,

    /// <summary>
    /// <b>AI Batch Per Entry</b>
    /// <para>Generates unique AI team selection for every individual entry.</para>
    /// <para><b>Performance:</b> Slower (~15 seconds for 60 entries with batch size 25)</para>
    /// <para><b>API Calls:</b> Number of entries ÷ batch size (e.g., 60 entries = 3 batches of 20 requests each)</para>
    /// <para><b>Variation:</b> Highest - every entry gets unique AI-selected teams</para>
    /// <para><b>Use When:</b> Maximum team diversity is required</para>
    /// <para><b>Behavior:</b> User "Alice" with 3 entries will have 3 different AI-selected team combinations</para>
    /// </summary>
    BatchPerEntry = 2
}
