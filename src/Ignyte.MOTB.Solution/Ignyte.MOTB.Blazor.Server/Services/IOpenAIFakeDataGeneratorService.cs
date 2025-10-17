using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Ignyte.MOTB.BusinessLayer.FakeUsers;

namespace Ignyte.MOTB.Blazor.Server.Services;

public interface IOpenAIFakeDataGeneratorService
{
    /// <summary>
    /// Gets the cumulative token usage information for all API calls made during the current session.
    /// Resets when ResetTokenUsage() is called.
    /// </summary>
    TokenUsageInfo TotalTokenUsage { get; }

    /// <summary>
    /// Resets the cumulative token usage counter to zero.
    /// </summary>
    void ResetTokenUsage();

    Task<GeneratedFakeUserProfile?> TryGenerateUserProfileAsync(
        FakeUser template,
        IReadOnlyList<string>? availableTeams = null,
        IReadOnlyList<string>? excludedUsernames = null,
        IReadOnlyList<string>? excludedEmails = null,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<GeneratedFakeUserProfile?>> TryGenerateUserProfilesAsync(
        IReadOnlyList<FakeUser> templates,
        IReadOnlyList<string>? availableTeams = null,
        IReadOnlyList<string>? excludedUsernames = null,
        IReadOnlyList<string>? excludedEmails = null,
        CancellationToken cancellationToken = default);

    Task<GroupNameResult?> TryGenerateGroupNameAsync(
        GroupNameRequest request,
        IReadOnlyList<string>? excludedNames = null,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<GroupNameResult?>> TryGenerateGroupNamesAsync(
        IReadOnlyList<GroupNameRequest> requests,
        IReadOnlyList<string>? excludedNames = null,
        CancellationToken cancellationToken = default);

    Task<EntryInfoResult?> TryGenerateEntryInfoAsync(
        EntryInfoRequest request,
        IReadOnlyList<string>? excludedNames = null,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<EntryInfoResult?>> TryGenerateEntryInfosAsync(
        IReadOnlyList<EntryInfoRequest> requests,
        IReadOnlyList<string>? excludedNames = null,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Guid>> TrySelectTeamKeysAsync(
        TeamSelectionRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Uses OpenAI API to intelligently select teams for multiple tournament entries in a batch.
    /// Processes multiple team selection requests simultaneously to optimize API usage and performance.
    /// </summary>
    /// <param name="requests">Collection of team selection requests to process in batches.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>
    /// Collection of team key selections, one list per request, preserving input order.
    /// Empty lists indicate failures for individual requests.
    /// Returns empty collection if OpenAI is disabled or no requests provided.
    /// </returns>
    /// <remarks>
    /// Batch processing dramatically improves performance: 60 requests = 3 API calls vs 60 individual calls.
    /// Configure batch size via OpenAiSettings.TeamSelectionBatchSize (default: 25).
    /// </remarks>
    Task<IReadOnlyList<IReadOnlyList<Guid>>> TrySelectTeamKeysBatchAsync(
        IReadOnlyList<TeamSelectionRequest> requests,
        CancellationToken cancellationToken = default);
}

public sealed record GeneratedFakeUserProfile(
    string FirstName,
    string LastName,
    string Username,
    string Email,
    string? StreetAddress1,
    string? StreetAddress2,
    string? City,
    string? ZipPostalCode,
    string? PersonaSummary,
    string? FavoriteTeam);

public sealed record GroupNameRequest(
    string TournamentName,
    bool IsFantasy,
    int GroupSize,
    string Region,
    IReadOnlyList<string> NotableTeams,
    string? ExistingTheme = null);

public sealed record GroupNameResult(
    string Name,
    string ShortName,
    string? Tagline);

public sealed record EntryInfoRequest(
    string EntryType,
    string UserFullName,
    string GroupName,
    string TournamentName,
    IReadOnlyList<string> SelectedTeamNames,
    string? PersonaSummary);

public sealed record EntryInfoResult(
    string Name,
    string? Narrative);

public sealed record TeamSelectionRequest(
    string EntryType,
    decimal SalaryCap,
    IReadOnlyList<TeamDescriptor> Teams,
    int DesiredTeamCount,
    string TournamentName,
    string? PersonaSummary);

public sealed record TeamDescriptor(
    Guid Key,
    string Handle,
    string DisplayName,
    decimal SalaryCost,
    decimal? WinProbability,
    int? Seed,
    string? Region);