using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;
using Ignyte.MOTB.Blazor.Server.Configuration;
using Ignyte.MOTB.BusinessLayer.FakeUsers;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Ignyte.MOTB.Blazor.Server.Services;

/// <summary>
/// Serbian (latinica) localized implementation of fake data generator service using OpenAI API.
/// Generates fake user profiles, group names, entry information, and team selections with Serbian language and localization.
/// </summary>
public sealed class OpenAISerbianFakeDataGeneratorFullService : IOpenAIFakeDataGeneratorService
{
    private const string DefaultBaseUri = "https://api.openai.com/";

    private static readonly JsonNode UserProfileSchema = JsonNode.Parse(
"""
{
    "type": "object",
    "properties": {
        "first_name": { "type": "string" },
        "last_name": { "type": "string" },
        "username": { "type": "string" },
        "email": { "type": "string" },
        "street_address1": { "type": "string" },
        "street_address2": { "type": "string" },
        "city": { "type": "string" },
        "zip_postal_code": { "type": "string" },
        "persona_summary": { "type": "string" },
        "favorite_team": { "type": "string" }
    },
    "required": ["first_name", "last_name", "username", "email"]
}
""")!;


    private static readonly JsonNode GroupNameSchema = JsonNode.Parse(
"""
{
    "type": "object",
    "properties": {
        "name": { "type": "string" },
        "short_name": { "type": "string" },
        "tagline": { "type": "string" }
    },
    "required": ["name", "short_name"]
}
""")!;


    private static readonly JsonNode EntryInfoSchema = JsonNode.Parse(
"""
{
    "type": "object",
    "properties": {
        "name": { "type": "string" },
        "narrative": { "type": "string" }
    },
    "required": ["name"]
}
""")!;


    private static readonly JsonNode TeamSelectionSchema = JsonNode.Parse(
"""
{
    "type": "object",
    "properties": {
        "selected_handles": {
            "type": "array",
            "items": { "type": "string" },
            "minItems": 1
        },
        "rationale": { "type": "string" }
    },
    "required": ["selected_handles"]
}
""")!;


    private readonly HttpClient _httpClient;
    private readonly OpenAiSettings _settings;
    private readonly ILogger<OpenAISerbianFakeDataGeneratorFullService> _logger;
    private readonly JsonSerializerOptions _serializerOptions;
    private readonly object _tokenUsageLock = new();
    private TokenUsageInfo _totalTokenUsage = TokenUsageInfo.Empty;

    private bool IsEnabled => _settings.Enabled && !string.IsNullOrWhiteSpace(_settings.ApiKey);

    public TokenUsageInfo TotalTokenUsage
    {
        get
        {
            lock (_tokenUsageLock)
            {
                return _totalTokenUsage;
            }
        }
    }

    public void ResetTokenUsage()
    {
        lock (_tokenUsageLock)
        {
            _totalTokenUsage = TokenUsageInfo.Empty;
            _logger.LogInformation("[TokenUsage] Reset token usage counter to zero.");
        }
    }

    public OpenAISerbianFakeDataGeneratorFullService(
        HttpClient httpClient,
        IOptions<OpenAiSettings> options,
        ILogger<OpenAISerbianFakeDataGeneratorFullService> logger)
    {
        _httpClient = httpClient;
        _settings = options.Value;
        _logger = logger;
        _serializerOptions = new JsonSerializerOptions(JsonSerializerDefaults.Web)
        {
            PropertyNameCaseInsensitive = true,
            ReadCommentHandling = JsonCommentHandling.Skip,
            WriteIndented = false
        };

        ConfigureHttpClient();
    }

    /// <summary>
    /// Generates a single fake user profile using OpenAI API.
    /// </summary>
    /// <param name="template">Template containing base information (name, address) for the fake user.</param>
    /// <param name="availableTeams">Optional list of team names from the tournament. If provided, favorite_team will be selected from this list.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>
    /// Generated user profile with AI-enhanced username, email, persona summary, and favorite team.
    /// Returns null if generation fails or OpenAI is disabled.
    /// </returns>
    public async Task<GeneratedFakeUserProfile?> TryGenerateUserProfileAsync(
        FakeUser template,
        IReadOnlyList<string>? availableTeams = null,
        IReadOnlyList<string>? excludedUsernames = null,
        IReadOnlyList<string>? excludedEmails = null,
        CancellationToken cancellationToken = default)
    {
        var results = await TryGenerateUserProfilesAsync([template], availableTeams, excludedUsernames, excludedEmails, cancellationToken);
        return results.Count > 0 ? results[0] : null;
    }

    /// <summary>
    /// Generates multiple fake user profiles in batches using OpenAI API.
    /// This method processes templates in configurable batch sizes (default 25) to optimize API usage and performance.
    /// </summary>
    /// <param name="templates">Collection of templates containing base information for fake users.</param>
    /// <param name="availableTeams">Optional list of team names from the tournament. If provided, favorite_team will be selected from this list.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>
    /// Collection of generated profiles. Null entries indicate generation failures (fallback names will be used).
    /// Returns empty array if OpenAI is disabled.
    /// </returns>
    /// <remarks>
    /// Batch processing reduces API calls significantly. For example, 25 users = 1 API call instead of 25.
    /// Configure batch size via OpenAiSettings.UserProfileBatchSize.
    /// When availableTeams is provided, AI will select favorite_team from tournament teams for better persona consistency.
    /// </remarks>
    public async Task<IReadOnlyList<GeneratedFakeUserProfile?>> TryGenerateUserProfilesAsync(
        IReadOnlyList<FakeUser> templates,
        IReadOnlyList<string>? availableTeams = null,
        IReadOnlyList<string>? excludedUsernames = null,
        IReadOnlyList<string>? excludedEmails = null,
        CancellationToken cancellationToken = default)
    {
        if (templates is null)
        {
            throw new ArgumentNullException(nameof(templates));
        }

        if (templates.Count == 0)
        {
            return [];
        }

        var results = new GeneratedFakeUserProfile?[templates.Count];

        if (!IsEnabled)
        {
            _logger.LogWarning("[UserProfiles] OpenAI is DISABLED. Total templates: {Count}. All will use fallback.", templates.Count);
            return results;
        }

        var batchSize = ResolveBatchSize(_settings.UserProfileBatchSize, 10);
        _logger.LogInformation("[UserProfiles] Starting batch generation. Total templates: {TotalCount}, Configured batch size: {ConfiguredSize}, Resolved batch size: {ResolvedSize}",
            templates.Count, _settings.UserProfileBatchSize, batchSize);

        var index = 0;
        var batchNumber = 0;

        foreach (var chunk in templates.Chunk(batchSize))
        {
            batchNumber++;
            _logger.LogInformation("[UserProfiles] Processing batch #{BatchNum}. Chunk size: {ChunkSize}, Starting index: {Index}",
                batchNumber, chunk.Length, index);

            var chunkResults = await GenerateUserProfilesBatchAsync(chunk, availableTeams, excludedUsernames, excludedEmails, cancellationToken);

            _logger.LogInformation("[UserProfiles] Batch #{BatchNum} API returned {ResultCount} results for {RequestCount} requests.",
                batchNumber, chunkResults.Count, chunk.Length);

            for (var i = 0; i < chunk.Length; i++)
            {
                if (chunkResults.Count > i)
                {
                    results[index + i] = chunkResults[i];
                }
                else
                {
                    _logger.LogWarning("[UserProfiles] Batch #{BatchNum} missing result at index {LocalIndex} (global index {GlobalIndex}). Using fallback.",
                        batchNumber, i, index + i);
                }
            }

            index += chunk.Length;
        }

        var successCount = results.Count(r => r != null);
        var fallbackCount = results.Length - successCount;
        _logger.LogInformation("[UserProfiles] Completed. Total: {Total}, AI generated: {Success}, Fallback: {Fallback}",
            results.Length, successCount, fallbackCount);

        return results;
    }

