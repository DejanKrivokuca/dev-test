using System;

using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Ignyte.MOTB.Blazor.Server.Services;
using Ignyte.MOTB.RazorComponents.SharedServices;
using Ignyte.MOTB.BusinessLayer.TournamentToTeams;


namespace Ignyte.MOTB.Blazor.Server.Components.Pages.Admin.FakeUsers;

public partial class CreateFakeUser
{
    /// <summary>
    /// Returns the candidate string if it has content, otherwise returns the fallback value.
    /// Trims whitespace from the candidate before returning.
    /// </summary>
    /// <param name="candidate">The preferred string value to use.</param>
    /// <param name="fallback">The fallback string to use if candidate is null or whitespace.</param>
    /// <returns>The trimmed candidate if it has content, otherwise the fallback value.</returns>
    private static string UseOrFallback(string? candidate, string fallback)
    {
        if (string.IsNullOrWhiteSpace(candidate))
        {
            return fallback;
        }

        return candidate.Trim();
    }

    /// <summary>
    /// Trims whitespace from a string and returns null if the result is empty.
    /// Useful for converting empty/whitespace strings to null for optional fields.
    /// </summary>
    /// <param name="value">The string value to trim.</param>
    /// <returns>The trimmed string if it has content, otherwise null.</returns>
    private static string? TrimToNull(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        var trimmed = value.Trim();
        return trimmed.Length == 0 ? null : trimmed;
    }

    /// <summary>
    /// Normalizes a username to contain only lowercase alphanumeric characters, underscores, and periods.
    /// Removes all other characters and limits length to 50 characters.
    /// </summary>
    /// <param name="candidate">The username candidate from AI generation or user input.</param>
    /// <param name="fallback">The fallback username to use if candidate is invalid after normalization.</param>
    /// <returns>A normalized username containing only [a-z0-9_.] characters, max 50 chars. Defaults to "fan_{GUID}" if all else fails.</returns>
    private static string NormalizeUsername(string? candidate, string fallback)
    {
        var baseValue = TrimToNull(candidate) ?? fallback;
        baseValue = baseValue.ToLowerInvariant();
        baseValue = Regex.Replace(baseValue, "[^a-z0-9_.]", string.Empty);

        if (string.IsNullOrWhiteSpace(baseValue))
        {
            baseValue = Regex.Replace(fallback.ToLowerInvariant(), "[^a-z0-9_.]", string.Empty);
        }

        if (string.IsNullOrWhiteSpace(baseValue))
        {
            baseValue = $"fan_{Guid.NewGuid():N}";
        }

        return baseValue.Length > 50 ? baseValue[..50] : baseValue;
    }

    /// <summary>
    /// Sanitizes a string into a URL-friendly slug format.
    /// Converts to lowercase, replaces non-alphanumeric characters with hyphens, and limits length.
    /// </summary>
    /// <param name="candidate">The string to convert to a slug (e.g., group name, entry name).</param>
    /// <param name="fallbackPrefix">The prefix to use for GUID-based fallback slug if candidate is invalid.</param>
    /// <param name="maxLength">Maximum length of the slug (4-40 characters, default 40).</param>
    /// <returns>A URL-safe slug containing only lowercase letters, numbers, and hyphens.</returns>
    /// <remarks>
    /// Slug creation process:
    /// 1. Converts to lowercase and trims
    /// 2. Replaces all non-alphanumeric sequences with single hyphen
    /// 3. Trims leading/trailing hyphens
    /// 4. Truncates to maxLength if needed
    /// 5. Falls back to "{prefix}-{GUID}" if result is empty
    /// </remarks>
    private static string SanitizeSlug(string? candidate, string fallbackPrefix, int maxLength = 40)
    {
        maxLength = Math.Clamp(maxLength, 4, 40);

        if (string.IsNullOrWhiteSpace(candidate))
        {
            var fallbackValue = $"{fallbackPrefix}-{Guid.NewGuid():N}";
            return fallbackValue.Length > maxLength ? fallbackValue[..maxLength] : fallbackValue;
        }

        var slug = Regex.Replace(candidate.ToLowerInvariant().Trim(), "[^a-z0-9]+", "-").Trim('-');
        if (string.IsNullOrWhiteSpace(slug))
        {
            var fallbackValue = $"{fallbackPrefix}-{Guid.NewGuid():N}";
            return fallbackValue.Length > maxLength ? fallbackValue[..maxLength] : fallbackValue;
        }

        return slug.Length > maxLength ? slug[..maxLength] : slug;
    }

