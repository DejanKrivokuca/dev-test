using System;

namespace Ignyte.MOTB.Blazor.Server.Configuration;

public sealed class OpenAiSettings
{
    public const string SectionName = "OpenAi";

    public bool Enabled { get; init; } = true;

    public string ApiKey { get; init; } = string.Empty;

    public string? Endpoint { get; init; }

    public string? OrganizationId { get; init; }

    public string Model { get; init; } = "gpt-4o-mini";

    public float Temperature { get; init; } = 0.7f;

    public int MaxOutputTokens { get; init; } = 512;

    public int UserProfileBatchSize { get; init; } = 25;

    public int GroupNameBatchSize { get; init; } = 25;

    public int EntryInfoBatchSize { get; init; } = 25;

    /// <summary>
    /// Strategy for AI-powered team selection during fake user entry generation.
    /// See <see cref="Configuration.TeamSelectionStrategy"/> enum for detailed documentation of each strategy.
    /// Default: <see cref="Configuration.TeamSelectionStrategy.BatchPerUser"/> (balanced performance and variation).
    /// </summary>
    public TeamSelectionStrategy TeamSelectionStrategy { get; init; } = TeamSelectionStrategy.BatchPerUser;

    /// <summary>
    /// Batch size for team selection requests when using BatchPerUser or BatchPerEntry strategies.
    /// Ignored when TeamSelectionStrategy is set to Fallback.
    /// Default: 25 (processes 25 team selection requests per API call).
    /// </summary>
    public int TeamSelectionBatchSize { get; init; } = 25;

    public TimeSpan RequestTimeout { get; init; } = TimeSpan.FromSeconds(30);

    /// <summary>
    /// Price per 1 million input tokens in USD.
    /// Default: 0.150 (gpt-4o-mini pricing as of January 2025).
    /// </summary>
    public decimal InputPricePer1MTokens { get; init; } = 0.150m;

    /// <summary>
    /// Price per 1 million output tokens in USD.
    /// Default: 0.600 (gpt-4o-mini pricing as of January 2025).
    /// </summary>
    public decimal OutputPricePer1MTokens { get; init; } = 0.600m;

    /// <summary>
    /// Discount multiplier for cached tokens (0.0 to 1.0).
    /// Default: 0.50 (50% discount for cached tokens).
    /// </summary>
    public decimal CachedTokenDiscount { get; init; } = 0.50m;
}