    /// <summary>
    /// Generates a single sports-themed group name using OpenAI API.
    /// </summary>
    /// <param name="request">Request containing tournament info, region, group size, and notable teams.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>
    /// Generated group name with short name (kebab-case) and optional tagline.
    /// Returns null if generation fails or OpenAI is disabled.
    /// </returns>
    public async Task<GroupNameResult?> TryGenerateGroupNameAsync(
        GroupNameRequest request,
        IReadOnlyList<string>? excludedNames = null,
        CancellationToken cancellationToken = default)
    {
        var results = await TryGenerateGroupNamesAsync([request], excludedNames, cancellationToken);
        return results.Count > 0 ? results[0] : null;
    }

    /// <summary>
    /// Generates multiple sports-themed group names in batches using OpenAI API.
    /// Creates evocative names suitable for fan competitions based on tournament and region context.
    /// </summary>
    /// <param name="requests">Collection of group name requests with tournament and region context.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>
    /// Collection of group names with short names and taglines. Null entries indicate failures.
    /// Returns empty array if OpenAI is disabled.
    /// </returns>
    /// <remarks>
    /// Configure batch size via OpenAiSettings.GroupNameBatchSize (default: 25).
    /// Names limited to 40 characters, short names to 20 characters (kebab-case), taglines to 120 characters.
    /// </remarks>
    public async Task<IReadOnlyList<GroupNameResult?>> TryGenerateGroupNamesAsync(
        IReadOnlyList<GroupNameRequest> requests,
        IReadOnlyList<string>? excludedNames = null,
        CancellationToken cancellationToken = default)
    {
        if (requests is null)
        {
            throw new ArgumentNullException(nameof(requests));
        }

        if (requests.Count == 0)
        {
            return [];
        }

        var results = new GroupNameResult?[requests.Count];

        if (!IsEnabled)
        {
            _logger.LogWarning("[GroupNames] OpenAI is DISABLED. Total requests: {Count}. All will use fallback.", requests.Count);
            return results;
        }

        var batchSize = ResolveBatchSize(_settings.GroupNameBatchSize, 10);
        _logger.LogInformation("[GroupNames] Starting batch generation. Total requests: {TotalCount}, Configured batch size: {ConfiguredSize}, Resolved batch size: {ResolvedSize}",
            requests.Count, _settings.GroupNameBatchSize, batchSize);

        var index = 0;
        var batchNumber = 0;

        foreach (var chunk in requests.Chunk(batchSize))
        {
            batchNumber++;
            _logger.LogInformation("[GroupNames] Processing batch #{BatchNum}. Chunk size: {ChunkSize}, Starting index: {Index}",
                batchNumber, chunk.Length, index);

            var chunkResults = await GenerateGroupNamesBatchAsync(chunk, excludedNames, cancellationToken);

            _logger.LogInformation("[GroupNames] Batch #{BatchNum} API returned {ResultCount} results for {RequestCount} requests.",
                batchNumber, chunkResults.Count, chunk.Length);

            for (var i = 0; i < chunk.Length; i++)
            {
                if (chunkResults.Count > i)
                {
                    results[index + i] = chunkResults[i];
                }
                else
                {
                    _logger.LogWarning("[GroupNames] Batch #{BatchNum} missing result at index {LocalIndex} (global index {GlobalIndex}). Using fallback.",
                        batchNumber, i, index + i);
                }
            }

            index += chunk.Length;
        }

        var successCount = results.Count(r => r != null);
        var fallbackCount = results.Length - successCount;
        _logger.LogInformation("[GroupNames] Completed. Total: {Total}, AI generated: {Success}, Fallback: {Fallback}",
            results.Length, successCount, fallbackCount);

        return results;
    }

    /// <summary>
    /// Generates a single tournament entry name and narrative using OpenAI API.
    /// </summary>
    /// <param name="request">Request containing tournament info, user details, and selected teams.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>
    /// Generated entry name (max 40 characters) and narrative (max 180 characters) highlighting strategy or fandom.
    /// Returns null if generation fails or OpenAI is disabled.
    /// </returns>
    public async Task<EntryInfoResult?> TryGenerateEntryInfoAsync(
        EntryInfoRequest request,
        IReadOnlyList<string>? excludedNames = null,
        CancellationToken cancellationToken = default)
    {
        var results = await TryGenerateEntryInfosAsync([request], excludedNames, cancellationToken);
        return results.Count > 0 ? results[0] : null;
    }

    /// <summary>
    /// Generates multiple tournament entry names and narratives in batches using OpenAI API.
    /// Creates expressive, personalized names based on user persona, selected teams, and tournament context.
    /// </summary>
    /// <param name="requests">Collection of entry info requests with user and team context.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>
    /// Collection of entry names and narratives. Null entries indicate failures (fallback names will be used).
    /// Returns empty array if OpenAI is disabled.
    /// </returns>
    /// <remarks>
    /// Configure batch size via OpenAiSettings.EntryInfoBatchSize (default: 25).
    /// This is the most frequently used batch method - Fantasy/Traditional entries extensively use this.
    /// Batch processing dramatically improves performance: 25 entries = 1 API call vs 25 individual calls.
    /// </remarks>
    public async Task<IReadOnlyList<EntryInfoResult?>> TryGenerateEntryInfosAsync(
        IReadOnlyList<EntryInfoRequest> requests,
        IReadOnlyList<string>? excludedNames = null,
        CancellationToken cancellationToken = default)
    {
        if (requests is null)
        {
            throw new ArgumentNullException(nameof(requests));
        }

        if (requests.Count == 0)
        {
            return [];
        }

        var results = new EntryInfoResult?[requests.Count];

        if (!IsEnabled)
        {
            _logger.LogWarning("[EntryInfos] OpenAI is DISABLED. Total requests: {Count}. All will use fallback.", requests.Count);
            return results;
        }

        var batchSize = ResolveBatchSize(_settings.EntryInfoBatchSize, 10);
        _logger.LogInformation("[EntryInfos] Starting batch generation. Total requests: {TotalCount}, Configured batch size: {ConfiguredSize}, Resolved batch size: {ResolvedSize}",
            requests.Count, _settings.EntryInfoBatchSize, batchSize);

        var index = 0;
        var batchNumber = 0;

        foreach (var chunk in requests.Chunk(batchSize))
        {
            batchNumber++;
            _logger.LogInformation("[EntryInfos] Processing batch #{BatchNum}. Chunk size: {ChunkSize}, Starting index: {Index}",
                batchNumber, chunk.Length, index);

            var chunkResults = await GenerateEntryInfosBatchAsync(chunk, excludedNames, cancellationToken);

            _logger.LogInformation("[EntryInfos] Batch #{BatchNum} API returned {ResultCount} results for {RequestCount} requests.",
                batchNumber, chunkResults.Count, chunk.Length);

            for (var i = 0; i < chunk.Length; i++)
            {
                if (chunkResults.Count > i)
                {
                    results[index + i] = chunkResults[i];
                }
                else
                {
                    _logger.LogWarning("[EntryInfos] Batch #{BatchNum} missing result at index {LocalIndex} (global index {GlobalIndex}). Using fallback.",
                        batchNumber, i, index + i);
                }
            }

            index += chunk.Length;
        }

        var successCount = results.Count(r => r != null);
        var fallbackCount = results.Length - successCount;
        _logger.LogInformation("[EntryInfos] Completed. Total: {Total}, AI generated: {Success}, Fallback: {Fallback}",
            results.Length, successCount, fallbackCount);

        return results;
    }