    /// <summary>
    /// Ensures an entry name is unique by adding numeric suffixes if needed.
    /// Registers the final unique name in the provided registry to prevent future duplicates.
    /// </summary>
    /// <param name="registry">HashSet tracking all used entry names (case-insensitive).</param>
    /// <param name="candidate">The desired entry name.</param>
    /// <param name="prefix">Prefix to use for GUID-based fallback if candidate is empty.</param>
    /// <returns>A unique entry name, potentially with "-2", "-3", etc. suffix if original was taken.</returns>
    /// <remarks>
    /// Process:
    /// 1. Uses candidate if provided, otherwise "{prefix}-{GUID}"
    /// 2. Truncates to 40 characters
    /// 3. Attempts to add to registry
    /// 4. If name already exists, appends "-2", "-3", etc. until unique
    /// 5. Adjusts base name length to accommodate suffix within 40 char limit
    /// </remarks>
    private static string EnsureUniqueEntryName(HashSet<string> registry, string candidate, string prefix)
    {
        var baseName = string.IsNullOrWhiteSpace(candidate) ? $"{prefix}-{Guid.NewGuid():N}" : candidate.Trim();
        if (baseName.Length > 40)
        {
            baseName = baseName[..40];
        }

        var name = baseName;
        var counter = 2;

        while (!registry.Add(name))
        {
            var suffix = $"-{counter++}";
            var maxLength = 40 - suffix.Length;
            if (maxLength <= 0)
            {
                maxLength = 1;
            }

            var truncated = name.Length > maxLength ? name[..maxLength] : name;
            name = $"{truncated}{suffix}";
        }

        return name;
    }

    /// <summary>
    /// Builds a compact alphanumeric handle for a team, used in AI prompts for team selection.
    /// Creates handles like "duke1", "unc2", "team3" for easy reference in structured output schemas.
    /// </summary>
    /// <param name="team">The tournament team to create a handle for.</param>
    /// <param name="index">Zero-based index of the team in the list (used for uniqueness).</param>
    /// <param name="prefix">Fallback prefix if team has no valid name (e.g., "team").</param>
    /// <returns>A lowercase alphanumeric handle with 1-based index suffix (e.g., "duke1", "unc2").</returns>
    /// <remarks>
    /// Handle creation priority:
    /// 1. Team short name (cleaned to alphanumeric)
    /// 2. Team full name (cleaned to alphanumeric)
    /// 3. "{prefix}{index+1}" if no valid name
    /// 4. First 8 chars of team GUID if all else fails
    /// Always appends 1-based index for guaranteed uniqueness
    /// </remarks>
    private static string BuildTeamHandle(TournamentToTeam team, int index, string prefix)
    {
        var source = TrimToNull(team.TeamShortName) ?? TrimToNull(team.TeamName) ?? $"{prefix}{index + 1}";
        var cleaned = Regex.Replace(source.ToLowerInvariant(), "[^a-z0-9]", string.Empty);
        if (string.IsNullOrWhiteSpace(cleaned))
        {
            var keyValue = team.Key ?? Guid.Empty;
            if (keyValue == Guid.Empty)
            {
                keyValue = Guid.NewGuid();
            }

            cleaned = keyValue.ToString("N")[..8];
        }

        return $"{cleaned}{index + 1}";
    }

    /// <summary>
    /// Builds a persona summary string from user context for use in AI prompts.
    /// Combines persona summary and favorite team into a single sentence-separated string.
    /// </summary>
    /// <param name="context">User persona context containing summary and favorite team information.</param>
    /// <returns>A combined persona string with format "PersonaSummary. Favorite team: TeamName", or null if no data.</returns>
    /// <remarks>
    /// Output examples:
    /// - "Casual fan who enjoys upsets. Favorite team: Duke"
    /// - "Casual fan who enjoys upsets" (if no favorite team)
    /// - "Favorite team: Duke" (if no persona summary)
    /// - null (if no persona data at all)
    /// </remarks>
    private static string? BuildPersonaSummary(UserPersonaContext? context)
    {
        if (context is null)
        {
            return null;
        }

        var parts = new List<string>();

        if (!string.IsNullOrWhiteSpace(context.PersonaSummary))
        {
            parts.Add(context.PersonaSummary);
        }

        if (!string.IsNullOrWhiteSpace(context.FavoriteTeam))
        {
            parts.Add($"Favorite team: {context.FavoriteTeam}");
        }

        return parts.Count == 0 ? null : string.Join(". ", parts);
    }

    /// <summary>
    /// Gets the full display name for a user from the persona context cache.
    /// </summary>
    /// <param name="userId">The unique identifier of the user.</param>
    /// <returns>The user's full name if found in context, otherwise "Fan".</returns>
    private string GetUserDisplayName(Guid userId)
    {
        return _userContextByUserId.TryGetValue(userId, out var context) ? context.FullName : "Fan";
    }

    /// <summary>
    /// Gets the city for a user from the persona context cache.
    /// Used for regionalizing group names and team preferences.
    /// </summary>
    /// <param name="userId">The unique identifier of the user.</param>
    /// <returns>The user's city if found in context, otherwise "National".</returns>
    private string GetUserCity(Guid userId)
    {
        return _userContextByUserId.TryGetValue(userId, out var context) ? context.City : "National";
    }

    /// <summary>
    /// Gets the favorite team for a user from the persona context cache.
    /// Used for thematic group naming and team selection bias.
    /// </summary>
    /// <param name="userId">The unique identifier of the user.</param>
    /// <returns>The user's favorite team name if found in context, otherwise null.</returns>
    private string? GetUserFavoriteTeam(Guid userId)
    {
        return _userContextByUserId.TryGetValue(userId, out var context) ? context.FavoriteTeam : null;
    }

