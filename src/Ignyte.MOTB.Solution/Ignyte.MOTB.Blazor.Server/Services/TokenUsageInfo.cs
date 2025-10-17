namespace Ignyte.MOTB.Blazor.Server.Services;

/// <summary>
/// Represents token usage and cost information from OpenAI API responses.
/// </summary>
public sealed record TokenUsageInfo
{
    public int PromptTokens { get; init; }
    public int CompletionTokens { get; init; }
    public int TotalTokens { get; init; }
    public int CachedTokens { get; init; }

    /// <summary>
    /// Estimated cost in USD based on gpt-4o-mini pricing ($0.150/$0.600 per 1M tokens).
    /// For cached tokens: $0.075/$0.300 per 1M tokens (50% discount).
    /// </summary>
    public decimal EstimatedCostUSD { get; init; }

    public static TokenUsageInfo Empty => new()
    {
        PromptTokens = 0,
        CompletionTokens = 0,
        TotalTokens = 0,
        CachedTokens = 0,
        EstimatedCostUSD = 0m
    };

    /// <summary>
    /// Combines multiple token usage records into a single aggregate.
    /// </summary>
    public static TokenUsageInfo Aggregate(IEnumerable<TokenUsageInfo> usages)
    {
        var list = usages.ToList();
        if (list.Count == 0) return Empty;

        return new TokenUsageInfo
        {
            PromptTokens = list.Sum(u => u.PromptTokens),
            CompletionTokens = list.Sum(u => u.CompletionTokens),
            TotalTokens = list.Sum(u => u.TotalTokens),
            CachedTokens = list.Sum(u => u.CachedTokens),
            EstimatedCostUSD = list.Sum(u => u.EstimatedCostUSD)
        };
    }

    /// <summary>
    /// Calculates estimated cost based on token usage using configurable pricing.
    /// </summary>
    /// <param name="promptTokens">Number of prompt (input) tokens used.</param>
    /// <param name="completionTokens">Number of completion (output) tokens used.</param>
    /// <param name="cachedTokens">Number of cached tokens (gets discount).</param>
    /// <param name="inputPricePer1M">Price per 1M input tokens in USD.</param>
    /// <param name="outputPricePer1M">Price per 1M output tokens in USD.</param>
    /// <param name="cachedDiscount">Discount multiplier for cached tokens (0.0 to 1.0).</param>
    /// <returns>TokenUsageInfo with calculated cost.</returns>
    public static TokenUsageInfo Calculate(
        int promptTokens,
        int completionTokens,
        int cachedTokens = 0,
        decimal inputPricePer1M = 0.150m,
        decimal outputPricePer1M = 0.600m,
        decimal cachedDiscount = 0.50m)
    {
        var uncachedPromptTokens = Math.Max(0, promptTokens - cachedTokens);
        var inputCost = (uncachedPromptTokens / 1_000_000m) * inputPricePer1M;
        var cachedCost = (cachedTokens / 1_000_000m) * inputPricePer1M * cachedDiscount;
        var outputCost = (completionTokens / 1_000_000m) * outputPricePer1M;

        return new TokenUsageInfo
        {
            PromptTokens = promptTokens,
            CompletionTokens = completionTokens,
            TotalTokens = promptTokens + completionTokens,
            CachedTokens = cachedTokens,
            EstimatedCostUSD = inputCost + cachedCost + outputCost
        };
    }
}