    /// <summary>
    /// Uses OpenAI API to intelligently select teams for a tournament entry based on strategy, budget constraints, and persona.
    /// </summary>
    /// <param name="request">Request containing available teams, budget constraints, and persona preferences.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>
    /// Collection of selected team keys that fit the budget and match the strategic approach.
    /// Returns empty collection if generation fails, OpenAI is disabled, or no teams available.
    /// </returns>
    /// <remarks>
    /// AI considers costs, seeds, regions, team win probabilities, and user persona to make balanced selections.
    /// This is used for Fantasy entry team selection where AI picks teams based on strategy.
    /// </remarks>
    public async Task<IReadOnlyList<Guid>> TrySelectTeamKeysAsync(
        TeamSelectionRequest request,
        CancellationToken cancellationToken = default)
    {
        if (!IsEnabled || request.Teams.Count == 0)
        {
            return [];
        }

        var teamsContext = string.Join("\r\n", request.Teams.Select(team =>
            $"- Handle: {team.Handle}, Ime: {team.DisplayName}, Cena: {team.SalaryCost}, Pozicija: {team.Seed?.ToString() ?? "?"}, Region: {team.Region ?? "?"}, VerovatnocaPobede: {team.WinProbability?.ToString("F2") ?? "?"}"));

        const string systemPrompt = "Odaberi uravnotežene kombinacije timova za unose turnira. Poštuj ograničenje budžeta. Odgovori samo sa JSON.";

        var userPromptBuilder = new StringBuilder();
        userPromptBuilder.AppendLine($"Tip unosa: {request.EntryType}");
        userPromptBuilder.AppendLine($"Turnir: {request.TournamentName}");
        if (!string.IsNullOrWhiteSpace(request.PersonaSummary))
        {
            userPromptBuilder.AppendLine($"Rezime persone: {request.PersonaSummary}");
        }
        userPromptBuilder.AppendLine($"Ograničenje budžeta: {request.SalaryCap}");
        userPromptBuilder.AppendLine($"Željeni broj timova: {request.DesiredTeamCount}");
        userPromptBuilder.AppendLine("Dostupni timovi:");
        userPromptBuilder.AppendLine(teamsContext);
        userPromptBuilder.AppendLine();
        userPromptBuilder.AppendLine("Vrati handle-ove za timove koji se najbolje uklapaju u strategiju, ostajući u okviru budžeta.");

        var payload = await ExecuteChatCompletionAsync(
            schemaName: "team_selection_payload",
            schema: TeamSelectionSchema,
            systemPrompt,
            userPromptBuilder.ToString(),
            cancellationToken);

        if (payload is null ||
            !payload.Value.TryGetProperty("selected_handles", out var handlesNode) ||
            handlesNode.ValueKind != JsonValueKind.Array)
        {
            return [];
        }

        var handleLookup = request.Teams.ToDictionary(t => t.Handle, t => t.Key, StringComparer.OrdinalIgnoreCase);

        var selectedKeys = new List<Guid>();
        foreach (var handleElement in handlesNode.EnumerateArray())
        {
            if (handleElement.ValueKind != JsonValueKind.String)
            {
                continue;
            }

            var handle = handleElement.GetString();
            if (string.IsNullOrWhiteSpace(handle))
            {
                continue;
            }

            if (handleLookup.TryGetValue(handle.Trim(), out var key) && !selectedKeys.Contains(key))
            {
                selectedKeys.Add(key);
            }
        }

        return selectedKeys;
    }

    /// <summary>
    /// Uses OpenAI API to intelligently select teams for multiple tournament entries in batches.
    /// Processes multiple team selection requests simultaneously to optimize API usage and performance.
    /// </summary>
    /// <param name="requests">Collection of team selection requests to be processed in batches.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>
    /// Collection of team key selections, one list per request, preserving entry order.
    /// Empty lists indicate failures for individual requests.
    /// Returns empty collection if OpenAI is disabled or no requests provided.
    /// </returns>
    /// <remarks>
    /// Batch processing dramatically improves performance: 60 requests = 3 API calls vs 60 individual calls.
    /// Configure batch size via OpenAiSettings.TeamSelectionBatchSize (default: 25).
    /// </remarks>
    public async Task<IReadOnlyList<IReadOnlyList<Guid>>> TrySelectTeamKeysBatchAsync(
        IReadOnlyList<TeamSelectionRequest> requests,
        CancellationToken cancellationToken = default)
    {
        if (requests is null)
        {
            throw new ArgumentNullException(nameof(requests));
        }

        if (requests.Count == 0)
        {
            return [];
        }

        var results = new List<Guid>[requests.Count];
        for (var i = 0; i < results.Length; i++)
        {
            results[i] = [];
        }

        if (!IsEnabled)
        {
            _logger.LogWarning("[TeamSelectionBatch] OpenAI is DISABLED. Total requests: {Count}. All will use fallback.", requests.Count);
            return results;
        }

        var batchSize = ResolveBatchSize(_settings.TeamSelectionBatchSize, 10);
        _logger.LogInformation("[TeamSelectionBatch] Starting batch generation. Total requests: {TotalCount}, Configured batch size: {ConfiguredSize}, Resolved batch size: {ResolvedSize}",
            requests.Count, _settings.TeamSelectionBatchSize, batchSize);

        var index = 0;
        var batchNumber = 0;

        foreach (var chunk in requests.Chunk(batchSize))
        {
            batchNumber++;
            _logger.LogInformation("[TeamSelectionBatch] Processing batch #{BatchNum}. Chunk size: {ChunkSize}, Starting index: {Index}",
                batchNumber, chunk.Length, index);

            var chunkResults = await GenerateTeamSelectionsBatchAsync(chunk, cancellationToken);

            _logger.LogInformation("[TeamSelectionBatch] Batch #{BatchNum} API returned {ResultCount} results for {RequestCount} requests.",
                batchNumber, chunkResults.Count, chunk.Length);

            for (var i = 0; i < chunk.Length; i++)
            {
                if (chunkResults.Count > i)
                {
                    results[index + i] = chunkResults[i].ToList();
                }
                else
                {
                    _logger.LogWarning("[TeamSelectionBatch] Batch #{BatchNum} missing result at index {LocalIndex} (global index {GlobalIndex}). Using fallback.",
                        batchNumber, i, index + i);
                }
            }

            index += chunk.Length;
        }

        var successCount = results.Count(r => r.Count > 0);
        var fallbackCount = results.Length - successCount;
        _logger.LogInformation("[TeamSelectionBatch] Completed. Total: {Total}, AI generated: {Success}, Fallback: {Fallback}",
            results.Length, successCount, fallbackCount);

        return results;
    }