    /// <summary>
    /// Gets the persona summary for a user from the persona context cache.
    /// Persona summary describes the user's basketball fandom style (e.g., "Casual fan who enjoys upsets").
    /// </summary>
    /// <param name="userId">The unique identifier of the user.</param>
    /// <returns>The user's persona summary if found in context, otherwise null.</returns>
    private string? GetPersonaSummary(Guid userId)
    {
        return _userContextByUserId.TryGetValue(userId, out var context) ? context.PersonaSummary : null;
    }

    /// <summary>
    /// Resolves a unique entry name using precomputed AI batch results or individual API call fallback.
    /// Ensures uniqueness across all entries using the provided registry.
    /// </summary>
    /// <param name="entryType">Type of entry being created ("Fantasy" or "Traditional").</param>
    /// <param name="userId">The user creating the entry.</param>
    /// <param name="groupKey">The group this entry belongs to.</param>
    /// <param name="selectedTeamNames">List of selected team names for this entry (for context in AI generation).</param>
    /// <param name="fallbackName">GUID-based fallback name if AI generation fails.</param>
    /// <param name="registry">HashSet tracking used entry names to ensure uniqueness.</param>
    /// <param name="precomputedInfo">Optional precomputed AI result from batch generation (preferred to avoid extra API calls).</param>
    /// <returns>A unique entry name, either AI-generated or fallback-based.</returns>
    /// <remarks>
    /// Process flow:
    /// 1. Uses precomputedInfo if available (from batch API call)
    /// 2. If null, makes individual API call (logs warning as this is inefficient)
    /// 3. Falls back to GUID-based name if AI call fails
    /// 4. Ensures uniqueness by appending -2, -3, etc. if needed
    /// 5. Logs AI narrative if provided (for debugging)
    ///
    /// Performance note:
    /// - Precomputed batch results are preferred (1 API call for 25 entries)
    /// - Individual calls are a fallback and will log warnings
    /// </remarks>
    private async Task<string> ResolveEntryNameAsync(
        string entryType,
        Guid userId,
        Guid groupKey,
        IReadOnlyList<string> selectedTeamNames,
        string fallbackName,
        HashSet<string> registry,
        EntryInfoResult? precomputedInfo = null)
    {
        EntryInfoResult? info = precomputedInfo;

        if (info is null)
        {
            Logger.LogWarning("[ResolveEntryName] Precomputed info is NULL for {EntryType}. Making INDIVIDUAL API call (BAD - should use batch)!", entryType);
            try
            {
                info = await OpenAiGenerator.TryGenerateEntryInfoAsync(new EntryInfoRequest(
                    entryType,
                    GetUserDisplayName(userId),
                    _groupNamesByGroupKey.TryGetValue(groupKey, out var groupName) ? groupName : "Group",
                    _selectedTournament?.Name ?? "Tournament",
                    selectedTeamNames,
                    GetPersonaSummary(userId)));
            }
            catch (Exception ex)
            {
                Logger.LogDebug(ex, "Failed to generate AI entry info for {EntryType}.", entryType);
            }
        }
        else
        {
            Logger.LogDebug("[ResolveEntryName] Using precomputed batch result for {EntryType}. Name: {Name}", entryType, info.Name ?? "NULL");
        }

        var candidate = UseOrFallback(info?.Name, fallbackName);
        var prefix = entryType.Length >= 3 ? entryType[..3].ToUpperInvariant() : "ENT";
        var uniqueName = EnsureUniqueEntryName(registry, candidate, prefix);

        if (!string.IsNullOrWhiteSpace(info?.Narrative))
        {
            Logger.LogTrace("AI narrative for {EntryType} entry {EntryName}: {Narrative}", entryType, uniqueName, info.Narrative);
        }

        return uniqueName;
    }

    /// <summary>
    /// Stores persona context for a fake user, used throughout group and entry generation.
    /// Cached in _userContextByUserId dictionary after user creation.
    /// </summary>
    /// <param name="FullName">User's full name (first + last).</param>
    /// <param name="Username">User's login username (used for generating realistic fallback entry names).</param>
    /// <param name="City">User's city (used for regional group names).</param>
    /// <param name="PersonaSummary">AI-generated description of user's fandom style (e.g., "Casual fan who enjoys upsets").</param>
    /// <param name="FavoriteTeam">User's favorite team (influences group themes and team selection).</param>
    private sealed record UserPersonaContext(string FullName, string Username, string City, string? PersonaSummary, string? FavoriteTeam);

    private string GetNextFallbackEntryName(Guid userId)
    {
        var username = _userContextByUserId.TryGetValue(userId, out var ctx) ? ctx.Username : "fan";
        _entryCountByUserId.TryGetValue(userId, out var count);
        _entryCountByUserId[userId] = count + 1;
        return EntryService.GenerateEntryName(username, count);
    }
}


