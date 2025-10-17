using Ignyte.MOTB.Blazor.Server.Services;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Ignyte.MOTB.BusinessLayer.Games;

namespace Ignyte.MOTB.Blazor.Server.Components.Pages.Admin.FakeUsers;



public partial class CreateFakeUser
{
    #region Traditional entry

    /// <summary>
    /// Creates Traditional bracket entries for all Traditional groups with AI-generated game picks and entry names.
    /// Similar to Fantasy but uses game-by-game predictions instead of team selections.
    /// </summary>
    /// <param name="groups">List of all groups created (filters to only Traditional groups internally).</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    /// <remarks>
    /// Process flow:
    /// 1. Validates tournament has Traditional game type mapping and games exist
    /// 2. Calculates total Traditional entries (groups × users × max entries per player)
    /// 3. Starts traditional stopwatch for time tracking
    /// 4. **Phase 1**: Builds entry plans with fallback random picks for each game
    /// 5. **Phase 2**: Requests AI entry names in batch (EntryInfoBatchSize from appsettings)
    /// 6. **Phase 3**: Persists entries to database with AI or fallback data
    /// 7. Stops traditional stopwatch
    ///
    /// Traditional vs Fantasy:
    /// - Fantasy: Selects teams with salary cap constraints
    /// - Traditional: Picks winner for each game in the bracket
    /// - Both use similar batching strategies for entry names
    /// - Traditional is simpler (no team selection AI, just random picks)
    ///
    /// Performance optimization:
    /// - Entry names batched (EntryInfoBatchSize from appsettings)
    /// - Tournament entry cap validation (TryReserveEntry/ReleaseEntryReservation)
    /// - Unique entry name enforcement via _usedTraditionalEntryNames HashSet
    /// - Game picks are random (no AI strategy for game predictions currently)
    /// </remarks>
    private async Task CreateTraditionalEntriesAsync(List<GroupTournamentWithUsers> groups)
    {
        if (TournamentToTraditionalGameTypeKey == null)
        {
            Logger.LogWarning("Traditional entries generation skipped because tournament lacks a traditional game type mapping.");
            return;
        }

        _totalNumberOfTraditionalEntries = 0;
        _totalNumberOfTraditionalGroups = 0;
        _numberOfTraditionalGroupsProcessed = 0;
        _numberOfTraditionalEntriesCreated = 0;
        _numberOfTraditionalEntriesNotCreated = 0;

        var entryCounter = 0;
        var groupCounter = 0;

        if (_tournamentGames is not { Count: > 0 })
        {
            TNS.ShowError("No games found to create traditional entries.");
            Logger.LogError("No games found to create traditional entries.");
            return;
        }

        foreach (var elementGroup in groups)
        {
            if (elementGroup.IsFantasy)
            {
                continue;
            }

            _totalNumberOfTraditionalEntries += elementGroup.GroupSize * elementGroup.MaxNumberOfEntriesPerUser;
            _totalNumberOfTraditionalGroups++;
        }

        if (_totalNumberOfTraditionalEntries <= 0)
        {
            Logger.LogError("No traditional entries to create.");
            return;
        }

        // Start traditional stopwatch - only runs during traditional entry creation
        _traditionalStopwatch = Stopwatch.StartNew();

        _progressStepTraditionalEntry = MaxValue / _totalNumberOfTraditionalEntries;
        _progressValueTraditionalEntry = 0;

        var entryPlans = new List<TraditionalEntryPlan>();

        foreach (var elementGroup in groups)
        {
            if (elementGroup.IsFantasy)
            {
                continue;
            }

            groupCounter++;

            await InvokeAsync(StateHasChanged);

            foreach (var elementUserId in elementGroup.UserIds)
            {
                for (int i = 0; i < elementGroup.MaxNumberOfEntriesPerUser; i++)
                {
                    if (TryReserveEntry(elementUserId, TournamentToTraditionalGameTypeKey) is false)
                    {
                        var remainingSlots = Math.Max(0, elementGroup.MaxNumberOfEntriesPerUser - i);
                        _numberOfTraditionalEntriesNotCreated += remainingSlots;
                        Logger.LogInformation(
                            "Skipped creating traditional entries for user {UserId} due to tournament entry cap {Cap}.",
                            elementUserId, _tournamentMaxEntriesPerPlayer);
                        break;
                    }

                    entryCounter++;

                    var fallbackName = $"TE{Guid.NewGuid():N}".Substring(0, 8);
                    var request = new EntryInfoRequest(
                        EntryType: "Traditional",
                        UserFullName: GetUserDisplayName(elementUserId),
                        GroupName: _groupNamesByGroupKey.TryGetValue(elementGroup.GroupKey, out var groupName) ? groupName : "Group",
                        TournamentName: _selectedTournament?.Name ?? "Tournament",
                        SelectedTeamNames: [],
                        PersonaSummary: GetPersonaSummary(elementUserId));

                    entryPlans.Add(new TraditionalEntryPlan(
                        elementGroup,
                        elementUserId,
                        fallbackName,
                        request,
                        groupCounter,
                        entryCounter));
                }
            }

            _numberOfTraditionalGroupsProcessed++;
            await InvokeAsync(StateHasChanged);
        }

        if (entryPlans.Count > 0)
        {
            var batchSize = Math.Clamp(OpenAiSettingsOptions?.Value.EntryInfoBatchSize ?? 25, 1, 100);
            Logger.LogInformation("🔷 [Traditional] Total entry plans: {Total}, Batch size: {BatchSize}", entryPlans.Count, batchSize);

            for (var offset = 0; offset < entryPlans.Count; offset += batchSize)
            {
                var slice = entryPlans.Skip(offset).Take(batchSize).ToList();
                var batchIndex = (offset / batchSize) + 1;
                var totalBatches = (int)Math.Ceiling(entryPlans.Count / (double)batchSize);
                Logger.LogInformation("🚀 [Traditional] Requesting OpenAI entry info for {Count} traditional entries (batch {Batch}/{Total}).", slice.Count, batchIndex, totalBatches);

                EntryInfoResult?[] batchResults = [];

                try
                {
                    // FIRST ATTEMPT - Generate entry names without exclusions
                    var firstAttempt = await OpenAiGenerator.TryGenerateEntryInfosAsync(
                        slice.Select(plan => plan.Request).ToList(),
                        excludedNames: null);  // No exclusions on first try

                    // Convert to mutable array so we can update indices during retry
                    batchResults = firstAttempt.ToArray();

                    Logger.LogInformation("📥 [Traditional] Batch {Batch}/{Total} returned {ResultCount} results for {RequestCount} requests.", batchIndex, totalBatches, batchResults.Length, slice.Count);

                    // VALIDATION - Check for duplicates against both database and session names
                    var duplicateNames = new List<string>();
                    var retryIndices = new List<int>();

                    for (var i = 0; i < batchResults.Length; i++)
                    {
                        var result = batchResults[i];
                        if (result == null || string.IsNullOrWhiteSpace(result.Name)) continue;

                        // Check against both database names AND in-memory tracking
                        if (_existingTraditionalEntryNames.Contains(result.Name) || _usedTraditionalEntryNames.Contains(result.Name))
                        {
                            Logger.LogWarning("[DuplicatePrevention] Duplicate traditional entry name detected: {Name}", result.Name);
                            duplicateNames.Add(result.Name);
                            retryIndices.Add(i);
                        }
                        else
                        {
                            // Add to both tracking HashSets
                            _existingTraditionalEntryNames.Add(result.Name);
                            _usedTraditionalEntryNames.Add(result.Name);
                        }
                    }

                    // RETRY - Only for duplicates with small exclusion list
                    if (retryIndices.Count > 0)
                    {
                        Logger.LogWarning("[DuplicatePrevention] Found {Count} duplicate traditional entry names. Retrying with exclusions...", retryIndices.Count);

                        var retryRequests = retryIndices.Select(i => slice[i].Request).ToList();
                        var retryResults = await OpenAiGenerator.TryGenerateEntryInfosAsync(
                            retryRequests,
                            excludedNames: duplicateNames);  // Exclude the duplicates found

                        // Replace duplicates with retry results
                        for (var i = 0; i < retryIndices.Count; i++)
                        {
                            var retryResult = retryResults.Count > i ? retryResults[i] : null;
                            if (retryResult != null && !string.IsNullOrWhiteSpace(retryResult.Name))
                            {
                                // FALLBACK - If retry still produces duplicates, add numeric suffix
                                var finalName = retryResult.Name;

                                if (_existingTraditionalEntryNames.Contains(retryResult.Name) || _usedTraditionalEntryNames.Contains(retryResult.Name))
                                {
                                    Logger.LogWarning("[DuplicatePrevention] Retry still produced duplicate traditional entry name: {Name}. Applying numeric suffix fallback.", retryResult.Name);

                                    // Apply numeric suffix fallback (-2, -3, etc.)
                                    var counter = 2;
                                    while ((_existingTraditionalEntryNames.Contains($"{retryResult.Name}-{counter}") ||
                                            _usedTraditionalEntryNames.Contains($"{retryResult.Name}-{counter}")) && counter < 100)
                                    {
                                        counter++;
                                    }
                                    finalName = $"{retryResult.Name}-{counter}";
                                }

                                // Create updated result with fallback name if needed
                                if (finalName != retryResult.Name)
                                {
                                    retryResult = retryResult with { Name = finalName };
                                }

                                // Add final validated name to both tracking HashSets
                                _existingTraditionalEntryNames.Add(finalName);
                                _usedTraditionalEntryNames.Add(finalName);

                                batchResults[retryIndices[i]] = retryResult;
                            }
                        }

                        Logger.LogInformation("[DuplicatePrevention] Retry complete. {Count} traditional entry names regenerated.", retryIndices.Count);
                    }
                }
                catch (Exception ex)
                {
                    Logger.LogDebug(ex, "Failed to generate AI entry info batch; using fallback names.");
                }

                for (var i = 0; i < slice.Count; i++)
                {
                    slice[i].Info = batchResults.Length > i ? batchResults[i] : null;
                    if (slice[i].Info != null)
                    {
                        Logger.LogDebug("✅ [Traditional] Plan index {PlanIndex} received AI name: {Name}", offset + i, slice[i].Info?.Name ?? "NULL");
                    }
                    else
                    {
                        Logger.LogWarning("🔴 [Traditional] Plan index {PlanIndex} has NULL info - will trigger individual API call!", offset + i);
                    }
                }
            }

            var missingEntryInfo = entryPlans.Count(plan => plan.Info is null);
            if (missingEntryInfo > 0)
            {
                Logger.LogWarning("⚠️ [Traditional] OpenAI entry info batch returned {Missing} NULL entries out of {Total}. These will trigger individual API calls!", missingEntryInfo, entryPlans.Count);
            }
            else
            {
                Logger.LogInformation("✅ [Traditional] All {Total} entry plans have precomputed AI info. No individual API calls needed!", entryPlans.Count);
            }
        }

        // Cache username to avoid repeated async calls
        var createdByUsername = await GetUserName();
        var uiUpdateBatchSize = 10; // Update UI every 10 entries instead of every entry
        var entriesProcessed = 0;

        foreach (var plan in entryPlans)
        {
            try
            {
                await vmTraditionalEntry.RefreshAsync(() => traditionalEntryPortal.CreateAsync());

                var timeout = TimeSpan.FromSeconds(10);
                var stopwatchModel = Stopwatch.StartNew();
                var timedOut = false;

                while (vmTraditionalEntry.Model == null)
                {
                    if (stopwatchModel.Elapsed > timeout)
                    {
                        Logger.LogError("The vmTraditionalEntry did not initialize within the expected time frame.");
                        stopwatchModel.Stop();
                        timedOut = true;
                        break;
                    }

                    await Task.Delay(50);
                }

                if (timedOut)
                {
                    ReleaseEntryReservation(plan.UserId, TournamentToTraditionalGameTypeKey);
                    _numberOfTraditionalEntriesNotCreated++;
                    continue;
                }

                if (_tournamentGames is not null)
                {
                    var preparedGameList = BrockerConnectionWithOldBracketAndGames(_tournamentGames);
                    _tournamentGames.Clear();
                    _tournamentGames.AddRange(preparedGameList);
                }

                var entryName = await ResolveEntryNameAsync(
                    "Traditional",
                    plan.UserId,
                    plan.Group.GroupKey,
                    [],
                    plan.FallbackName,
                    _usedTraditionalEntryNames,
                    plan.Info);

                vmTraditionalEntry.Model!.Name = entryName;
                vmTraditionalEntry.Model.TOfficialTournamentToGameTypeKey = TournamentToTraditionalGameTypeKey;
                vmTraditionalEntry.Model.TGroupToTournamentKey = plan.Group.GroupToTournamentKey;
                vmTraditionalEntry.Model.TIdentityUserId = plan.UserId;
                vmTraditionalEntry.Model.CreatedBy = createdByUsername; // Use cached username
                vmTraditionalEntry.Model.AllowAdminOverride = true;
                vmTraditionalEntry.Model.GameList.AddRange(PickForMe());

                await vmTraditionalEntry.SaveAsync();
                if (vmTraditionalEntry.Exception != null)
                {
                    Logger.LogError(
                        "Traditional entry not created for GroupID: {GroupId}, index: {TraditionalGroupCount} with entryCounter: {EntryCounter}. Reason: {ModelError}",
                        plan.Group.GroupKey,
                        plan.GroupIndex,
                        plan.EntryIndex,
                        vmTraditionalEntry.ViewModelErrorText);
                    _numberOfTraditionalEntriesNotCreated++;
                    ReleaseEntryReservation(plan.UserId, TournamentToTraditionalGameTypeKey);
                }
                else
                {
                    _numberOfTraditionalEntriesCreated++;
                }
            }
            catch (Exception ex)
            {
                ReleaseEntryReservation(plan.UserId, TournamentToTraditionalGameTypeKey);
                Logger.LogError(ex, "Error adding TraditionalEntry");
            }

            _progressValueTraditionalEntry += _progressStepTraditionalEntry;
            entriesProcessed++;

            // Update UI every 10 entries instead of every single entry
            if (entriesProcessed % uiUpdateBatchSize == 0 || entriesProcessed == entryPlans.Count)
            {
                await InvokeAsync(StateHasChanged);
            }
        }

        // Stop traditional stopwatch and final UI update
        _traditionalStopwatch?.Stop();
        await InvokeAsync(StateHasChanged);
    }