    /// <summary>
    /// Internal method that generates a batch of user profiles via a single OpenAI API call.
    /// </summary>
    /// <param name="templates">Batch of user templates to process.</param>
    /// <param name="availableTeams">Optional list of tournament team names for favorite_team selection.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Collection of generated profiles matching input order. Null entries indicate parsing failures.</returns>
    private async Task<IReadOnlyList<GeneratedFakeUserProfile?>> GenerateUserProfilesBatchAsync(
        IReadOnlyList<FakeUser> templates,
        IReadOnlyList<string>? availableTeams,
        IReadOnlyList<string>? excludedUsernames,
        IReadOnlyList<string>? excludedEmails,
        CancellationToken cancellationToken)
    {
        const string batchPropertyName = "items";
        const string systemPrompt = "Kreiraj sintetičke ali verodostojne persone sportskih navijača za interno testiranje. Uvek vrati JSON koji odgovara navedenom schemu.";

        var userPromptBuilder = new StringBuilder();
        userPromptBuilder.AppendLine($"Kreiraj {templates.Count} jedinstvene persone. Odgovori sa JSON objektom koji sadrži \"{batchPropertyName}\" niz koji čuva redosled.");
        for (var i = 0; i < templates.Count; i++)
        {
            var template = templates[i];
            userPromptBuilder.AppendLine($"Persona {i + 1}:");
            userPromptBuilder.AppendLine($"- Ime: {template.FirstName}");
            userPromptBuilder.AppendLine($"- Prezime: {template.LastName}");
            userPromptBuilder.AppendLine($"- Grad: {template.City}");
            userPromptBuilder.AppendLine($"- Ulica: {template.StreetAddress1} {template.StreetAddress2}");
            userPromptBuilder.AppendLine($"- Poštanski broj: {template.ZipPostalCode}");
            userPromptBuilder.AppendLine();
        }

        userPromptBuilder.AppendLine("Zahtevi za svaku personu:");
        userPromptBuilder.AppendLine("- VAŽNO: Potpuno IGNORIŠI navedena imena i prezimena iznad. Kreiraj POTPUNO NOVA srpska imena.");
        userPromptBuilder.AppendLine("- first_name: SAMO tradicionalna srpska imena (npr. Marko, Ana, Nikola, Jovana, Milan, Milica, Stefan, Jelena, Aleksandar, Tamara)");
        userPromptBuilder.AppendLine("- last_name: SAMO tradicionalna srpska prezimena (npr. Petrović, Jovanović, Nikolić, Đorđević, Marković, Ilić, Stanković, Pavlović, Popović, Todorović)");
        userPromptBuilder.AppendLine("- STROGO ZABRANJENO: Ne koristiti engleska, španska, nemacka ili bilo kakva strana imena/prezimena");
        userPromptBuilder.AppendLine("- STROGO ZABRANJENO: Ne kombinovati srpska imena sa stranim prezimenima (npr. NIKAD 'Jovan Newton', 'Vesna Stuart')");
        userPromptBuilder.AppendLine("- Koristi SAMO slova srpske latinične abecede: a-z, č, ć, dž, đ, lj, nj, š, ž (bez q, w, x, y)");
        userPromptBuilder.AppendLine("- username: Format 'ime.prezime' (samo mala slova, tačka kao separator, bez dijakritika: c umesto č/ć, dj umesto đ, s umesto š, z umesto ž). Primer: 'marko.petrovic', 'ana.jovanovic'");
        userPromptBuilder.AppendLine("- email: Format username@domen koristeći prave email provajdere.  Maksimalna raznolikost između email domena iz liste gmail.com, yahoo.com, outlook.com, hotmail.com, protonmail.com, mailinator.com, gmx.com, icloud.com, zoho.com, yandex.com, qq.com, 163.com, fastmail.com, mail.ru, koristi sve nemoj birati samo poznate. Primeri: 'marko.petrovic@gmail.com', 'ana.jovanovic@yahoo.com', 'nenad.nikolic@outlook.com'");

        // Add exclusion constraints to prevent duplicates
        if (excludedUsernames is { Count: > 0 })
        {
            var excludedList = string.Join(", ", excludedUsernames.Take(50)); // Limit to 50 to avoid token overflow
            userPromptBuilder.AppendLine($"- VAŽNO: Korisničko ime NE SME biti nijedno od ovih postojećih korisničkih imena: {excludedList}");
        }
        if (excludedEmails is { Count: > 0 })
        {
            var excludedList = string.Join(", ", excludedEmails.Take(50)); // Limit to 50 to avoid token overflow
            userPromptBuilder.AppendLine($"- VAŽNO: Email NE SME biti nijedno od ovih postojećih email adresa: {excludedList}");
        }

        userPromptBuilder.AppendLine("- Navedi opcioni rezime persone (<=120 karaktera) i omiljeni tim.");

        if (availableTeams is { Count: > 0 })
        {
            var teamsList = string.Join(", ", availableTeams.Take(20)); // Limit to first 20 teams to avoid token overflow
            userPromptBuilder.AppendLine($"- Dostupni timovi na turniru: {teamsList}");
            userPromptBuilder.AppendLine("- favorite_team MORA biti odabran sa liste dostupnih timova iznad.");
        }

        userPromptBuilder.AppendLine("- Zahtevi za adresu (samo Srbija):");
        userPromptBuilder.AppendLine("  * street_address1: Koristi raznovrsne tipove ulica (Ulica, Bulevar, Trg, Put, Sokak, Kej) sa različitim imenima i brojevima (1-200)");
        userPromptBuilder.AppendLine("  * street_address2: Broj stana/jedinice ako je primenljivo (npr., 'Stan 4B', 'Lokal 302') ili ostavi prazno");
        userPromptBuilder.AppendLine("  * city: Koristi raznovrsne srpske gradove iz različitih regiona. Kombinuj velike gradove (Beograd, Novi Sad, Niš) sa manjim (Kragujevac, Subotica, Čačak, Kraljevo, itd.)");
        userPromptBuilder.AppendLine("  * zip_postal_code: Važeći 5-cifreni poštanski broj koji odgovara gradu");
        userPromptBuilder.AppendLine("  * VAŽNO: Maksimalna raznolikost - varijraj gradove, tipove ulica, imena i brojeve značajno");
        userPromptBuilder.AppendLine($"Vrati samo JSON objekat sa '{batchPropertyName}' nizom na vrhovnom nivou.");

        var schema = BuildArraySchema(UserProfileSchema, templates.Count, batchPropertyName);
        var payload = await ExecuteChatCompletionAsync(
            schemaName: "fake_user_profile_batch",
            schema: schema,
            systemPrompt,
            userPromptBuilder.ToString(),
            cancellationToken);

        var results = new GeneratedFakeUserProfile?[templates.Count];
        if (payload is null)
        {
            _logger.LogWarning("OpenAI did not return batch persona payload for {Count} templates.", templates.Count);
            return results;
        }

        if (!TryGetArrayProperty(payload.Value, batchPropertyName, out var payloadArray))
        {
            _logger.LogWarning("OpenAI batch persona payload missing '{Property}' array for {Count} templates.", batchPropertyName, templates.Count);
            return results;
        }

        if (payloadArray.GetArrayLength() != templates.Count)
        {
            _logger.LogWarning("Persona batch size mismatch. Requested {Requested} but received {Received}.", templates.Count, payloadArray.GetArrayLength());
        }

        var limit = Math.Min(payloadArray.GetArrayLength(), templates.Count);
        for (var i = 0; i < limit; i++)
        {
            var element = payloadArray[i];
            if (element.ValueKind != JsonValueKind.Object)
            {
                continue;
            }

            results[i] = MapUserProfile(templates[i], element);
        }

        return results;
    }


    /// <summary>
    /// Internal method that generates a batch of group names via a single OpenAI API call.
    /// </summary>
    /// <param name="requests">Batch of group name requests to process.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Collection of generated group names matching input order. Null entries indicate parsing failures.</returns>
    private async Task<IReadOnlyList<GroupNameResult?>> GenerateGroupNamesBatchAsync(
        IReadOnlyList<GroupNameRequest> requests,
        IReadOnlyList<string>? excludedNames,
        CancellationToken cancellationToken)
    {
        const string batchPropertyName = "items";
        var systemPrompt = "Kreiraj evokativna, sportski tematska imena grupa za takmičenja navijača. Odgovori sa JSON koji odgovara navedenom schemu.";

        var userPromptBuilder = new StringBuilder();
        userPromptBuilder.AppendLine($"Kreiraj {requests.Count} opise grupa. Vrati JSON objekat sa \"{batchPropertyName}\" nizom u odgovarajućem redosledu.");
        for (var i = 0; i < requests.Count; i++)
        {
            var request = requests[i];
            var notableTeamsText = request.NotableTeams is { Count: > 0 }
                ? string.Join(", ", request.NotableTeams)
                : "n/a";

            userPromptBuilder.AppendLine($"Grupa {i + 1}:");
            userPromptBuilder.AppendLine($"- Turnir: {request.TournamentName}");
            userPromptBuilder.AppendLine($"- Tip: {(request.IsFantasy ? "Fantasy" : "Traditional")}");
            userPromptBuilder.AppendLine($"- Veličina grupe: {request.GroupSize}");
            userPromptBuilder.AppendLine($"- Region ili grad: {request.Region}");
            userPromptBuilder.AppendLine($"- Značajni timovi: {notableTeamsText}");
            userPromptBuilder.AppendLine($"- Postojeća tema: {request.ExistingTheme ?? "nema"}");
            userPromptBuilder.AppendLine();
        }

        userPromptBuilder.AppendLine("Ograničenja za svaku grupu:");
        userPromptBuilder.AppendLine("- Ime <= 40 karaktera, prirodno fraziranje.");
        userPromptBuilder.AppendLine("- short_name mora biti kebab-case <= 20 karaktera.");
        userPromptBuilder.AppendLine("- Opcioni slogan <= 120 karaktera, ton svlačionice.");

        // Add exclusion constraints to prevent duplicates
        if (excludedNames is { Count: > 0 })
        {
            var excludedList = string.Join(", ", excludedNames.Take(50)); // Limit to 50 to avoid token overflow
            userPromptBuilder.AppendLine($"- VAŽNO: Ime grupe NE SME biti nijedno od ovih postojećih imena: {excludedList}");
        }

        userPromptBuilder.AppendLine($"Vrati samo JSON objekat sa '{batchPropertyName}' nizom na vrhovnom nivou.");

        var schema = BuildArraySchema(GroupNameSchema, requests.Count, batchPropertyName);
        var payload = await ExecuteChatCompletionAsync(
            schemaName: "group_name_batch",
            schema: schema,
            systemPrompt,
            userPromptBuilder.ToString(),
            cancellationToken);

        var results = new GroupNameResult?[requests.Count];
        if (payload is null)
        {
            _logger.LogWarning("OpenAI did not return batch group name payload for {Count} requests.", requests.Count);
            return results;
        }

        if (!TryGetArrayProperty(payload.Value, batchPropertyName, out var payloadArray))
        {
            _logger.LogWarning("OpenAI batch group name payload missing '{Property}' array for {Count} requests.", batchPropertyName, requests.Count);
            return results;
        }

        if (payloadArray.GetArrayLength() != requests.Count)
        {
            _logger.LogWarning("Group name batch size mismatch. Requested {Requested} but received {Received}.", requests.Count, payloadArray.GetArrayLength());
        }

        var limit = Math.Min(payloadArray.GetArrayLength(), requests.Count);
        for (var i = 0; i < limit; i++)
        {
            var element = payloadArray[i];
            if (element.ValueKind != JsonValueKind.Object)
            {
                continue;
            }

            if (TryMapGroupName(element, out var result))
            {
                results[i] = result;
            }
        }

        return results;
    }


    /// <summary>
    /// Internal method that generates a batch of entry info (names and narratives) via a single OpenAI API call.
    /// </summary>
    /// <param name="requests">Batch of entry info requests to process.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Collection of generated entry info matching input order. Null entries indicate parsing failures.</returns>
    private async Task<IReadOnlyList<EntryInfoResult?>> GenerateEntryInfosBatchAsync(
        IReadOnlyList<EntryInfoRequest> requests,
        IReadOnlyList<string>? excludedNames,
        CancellationToken cancellationToken)
    {
        const string batchPropertyName = "items";
        var systemPrompt = "Kreiraj ekspresivna imena unosa i narative za sportske izbore na turniru. Odgovori sa JSON koji odgovara navedenom schemu.";

        var userPromptBuilder = new StringBuilder();
        userPromptBuilder.AppendLine($"Kreiraj {requests.Count} opise unosa. Vrati JSON objekat sa \"{batchPropertyName}\" nizom u istom redosledu.");
        for (var i = 0; i < requests.Count; i++)
        {
            var request = requests[i];
            var teamsFragment = request.SelectedTeamNames.Count == 0
                ? "Nema"
                : string.Join(", ", request.SelectedTeamNames);

            userPromptBuilder.AppendLine($"Unos {i + 1}:");
            userPromptBuilder.AppendLine($"- Turnir: {request.TournamentName}");
            userPromptBuilder.AppendLine($"- Tip unosa: {request.EntryType}");
            userPromptBuilder.AppendLine($"- Grupa: {request.GroupName}");
            userPromptBuilder.AppendLine($"- Korisnik: {request.UserFullName}");
            if (!string.IsNullOrWhiteSpace(request.PersonaSummary))
            {
                userPromptBuilder.AppendLine($"- Rezime persone: {request.PersonaSummary}");
            }
            userPromptBuilder.AppendLine($"- Zaključani timovi: {teamsFragment}");
            userPromptBuilder.AppendLine();
        }

        userPromptBuilder.AppendLine("Ograničenja za svaki unos:");
        userPromptBuilder.AppendLine("- Ime max 40 karaktera, izbegavaj generičke placeholder-e.");
        userPromptBuilder.AppendLine("- Narativ <= 180 karaktera, istakni strategiju ili navijanje.");

        // Add exclusion constraints to prevent duplicates
        if (excludedNames is { Count: > 0 })
        {
            var excludedList = string.Join(", ", excludedNames.Take(50)); // Limit to 50 to avoid token overflow
            userPromptBuilder.AppendLine($"- VAŽNO: Ime unosa NE SME biti nijedno od ovih postojećih imena: {excludedList}");
        }

        userPromptBuilder.AppendLine($"Vrati samo JSON objekat sa '{batchPropertyName}' nizom na vrhovnom nivou.");

        var schema = BuildArraySchema(EntryInfoSchema, requests.Count, batchPropertyName);
        var payload = await ExecuteChatCompletionAsync(
            schemaName: "entry_info_batch",
            schema: schema,
            systemPrompt,
            userPromptBuilder.ToString(),
            cancellationToken);

        var results = new EntryInfoResult?[requests.Count];
        if (payload is null)
        {
            _logger.LogWarning("OpenAI did not return batch entry info payload for {Count} requests.", requests.Count);
            return results;
        }

        if (!TryGetArrayProperty(payload.Value, batchPropertyName, out var payloadArray))
        {
            _logger.LogWarning("OpenAI batch entry info payload missing '{Property}' array for {Count} requests.", batchPropertyName, requests.Count);
            return results;
        }

        if (payloadArray.GetArrayLength() != requests.Count)
        {
            _logger.LogWarning("Entry info batch size mismatch. Requested {Requested} but received {Received}.", requests.Count, payloadArray.GetArrayLength());
        }

        var limit = Math.Min(payloadArray.GetArrayLength(), requests.Count);
        for (var i = 0; i < limit; i++)
        {
            var element = payloadArray[i];
            if (element.ValueKind != JsonValueKind.Object)
            {
                continue;
            }

            var info = MapEntryInfo(element);
            if (info is not null)
            {
                results[i] = info;
            }
        }

        return results;
    }

    /// <summary>
    /// Internal method that generates a batch of team selections via a single OpenAI API call.
    /// </summary>
    /// <param name="requests">Batch of team selection requests to process.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Collection of lists of selected team keys matching input order. Empty lists indicate parsing failures.</returns>
    private async Task<IReadOnlyList<IReadOnlyList<Guid>>> GenerateTeamSelectionsBatchAsync(
        IReadOnlyList<TeamSelectionRequest> requests,
        CancellationToken cancellationToken)
    {
        const string batchPropertyName = "items";
        const string systemPrompt = "Odaberi uravnotežene kombinacije timova za unose turnira. Poštuj ograničenja budžeta. Odgovori samo sa JSON.";

        var userPromptBuilder = new StringBuilder();
        userPromptBuilder.AppendLine($"Kreiraj {requests.Count} selekcija timova. Vrati JSON objekat sa \"{batchPropertyName}\" nizom u istom redosledu.");

        for (var i = 0; i < requests.Count; i++)
        {
            var request = requests[i];
            var teamsContext = string.Join("\r\n  ", request.Teams.Select(team =>
                $"Handle: {team.Handle}, Ime: {team.DisplayName}, Cena: {team.SalaryCost}, Pozicija: {team.Seed?.ToString() ?? "?"}, Region: {team.Region ?? "?"}, VerovatnocaPobede: {team.WinProbability?.ToString("F2") ?? "?"}"));

            userPromptBuilder.AppendLine($"Selekcija {i + 1}:");
            userPromptBuilder.AppendLine($"- Tip unosa: {request.EntryType}");
            userPromptBuilder.AppendLine($"- Turnir: {request.TournamentName}");
            if (!string.IsNullOrWhiteSpace(request.PersonaSummary))
            {
                userPromptBuilder.AppendLine($"- Rezime persone: {request.PersonaSummary}");
            }
            userPromptBuilder.AppendLine($"- Ograničenje budžeta: {request.SalaryCap}");
            userPromptBuilder.AppendLine($"- Željeni broj timova: {request.DesiredTeamCount}");
            userPromptBuilder.AppendLine("- Dostupni timovi:");
            userPromptBuilder.AppendLine($"  {teamsContext}");
            userPromptBuilder.AppendLine();
        }

        userPromptBuilder.AppendLine("Zahtevi za svaku selekciju:");
        userPromptBuilder.AppendLine("- Vrati handle-ove timova koji odgovaraju strategiji i ostaju u okviru budžeta.");
        userPromptBuilder.AppendLine("- Svaka selekcija treba da ima jedinstveni selected_handles niz.");
        userPromptBuilder.AppendLine($"Vrati samo JSON objekat sa '{batchPropertyName}' nizom na vrhovnom nivou.");

        var schema = BuildArraySchema(TeamSelectionSchema, requests.Count, batchPropertyName);
        var payload = await ExecuteChatCompletionAsync(
            schemaName: "team_selection_batch",
            schema: schema,
            systemPrompt,
            userPromptBuilder.ToString(),
            cancellationToken);

        var results = new List<Guid>[requests.Count];
        for (var i = 0; i < results.Length; i++)
        {
            results[i] = [];
        }

        if (payload is null)
        {
            _logger.LogWarning("OpenAI did not return batch team selection payload for {Count} requests.", requests.Count);
            return results;
        }

        if (!TryGetArrayProperty(payload.Value, batchPropertyName, out var payloadArray))
        {
            _logger.LogWarning("OpenAI batch team selection payload missing '{Property}' array for {Count} requests.", batchPropertyName, requests.Count);
            return results;
        }

        if (payloadArray.GetArrayLength() != requests.Count)
        {
            _logger.LogWarning("Team selection batch size mismatch. Requested {Requested} but received {Received}.", requests.Count, payloadArray.GetArrayLength());
        }

        var limit = Math.Min(payloadArray.GetArrayLength(), requests.Count);
        for (var i = 0; i < limit; i++)
        {
            var element = payloadArray[i];
            if (element.ValueKind != JsonValueKind.Object)
            {
                continue;
            }

            var handleLookup = requests[i].Teams.ToDictionary(t => t.Handle, t => t.Key, StringComparer.OrdinalIgnoreCase);

            if (element.TryGetProperty("selected_handles", out var handlesNode) &&
                handlesNode.ValueKind == JsonValueKind.Array)
            {
                var selectedKeys = new List<Guid>();
                foreach (var handleElement in handlesNode.EnumerateArray())
                {
                    if (handleElement.ValueKind != JsonValueKind.String)
                    {
                        continue;
                    }

                    var handle = handleElement.GetString();
                    if (string.IsNullOrWhiteSpace(handle))
                    {
                        continue;
                    }

                    if (handleLookup.TryGetValue(handle.Trim(), out var key) && !selectedKeys.Contains(key))
                    {
                        selectedKeys.Add(key);
                    }
                }

                results[i] = selectedKeys;
            }
        }

        return results;
    }