    private sealed record TraditionalEntryPlan(
        GroupTournamentWithUsers Group,
        Guid UserId,
        string FallbackName,
        EntryInfoRequest Request,
        int GroupIndex,
        int EntryIndex)
    {
        public EntryInfoResult? Info { get; set; }
    }

    private static IEnumerable<Game> BrockerConnectionWithOldBracketAndGames(List<Game> games)
    {
        // Broke connection between master bracket and the games. 
        // Change game keys

        IEnumerable<Game> preparedGames = new List<Game>(games);

        Dictionary<Guid, Guid> gameNewIds = new Dictionary<Guid, Guid>();
        foreach (var game in preparedGames)
        {
            game.TBracketKey = Guid.Empty;
            var currentGameKey = game.Key ?? Guid.Empty;
            var currentGameTeam1PreviousTGameKey = game.Team1PreviousTGameKey ?? Guid.Empty;
            var currentGameTeam2PreviousTGameKey = game.Team2PreviousTGameKey ?? Guid.Empty;

            // Generate new game keys
            if (!gameNewIds.ContainsKey(currentGameKey) && (currentGameKey != Guid.Empty))
            {
                gameNewIds.Add(currentGameKey, Guid.NewGuid());
            }

            if (!gameNewIds.ContainsKey(currentGameTeam1PreviousTGameKey) &&
                (currentGameTeam1PreviousTGameKey != Guid.Empty))
            {
                gameNewIds.Add(currentGameTeam1PreviousTGameKey, Guid.NewGuid());
            }

            if (!gameNewIds.ContainsKey(currentGameTeam2PreviousTGameKey) &&
                (currentGameTeam2PreviousTGameKey != Guid.Empty))
            {
                gameNewIds.Add(currentGameTeam2PreviousTGameKey, Guid.NewGuid());
            }

            // Set new game keys
            if (currentGameKey != Guid.Empty)
            {
                game.Key = gameNewIds[currentGameKey];
            }

            if (currentGameTeam1PreviousTGameKey != Guid.Empty)
            {
                game.Team1PreviousTGameKey = gameNewIds[currentGameTeam1PreviousTGameKey];
            }

            if (currentGameTeam2PreviousTGameKey != Guid.Empty)
            {
                game.Team2PreviousTGameKey = gameNewIds[currentGameTeam2PreviousTGameKey];
            }
        }

        return preparedGames;
    }