    /// <summary>
    /// Validates and clamps batch size configuration to acceptable range (1-100).
    /// </summary>
    /// <param name="configuredValue">Configured batch size from settings.</param>
    /// <param name="fallback">Fallback value if configured value is invalid.</param>
    /// <returns>Valid batch size clamped between 1 and 100.</returns>
    private static int ResolveBatchSize(int configuredValue, int fallback)
    {
        var candidate = configuredValue <= 0 ? fallback : configuredValue;
        return Math.Clamp(candidate, 1, 100);
    }

    /// <summary>
    /// Builds a JSON schema for batch API responses with an items array.
    /// </summary>
    /// <param name="referenceSchema">Schema for individual items in the array.</param>
    /// <param name="itemCount">Expected number of items (used for minItems/maxItems constraints).</param>
    /// <param name="propertyName">Name of the array property in the response.</param>
    /// <returns>JSON schema object with array property constraints.</returns>
    private static JsonNode BuildArraySchema(JsonNode referenceSchema, int itemCount, string propertyName)
    {
        var itemsSchema = new JsonObject
        {
            ["type"] = "array",
            ["items"] = referenceSchema.DeepClone()
        };

        if (itemCount > 0)
        {
            itemsSchema["minItems"] = 1;
            itemsSchema["maxItems"] = itemCount;
        }

        var properties = new JsonObject
        {
            [propertyName] = itemsSchema
        };

        return new JsonObject
        {
            ["type"] = "object",
            ["properties"] = properties,
            ["required"] = new JsonArray(propertyName)
        };
    }

    /// <summary>
    /// Attempts to extract an array property from a JSON element.
    /// </summary>
    /// <param name="element">JSON element to search.</param>
    /// <param name="propertyName">Name of the array property.</param>
    /// <param name="arrayElement">Output parameter containing the array element if found.</param>
    /// <returns>True if property exists and is an array; otherwise false.</returns>
    private static bool TryGetArrayProperty(JsonElement element, string propertyName, out JsonElement arrayElement)
    {
        arrayElement = default;
        if (element.ValueKind != JsonValueKind.Object)
        {
            return false;
        }

        if (!element.TryGetProperty(propertyName, out var property) || property.ValueKind != JsonValueKind.Array)
        {
            return false;
        }

        arrayElement = property;
        return true;
    }

    /// <summary>
    /// Maps OpenAI JSON response to a GeneratedFakeUserProfile object, using template as fallback for missing fields.
    /// </summary>
    /// <param name="template">Original user template providing fallback values.</param>
    /// <param name="payload">JSON element containing AI-generated user profile data.</param>
    /// <returns>Generated user profile with AI-enhanced or fallback values.</returns>
    private static GeneratedFakeUserProfile MapUserProfile(FakeUser template, JsonElement payload)
    {
        string GetOrDefault(string name, string fallback) => TryGetString(payload, name, out var value) ? value : fallback;
        string? GetOptional(string name) => GetOptionalString(payload, name);

        return new GeneratedFakeUserProfile(
            FirstName: GetOrDefault("first_name", template.FirstName),
            LastName: GetOrDefault("last_name", template.LastName),
            Username: GetOrDefault("username", template.Username),
            Email: GetOrDefault("email", template.Email),
            StreetAddress1: GetOrDefault("street_address1", template.StreetAddress1),
            StreetAddress2: GetOrDefault("street_address2", template.StreetAddress2),
            City: GetOrDefault("city", template.City),
            ZipPostalCode: GetOrDefault("zip_postal_code", template.ZipPostalCode),
            PersonaSummary: GetOptional("persona_summary"),
            FavoriteTeam: GetOptional("favorite_team"));
    }

    /// <summary>
    /// Attempts to map OpenAI JSON response to a GroupNameResult object.
    /// </summary>
    /// <param name="payload">JSON element containing group name data.</param>
    /// <param name="result">Output parameter containing the mapped result if successful.</param>
    /// <returns>True if required fields (name, short_name) are present; otherwise false.</returns>
    private static bool TryMapGroupName(JsonElement payload, out GroupNameResult result)
    {
        result = default!;

        if (!TryGetString(payload, "name", out var name))
        {
            return false;
        }

        if (!TryGetString(payload, "short_name", out var shortName))
        {
            return false;
        }

        var tagline = GetOptionalString(payload, "tagline");
        result = new GroupNameResult(name, shortName, tagline);
        return true;
    }

    /// <summary>
    /// Maps OpenAI JSON response to an EntryInfoResult object.
    /// </summary>
    /// <param name="payload">JSON element containing entry info data.</param>
    /// <returns>Entry info result if 'name' field is present; otherwise null.</returns>
    private static EntryInfoResult? MapEntryInfo(JsonElement payload)
    {
        if (!TryGetString(payload, "name", out var name))
        {
            return null;
        }

        var narrative = GetOptionalString(payload, "narrative");
        return new EntryInfoResult(name, narrative);
    }

    /// <summary>
    /// Attempts to extract a required non-empty string property from a JSON element.
    /// </summary>
    /// <param name="element">JSON element to search.</param>
    /// <param name="propertyName">Name of the string property.</param>
    /// <param name="value">Output parameter containing the trimmed string value if found.</param>
    /// <returns>True if property exists, is a string, and is not empty; otherwise false.</returns>
    private static bool TryGetString(JsonElement element, string propertyName, out string value)
    {
        value = string.Empty;
        if (!element.TryGetProperty(propertyName, out var property) || property.ValueKind != JsonValueKind.String)
        {
            return false;
        }

        var candidate = property.GetString();
        if (string.IsNullOrWhiteSpace(candidate))
        {
            return false;
        }

        value = candidate.Trim();
        return true;
    }

    /// <summary>
    /// Extracts an optional string property from a JSON element.
    /// </summary>
    /// <param name="element">JSON element to search.</param>
    /// <param name="propertyName">Name of the string property.</param>
    /// <returns>Trimmed string value if property exists and is not empty; otherwise null.</returns>
    private static string? GetOptionalString(JsonElement element, string propertyName)
    {
        if (!element.TryGetProperty(propertyName, out var property) || property.ValueKind != JsonValueKind.String)
        {
            return null;
        }

        var candidate = property.GetString();
        return string.IsNullOrWhiteSpace(candidate) ? null : candidate.Trim();
    }

    /// <summary>
    /// Configures the HTTP client with OpenAI API authentication, base address, and timeout settings.
    /// </summary>
    private void ConfigureHttpClient()
    {
        if (!IsEnabled)
        {
            return;
        }

        if (_httpClient.BaseAddress is null)
        {
            var baseAddress = string.IsNullOrWhiteSpace(_settings.Endpoint)
                ? new Uri(DefaultBaseUri)
                : new Uri(_settings.Endpoint, UriKind.Absolute);

            _httpClient.BaseAddress = baseAddress;
        }

        _httpClient.Timeout = _settings.RequestTimeout == TimeSpan.Zero
            ? TimeSpan.FromSeconds(30)
            : _settings.RequestTimeout;

        _httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", _settings.ApiKey);

        if (!string.IsNullOrWhiteSpace(_settings.OrganizationId) &&
            !_httpClient.DefaultRequestHeaders.Contains("OpenAI-Organization"))
        {
            _httpClient.DefaultRequestHeaders.Add("OpenAI-Organization", _settings.OrganizationId);
        }
    }

    /// <summary>
    /// Executes an OpenAI chat completion API request with structured JSON schema response format.
    /// </summary>
    /// <param name="schemaName">Name of the JSON schema for response format.</param>
    /// <param name="schema">JSON schema defining the expected response structure.</param>
    /// <param name="systemPrompt">System prompt providing context and instructions to the AI.</param>
    /// <param name="userPrompt">User prompt containing the specific generation request.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Parsed JSON element from API response; null if request fails or response is invalid.</returns>
    private async Task<JsonElement?> ExecuteChatCompletionAsync(
        string schemaName,
        JsonNode schema,
        string systemPrompt,
        string userPrompt,
        CancellationToken cancellationToken)
    {
        try
        {
            // Determine which token parameter to use based on model
            // GPT-4o-mini uses "max_tokens", GPT-5-nano uses "max_completion_tokens"
            var isGpt5Nano = _settings.Model?.Contains("gpt-5", StringComparison.OrdinalIgnoreCase) ?? false;

            object requestPayload;
            if (isGpt5Nano)
            {
                // GPT-5-nano uses max_completion_tokens
                requestPayload = new
                {
                    model = _settings.Model,
                    temperature = _settings.Temperature,
                    max_completion_tokens = _settings.MaxOutputTokens,
                    response_format = new
                    {
                        type = "json_schema",
                        json_schema = new
                        {
                            name = schemaName,
                            schema
                        }
                    },
                    messages = new object[]
                    {
                        new { role = "system", content = systemPrompt, cache_control = new { type = "ephemeral" } },
                        new { role = "user", content = userPrompt }
                    }
                };
            }
            else
            {
                // GPT-4o-mini and other models use max_tokens
                requestPayload = new
                {
                    model = _settings.Model,
                    temperature = _settings.Temperature,
                    max_tokens = _settings.MaxOutputTokens,
                    response_format = new
                    {
                        type = "json_schema",
                        json_schema = new
                        {
                            name = schemaName,
                            schema
                        }
                    },
                    messages = new object[]
                    {
                        new { role = "system", content = systemPrompt, cache_control = new { type = "ephemeral" } },
                        new { role = "user", content = userPrompt }
                    }
                };
            }

            using var requestContent = new StringContent(
                JsonSerializer.Serialize(requestPayload, _serializerOptions),
                Encoding.UTF8,
                "application/json");

            var tokenParamName = isGpt5Nano ? "max_completion_tokens" : "max_tokens";
            _logger.LogDebug("[OpenAI API] Sending request. Schema: {SchemaName}, Model: {Model}, Temp: {Temperature}, {TokenParam}: {MaxTokens}",
                schemaName, _settings.Model, _settings.Temperature, tokenParamName, _settings.MaxOutputTokens);

            using var request = new HttpRequestMessage(HttpMethod.Post, "v1/chat/completions")
            {
                Content = requestContent
            };

            using var response = await _httpClient.SendAsync(request, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                var errorBody = await response.Content.ReadAsStringAsync(cancellationToken);
                _logger.LogWarning(
                    "[OpenAI API] Request failed. Schema: {SchemaName}, Status: {Status}. Body: {Body}",
                    schemaName,
                    response.StatusCode,
                    errorBody);
                return null;
            }

            _logger.LogDebug("[OpenAI API] Received successful response for schema: {SchemaName}", schemaName);

            await using var responseStream = await response.Content.ReadAsStreamAsync(cancellationToken);
            using var document = await JsonDocument.ParseAsync(responseStream, cancellationToken: cancellationToken);

            if (!document.RootElement.TryGetProperty("choices", out var choices) || choices.GetArrayLength() == 0)
            {
                _logger.LogWarning("OpenAI response did not contain choices for schema {SchemaName}.", schemaName);
                return null;
            }

            var messageElement = choices[0].GetProperty("message");
            if (!messageElement.TryGetProperty("content", out var contentElement))
            {
                _logger.LogWarning("OpenAI response missing content for schema {SchemaName}.", schemaName);
                return null;
            }

            // Check if content is already a JSON object/array (Structured Outputs mode)
            if (contentElement.ValueKind is JsonValueKind.Object or JsonValueKind.Array)
            {
                _logger.LogDebug("[OpenAI API] Content is already parsed JSON ({ValueKind}) for schema {SchemaName}", contentElement.ValueKind, schemaName);
                return contentElement;
            }

            var rawContent = contentElement.ValueKind switch
            {
                JsonValueKind.String => contentElement.GetString(),
                JsonValueKind.Array => ExtractTextFromContentArray(contentElement),
                _ => null
            };

            if (string.IsNullOrWhiteSpace(rawContent))
            {
                _logger.LogWarning("OpenAI response content empty for schema {SchemaName}. ValueKind was: {ValueKind}", schemaName, contentElement.ValueKind);
                return null;
            }

            _logger.LogDebug("[OpenAI API] Raw content length: {Length} characters for schema {SchemaName}. First 200 characters: {Preview}",
                rawContent.Length,
                schemaName,
                rawContent.Length > 200 ? rawContent.Substring(0, 200) : rawContent);

            if (!TryParseJsonElement(rawContent, out var payloadElement))
            {
                var preview = rawContent.Length > 800 ? rawContent.Substring(0, 800) + "..." : rawContent;
                _logger.LogWarning("[OpenAI API] Failed to parse JSON for schema {SchemaName}. Content preview: {Content}", schemaName, preview);
                return null;
            }

            _logger.LogDebug("[OpenAI API] Successfully parsed JSON payload for schema {SchemaName}", schemaName);

            // Extract and accumulate token usage from response
            ExtractAndAccumulateTokenUsage(document.RootElement, schemaName);

            return payloadElement;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to execute OpenAI chat completion for schema {SchemaName}.", schemaName);
            return null;
        }
    }

    /// <summary>
    /// Extracts text content from OpenAI content array (handles both structured and simple text responses).
    /// </summary>
    /// <param name="contentElement">JSON element containing the content array.</param>
    /// <returns>Concatenated text from all text parts; null if no text found.</returns>
    private static string? ExtractTextFromContentArray(JsonElement contentElement)
    {
        var builder = new StringBuilder();
        foreach (var part in contentElement.EnumerateArray())
        {
            if (part.ValueKind == JsonValueKind.Object &&
                part.TryGetProperty("type", out var typeElement) &&
                string.Equals(typeElement.GetString(), "text", StringComparison.OrdinalIgnoreCase) &&
                part.TryGetProperty("text", out var textElement))
            {
                builder.Append(textElement.GetString());
            }
            else if (part.ValueKind == JsonValueKind.String)
            {
                builder.Append(part.GetString());
            }
        }

        return builder.Length == 0 ? null : builder.ToString();
    }