    /// <summary>
    /// Selects and assigns winners for games in the current tournament round.
    /// </summary>
    /// <remarks>
    /// This method processes a list of games, determines winners for each game, and updates the next round's game setup accordingly.
    /// If all winners are already selected, it reselects winners for all games.
    /// </remarks>
    /// <returns>
    /// A list of games with updated winner information and next round configurations.
    /// </returns>
    private List<Game> PickForMe()
    {
        var currentGames = (_tournamentGames ?? []).OrderBy(game => game.RoundNumber).ToList();

        var lastRound = currentGames.Select(g => g.RoundNumber).Max();
        var allWinnersAreSelected = currentGames.All(g => g.WinnerTTeamKey != null);
        foreach (var game in currentGames)
        {
            // Add winners only for not selected games
            // If all winners are selected, select all winners again
            if (allWinnersAreSelected || game.WinnerTTeamKey == null)
            {
                // Chose winner
                Random r = new Random();
                int rInt = r.Next(1, 3); // random int 1 or 2
                var randomGameTeamWinnerKey = rInt == 1 ? game.Team1TTeamKey : game.Team2TTeamKey;
                game.WinnerTTeamKey = randomGameTeamWinnerKey;
                // Set winner as next round team
                var nextRoundTeam1TGame = currentGames.FirstOrDefault(g => g.Team1PreviousTGameKey.Equals(game.Key));
                var nextRoundTeam2TGame = currentGames.FirstOrDefault(g => g.Team2PreviousTGameKey.Equals(game.Key));
                if (nextRoundTeam1TGame != null && nextRoundTeam2TGame == null)
                {
                    nextRoundTeam1TGame.Team1TTeamKey = randomGameTeamWinnerKey;
                }
                else if (nextRoundTeam1TGame == null && nextRoundTeam2TGame != null)
                {
                    nextRoundTeam2TGame.Team2TTeamKey = randomGameTeamWinnerKey;
                }
                else if (nextRoundTeam1TGame == null && nextRoundTeam2TGame == null && game.RoundNumber == lastRound)
                {
                    // no next games for last round
                }
                else
                {
                    Logger.LogError("Games are not properly setup, game (round,number ) =({RoundNumber}, {GameNumber})",
                        game.RoundNumber, game.GameNumber);
                    TNS.ShowError(
                        $"Games are not properly setup, game (round,number ) =({game.RoundNumber},{game.GameNumber})");
                }
            }
        }

        return currentGames;
    }

    #endregion
}