    /// <summary>
    /// Attempts to parse JSON from raw content using multiple strategies:
    /// 1. Direct parsing
    /// 2. Removing code fences (```json```)
    /// 3. Extracting first JSON block from mixed content
    /// </summary>
    /// <param name="rawContent">Raw string content potentially containing JSON.</param>
    /// <param name="element">Output parameter containing the parsed JSON element if successful.</param>
    /// <returns>True if JSON was successfully parsed; otherwise false.</returns>
    private bool TryParseJsonElement(string rawContent, out JsonElement element)
    {
        element = default;
        if (string.IsNullOrWhiteSpace(rawContent))
        {
            _logger.LogDebug("[JSON Parse] Content is null or whitespace");
            return false;
        }

        _logger.LogDebug("[JSON Parse] Attempting direct parsing...");
        if (TryParseJson(rawContent, out element))
        {
            _logger.LogDebug("[JSON Parse] Direct parsing succeeded");
            return true;
        }

        _logger.LogDebug("[JSON Parse] Direct parsing failed, attempting code fence removal...");
        var sanitized = StripCodeFences(rawContent);
        if (!string.Equals(sanitized, rawContent, StringComparison.Ordinal) && TryParseJson(sanitized, out element))
        {
            _logger.LogDebug("[JSON Parse] Parsing succeeded after code fence removal");
            return true;
        }

        _logger.LogDebug("[JSON Parse] Attempting to extract first JSON block...");
        var extracted = ExtractFirstJsonBlock(sanitized);
        if (!string.IsNullOrWhiteSpace(extracted))
        {
            _logger.LogDebug("[JSON Parse] Extracted block length: {Length}. First 100 characters: {Preview}",
                extracted.Length,
                extracted.Length > 100 ? extracted.Substring(0, 100) : extracted);

            if (TryParseJson(extracted, out element))
            {
                _logger.LogDebug("[JSON Parse] Parsing succeeded after extracting first JSON block");
                return true;
            }
        }

        _logger.LogWarning("[JSON Parse] All parsing attempts failed");
        element = default;
        return false;
    }

    /// <summary>
    /// Attempts to parse a JSON string into a JsonElement.
    /// </summary>
    /// <param name="content">JSON string to parse.</param>
    /// <param name="element">Output parameter containing the parsed element if successful.</param>
    /// <returns>True if parsing succeeded; otherwise false.</returns>
    private bool TryParseJson(string content, out JsonElement element)
    {
        element = default;
        try
        {
            using var document = JsonDocument.Parse(content);
            element = document.RootElement.Clone();
            return true;
        }
        catch (JsonException ex)
        {
            var preview = content?.Length > 200 ? content.Substring(0, 200) + "..." : content;
            _logger.LogWarning("[TryParseJson] JsonException: {Message}. Content length: {Length}. LineNumber: {LineNumber}, BytePositionInLine: {BytePosition}. Preview: {Preview}",
                ex.Message, content?.Length ?? 0, ex.LineNumber, ex.BytePositionInLine, preview);
            return false;
        }
    }

    /// <summary>
    /// Removes markdown code fences (```json ... ```) from content.
    /// </summary>
    /// <param name="content">Content potentially wrapped in code fences.</param>
    /// <returns>Content with code fences removed and trimmed.</returns>
    private static string StripCodeFences(string content)
    {
        var trimmed = content.Trim();
        if (!trimmed.StartsWith("```", StringComparison.Ordinal))
        {
            return trimmed;
        }

        var firstNewLine = trimmed.IndexOf('\n');
        if (firstNewLine >= 0)
        {
            trimmed = trimmed[(firstNewLine + 1)..];
        }



        var fenceIndex = trimmed.LastIndexOf("```", StringComparison.Ordinal);
        if (fenceIndex >= 0)
        {
            trimmed = trimmed[..fenceIndex];
        }

        return trimmed.Trim();
    }

    /// <summary>
    /// Extracts the first complete JSON object or array from mixed content.
    /// Handles nested braces/brackets and string literals with proper escape sequence tracking.
    /// </summary>
    /// <param name="content">Content containing JSON mixed with other text.</param>
    /// <returns>First complete JSON block; null if no valid JSON found.</returns>
    private static string? ExtractFirstJsonBlock(string content)
    {
        var objectStart = content.IndexOf('{');
        var arrayStart = content.IndexOf('[');

        var start = -1;
        var openChar = '\0';
        var closeChar = '\0';

        if (objectStart >= 0 && (arrayStart == -1 || objectStart < arrayStart))
        {
            start = objectStart;
            openChar = '{';
            closeChar = '}';
        }
        else if (arrayStart >= 0)
        {
            start = arrayStart;
            openChar = '[';
            closeChar = ']';
        }

        if (start == -1)
        {
            return null;
        }

        var depth = 0;
        var inString = false;
        var escaped = false;

        for (var i = start; i < content.Length; i++)
        {
            var c = content[i];

            if (escaped)
            {
                escaped = false;
                continue;
            }

            if (c == '\\' && inString)
            {
                escaped = true;
                continue;
            }

            if (c == '"')
            {
                inString = !inString;
                continue;
            }

            if (inString)
            {
                continue;
            }

            if (c == openChar)
            {
                depth++;
            }
            else if (c == closeChar)
            {
                depth--;
                if (depth == 0)
                {
                    return content[start..(i + 1)];
                }
            }
        }

        return null;
    }

    /// <summary>
    /// Extracts token usage information from OpenAI API response and accumulates it.
    /// </summary>
    /// <param name="responseRoot">Root element of the OpenAI API response.</param>
    /// <param name="schemaName">Name of the schema being processed (for logging).</param>
    private void ExtractAndAccumulateTokenUsage(JsonElement responseRoot, string schemaName)
    {
        try
        {
            if (!responseRoot.TryGetProperty("usage", out var usageElement))
            {
                _logger.LogDebug("[TokenUsage] No usage information in response for schema {SchemaName}", schemaName);
                return;
            }

            var promptTokens = usageElement.TryGetProperty("prompt_tokens", out var pt) ? pt.GetInt32() : 0;
            var completionTokens = usageElement.TryGetProperty("completion_tokens", out var ct) ? ct.GetInt32() : 0;

            // Check for cached tokens (prompt_tokens_details.cached_tokens)
            var cachedTokens = 0;
            if (usageElement.TryGetProperty("prompt_tokens_details", out var detailsElement) &&
                detailsElement.TryGetProperty("cached_tokens", out var cachedElement))
            {
                cachedTokens = cachedElement.GetInt32();
            }

            var currentUsage = TokenUsageInfo.Calculate(
                promptTokens,
                completionTokens,
                cachedTokens,
                _settings.InputPricePer1MTokens,
                _settings.OutputPricePer1MTokens,
                _settings.CachedTokenDiscount);

            lock (_tokenUsageLock)
            {
                var newTotal = TokenUsageInfo.Aggregate([_totalTokenUsage, currentUsage]);
                _totalTokenUsage = newTotal;

                _logger.LogInformation(
                    "[TokenUsage] Schema: {Schema}, Prompt: {Prompt}, Completion: {Completion}, Cached: {Cached}, Cost: ${Cost:F4} | Total: Prompt: {TotalPrompt}, Completion: {TotalCompletion}, Cached: {TotalCached}, Cost: ${TotalCost:F4}",
                    schemaName,
                    currentUsage.PromptTokens,
                    currentUsage.CompletionTokens,
                    currentUsage.CachedTokens,
                    currentUsage.EstimatedCostUSD,
                    _totalTokenUsage.PromptTokens,
                    _totalTokenUsage.CompletionTokens,
                    _totalTokenUsage.CachedTokens,
                    _totalTokenUsage.EstimatedCostUSD);
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "[TokenUsage] Failed to extract token usage for schema {SchemaName}", schemaName);
        }
    }
}
