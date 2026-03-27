using System;
using System.Collections.Generic;
using System.Linq;
using System.Diagnostics;
using Ignyte.MOTB.Blazor.Server.Services;
using Ignyte.MOTB.BusinessLayer.TournamentToTeams;
using Ignyte.MOTB.DataAccess.FantasyDraftedTeams;
using Ignyte.MOTB.RazorComponents.SharedServices;

namespace Ignyte.MOTB.Blazor.Server.Components.Pages.Admin.FakeUsers;

public partial class CreateFakeUser
{
    #region Fantasy entry

    /// <summary>
    /// Creates Fantasy bracket entries for all Fantasy groups with AI-generated team selections and entry names.
    /// Supports three team selection strategies: Fallback (random), BatchPerUser, and BatchPerEntry.
    /// </summary>
    /// <param name="groups">List of all groups created (filters to only Fantasy groups internally).</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    /// <remarks>
    /// Process flow:
    /// 1. Validates tournament has Fantasy game type mapping
    /// 2. Calculates total Fantasy entries (groups × users × max entries per player)
    /// 3. Starts fantasy stopwatch for time tracking
    /// 4. **Phase 1**: Builds entry plans with fallback random teams
    /// 5. **Phase 2**: Requests AI team selections in batch (strategy-dependent)
    /// 6. **Phase 3**: Requests AI entry names in batch
    /// 7. **Phase 4**: Persists entries to database with AI or fallback data
    /// 8. Stops fantasy stopwatch
    ///
    /// Team Selection Strategies (from appsettings):
    /// - **Fallback (0)**: No AI, random team selection (FASTEST: ~3 sec for 60 entries, 0 API calls)
    /// - **BatchPerUser (1)**: AI per user, same teams reused for all their entries (FAST: ~5 sec for 20 users, 20 API calls)
    /// - **BatchPerEntry (2)**: AI per entry, unique teams for each (SLOWER: ~15 sec for 60 entries, 3 batches of 25)
    ///
    /// Performance optimization:
    /// - Entry names always batched (EntryInfoBatchSize from appsettings)
    /// - Team selections batched based on strategy (TeamSelectionBatchSize)
    /// - Tournament entry cap validation (TryReserveEntry/ReleaseEntryReservation)
    /// - Unique entry name enforcement via _usedFantasyEntryNames HashSet
    /// </remarks>
    private async Task CreateFantasyEntriesAsync(List<GroupTournamentWithUsers> groups)
    {
        if (TournamentToFantasyGameTypeKey == null)
        {
            Logger.LogWarning(
                "Fantasy entries generation skipped because tournament lacks a fantasy game mode mapping.");
            return;
        }

        _totalNumberOfFantasyEntries = 0;
        _numberOfFantasyEntriesCreated = 0;
        _numberOfFantasyEntriesNotCreated = 0;
        _totalNumberOfFantasyGroups = 0;
        _numberOfFantasyGroupsProcessed = 0;

        var entryCounter = 0;
        var groupCounter = 0;

        foreach (var elementGroup in groups)
        {
            if (!elementGroup.IsFantasy)
            {
                continue;
            }

            _totalNumberOfFantasyEntries += elementGroup.GroupSize * elementGroup.MaxNumberOfEntriesPerUser;
            _totalNumberOfFantasyGroups++;
        }

        if (_totalNumberOfFantasyEntries <= 0)
        {
            Logger.LogError("No fantasy entries to create.");
            return;
        }

        // Start fantasy stopwatch - only runs during fantasy entry creation
        _fantasyStopwatch = Stopwatch.StartNew();

        _progressStepFantasyEntry = MaxValue / _totalNumberOfFantasyEntries;
        _progressValueFantasyEntry = 0;

        // Check team selection strategy configuration
        var strategy = OpenAiSettingsOptions?.Value.TeamSelectionStrategy ?? Configuration.TeamSelectionStrategy.Fallback;
        Logger.LogInformation("[Fantasy] Team selection strategy: {Strategy}", strategy);

        var entryPlans = new List<FantasyEntryPlan>();

        // Phase 1: Collect entry plans with fallback teams and build team selection requests
        var teamSelectionRequests = new List<TeamSelectionRequest>();
        var userToTeamSelectionIndex = new Dictionary<Guid, int>(); // For BatchPerUser strategy

        foreach (var elementGroup in groups)
        {
            if (!elementGroup.IsFantasy)
            {
                continue;
            }

            groupCounter++;

            await InvokeAsync(StateHasChanged);

            foreach (var elementUserId in elementGroup.UserIds)
            {
                for (var i = 0; i < elementGroup.MaxNumberOfEntriesPerUser; i++)
                {
                    if (TryReserveEntry(elementUserId, TournamentToFantasyGameTypeKey) is false)
                    {
                        var remainingSlots = Math.Max(0, elementGroup.MaxNumberOfEntriesPerUser - i);
                        _numberOfFantasyEntriesNotCreated += remainingSlots;
                        Logger.LogInformation(
                            "Skipped creating fantasy entries for user {UserId} due to tournament entry cap {Cap}.",
                            elementUserId, _tournamentMaxEntriesPerPlayer);
                        break;
                    }

                    entryCounter++;

                    try
                    {
                        var fallbackTeams = FantasyPickForMeService.AddRandomElementsUpToBudget(TournamentToTeams, _selectedTeams,
                            _fantasyTournamentSalaryCap);

                        var fallbackName = GetNextFallbackEntryName(elementUserId);
                        var selectedTeamNames = fallbackTeams
                            .Select(team => team.TeamName)
                            .Where(name => !string.IsNullOrWhiteSpace(name))
                            .ToList();

                        var request = new EntryInfoRequest(
                            EntryType: "Fantasy",
                            UserFullName: GetUserDisplayName(elementUserId),
                            GroupName: _groupNamesByGroupKey.TryGetValue(elementGroup.GroupKey, out var groupName) ? groupName : "Group",
                            TournamentName: _selectedTournament?.Name ?? "Tournament",
                            SelectedTeamNames: selectedTeamNames,
                            PersonaSummary: GetPersonaSummary(elementUserId));

                        var plan = new FantasyEntryPlan(
                            elementGroup,
                            elementUserId,
                            fallbackTeams,
                            selectedTeamNames,
                            fallbackName,
                            request,
                            groupCounter,
                            entryCounter);

                        // Build team selection request based on strategy
                        if (strategy == Configuration.TeamSelectionStrategy.BatchPerUser)
                        {
                            // Only create one request per unique user
                            if (!userToTeamSelectionIndex.ContainsKey(elementUserId))
                            {
                                var teamSelectionRequest = BuildTeamSelectionRequest(elementUserId, fallbackTeams.Count);
                                userToTeamSelectionIndex[elementUserId] = teamSelectionRequests.Count;
                                teamSelectionRequests.Add(teamSelectionRequest);
                            }
                            plan.TeamSelectionRequestIndex = userToTeamSelectionIndex[elementUserId];
                        }
                        else if (strategy == Configuration.TeamSelectionStrategy.BatchPerEntry)
                        {
                            // Create request for every entry
                            var teamSelectionRequest = BuildTeamSelectionRequest(elementUserId, fallbackTeams.Count);
                            plan.TeamSelectionRequestIndex = teamSelectionRequests.Count;
                            teamSelectionRequests.Add(teamSelectionRequest);
                        }

                        entryPlans.Add(plan);
                    }
                    catch (Exception ex)
                    {
                        ReleaseEntryReservation(elementUserId, TournamentToFantasyGameTypeKey);
                        Logger.LogError(ex, "Error preparing FantasyEntry plan");
                    }
                }
            }

            _numberOfFantasyGroupsProcessed++;
            await InvokeAsync(StateHasChanged);
        }

        // Phase 2: Process team selections in batch if strategy requires AI
        IReadOnlyList<IReadOnlyList<Guid>> teamSelectionResults = [];
        if (strategy != Configuration.TeamSelectionStrategy.Fallback && teamSelectionRequests.Count > 0)
        {
            Logger.LogInformation("[Fantasy] Requesting OpenAI batch team selection for {Count} requests using strategy {Strategy}",
                teamSelectionRequests.Count, strategy);

            try
            {
                teamSelectionResults = await OpenAiGenerator.TrySelectTeamKeysBatchAsync(teamSelectionRequests);
                Logger.LogInformation("[Fantasy] OpenAI batch team selection returned {ResultCount} results for {RequestCount} requests",
                    teamSelectionResults.Count, teamSelectionRequests.Count);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "[Fantasy] Failed to execute batch team selection. All entries will use fallback teams.");
            }
        }

        // Phase 3: Apply AI-selected teams to entry plans
        if (teamSelectionResults.Count > 0)
        {
            foreach (var plan in entryPlans)
            {
                if (plan.TeamSelectionRequestIndex.HasValue &&
                    plan.TeamSelectionRequestIndex.Value < teamSelectionResults.Count)
                {
                    var selectedKeys = teamSelectionResults[plan.TeamSelectionRequestIndex.Value];
                    if (selectedKeys.Count > 0)
                    {
                        var aiSelectedTeams = TournamentToTeams
                            .Where(team => team.Key.HasValue && selectedKeys.Contains(team.Key.Value))
                            .ToList();

                        if (aiSelectedTeams.Count == selectedKeys.Count)
                        {
                            var totalCost = aiSelectedTeams.Sum(team => (decimal)team.FantasyValue);
                            if (_fantasyTournamentSalaryCap <= 0 || totalCost <= _fantasyTournamentSalaryCap)
                            {
                                plan.SelectedTeams = aiSelectedTeams;
                                plan.TeamNames = aiSelectedTeams
                                    .Select(team => team.TeamName)
                                    .Where(name => !string.IsNullOrWhiteSpace(name))
                                    .ToList();

                                // Update EntryInfoRequest with new team names
                                plan.Request = plan.Request with { SelectedTeamNames = plan.TeamNames };
                            }
                        }
                    }
                }
            }

            var aiSelectedCount = entryPlans.Count(p => p.TeamSelectionRequestIndex.HasValue &&
                p.TeamSelectionRequestIndex.Value < teamSelectionResults.Count &&
                teamSelectionResults[p.TeamSelectionRequestIndex.Value].Count > 0);

            Logger.LogInformation("[Fantasy] Applied AI team selections to {Count}/{Total} entry plans",
                aiSelectedCount, entryPlans.Count);
        }

        if (entryPlans.Count > 0)
        {
            var batchSize = Math.Clamp(OpenAiSettingsOptions?.Value.EntryInfoBatchSize ?? 25, 1, 100);
            Logger.LogInformation("[Fantasy] Total entry plans: {Total}, Batch size: {BatchSize}", entryPlans.Count, batchSize);

            for (var offset = 0; offset < entryPlans.Count; offset += batchSize)
            {
                var slice = entryPlans.Skip(offset).Take(batchSize).ToList();
                var batchIndex = (offset / batchSize) + 1;
                var totalBatches = (int)Math.Ceiling(entryPlans.Count / (double)batchSize);
                Logger.LogInformation("[Fantasy] Requesting OpenAI entry info for {Count} fantasy entries (batch {Batch}/{Total}).", slice.Count, batchIndex, totalBatches);

                EntryInfoResult?[] batchResults = [];

                try
                {
                    // FIRST ATTEMPT - Generate entry names without exclusions
                    var firstAttempt = await OpenAiGenerator.TryGenerateEntryInfosAsync(
                        slice.Select(plan => plan.Request).ToList(),
                        excludedNames: null);  // No exclusions on first try

                    // Convert to mutable array so we can update indices during retry
                    batchResults = firstAttempt.ToArray();

                    Logger.LogInformation("[Fantasy] Batch {Batch}/{Total} returned {ResultCount} results for {RequestCount} requests.", batchIndex, totalBatches, batchResults.Length, slice.Count);

                    // VALIDATION - Check for duplicates against both database and session names
                    var duplicateNames = new List<string>();
                    var retryIndices = new List<int>();

                    for (var i = 0; i < batchResults.Length; i++)
                    {
                        var result = batchResults[i];
                        if (result == null || string.IsNullOrWhiteSpace(result.Name)) continue;

                        // Check against both database names AND in-memory tracking
                        if (_existingFantasyEntryNames.Contains(result.Name) || _usedFantasyEntryNames.Contains(result.Name))
                        {
                            Logger.LogWarning("[DuplicatePrevention] Duplicate fantasy entry name detected: {Name}", result.Name);
                            duplicateNames.Add(result.Name);
                            retryIndices.Add(i);
                        }
                        else
                        {
                            // Name is unique - will be added to registry later by EnsureUniqueEntryName
                        }
                    }

                    // RETRY - Only for duplicates with small exclusion list
                    if (retryIndices.Count > 0)
                    {
                        Logger.LogWarning("[DuplicatePrevention] Found {Count} duplicate fantasy entry names. Retrying with exclusions...", retryIndices.Count);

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
                                // EnsureUniqueEntryName will handle suffix addition if needed
                                batchResults[retryIndices[i]] = retryResult;
                            }
                        }

                        Logger.LogInformation("[DuplicatePrevention] Retry complete. {Count} fantasy entry names regenerated.", retryIndices.Count);
                    }
                }
                catch (Exception ex)
                {
                    Logger.LogDebug(ex, "Failed to generate AI entry info batch for fantasy entries; using fallback names.");
                }

                for (var i = 0; i < slice.Count; i++)
                {
                    slice[i].Info = batchResults.Length > i ? batchResults[i] : null;
                    if (slice[i].Info != null)
                    {
                        Logger.LogDebug("[Fantasy] Plan index {PlanIndex} received AI name: {Name}", offset + i, slice[i].Info?.Name ?? "NULL");
                    }
                    else
                    {
                        Logger.LogWarning("[Fantasy] Plan index {PlanIndex} has NULL info - will trigger individual API call!", offset + i);
                    }
                }
            }

            var missingEntryInfo = entryPlans.Count(plan => plan.Info is null);
            if (missingEntryInfo > 0)
            {
                Logger.LogWarning("[Fantasy] OpenAI entry info batch returned {Missing} NULL entries out of {Total}. These will trigger individual API calls!", missingEntryInfo, entryPlans.Count);
            }
            else
            {
                Logger.LogInformation("[Fantasy] All {Total} entry plans have precomputed AI info. No individual API calls needed!", entryPlans.Count);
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
                await vmFantasyEntry.RefreshAsync(() => fantasyEntryPortal.CreateAsync());

                var timeout = TimeSpan.FromSeconds(10);
                var stopwatchModel = Stopwatch.StartNew();
                var timedOut = false;

                while (vmFantasyEntry.Model == null)
                {
                    if (stopwatchModel.Elapsed > timeout)
                    {
                        Logger.LogError(
                            "The vmFantasyEntry did not initialize within the expected time frame.");
                        stopwatchModel.Stop();
                        timedOut = true;
                        break;
                    }

                    await Task.Delay(50);
                }

                if (timedOut)
                {
                    ReleaseEntryReservation(plan.UserId, TournamentToFantasyGameTypeKey);
                    _numberOfFantasyEntriesNotCreated++;
                    continue;
                }

                var entryName = await ResolveEntryNameAsync(
                    "Fantasy",
                    plan.UserId,
                    plan.Group.GroupKey,
                    plan.TeamNames,
                    plan.FallbackName,
                    _usedFantasyEntryNames,
                    plan.Info);

                vmFantasyEntry.Model!.Name = entryName;
                vmFantasyEntry.Model.TOfficialTournamentToGameTypeKey = TournamentToFantasyGameTypeKey;
                vmFantasyEntry.Model.TGroupToTournamentKey = plan.Group.GroupToTournamentKey;
                vmFantasyEntry.Model.TIdentityUserId = plan.UserId;
                vmFantasyEntry.Model.CreatedBy = createdByUsername; // Use cached username
                vmFantasyEntry.Model.AllowAdminOverride = true;

                foreach (var team in plan.SelectedTeams)
                {
                    var dtoElement = new FantasyDraftedTeamDTO
                    {
                        TeamKey = team.TTeamKey,
                        CreatedBy = createdByUsername // Use cached username
                    };
                    vmFantasyEntry.Model.FantasyDraftedTeamList.Add(
                        await fantasyDraftedTeamChildPortal.CreateChildAsync(dtoElement));
                }

                await vmFantasyEntry.SaveAsync();
                if (vmFantasyEntry.Exception != null)
                {
                    var failUserName = GetUserDisplayName(plan.UserId);
                    var failGrpName = _groupNamesByGroupKey.TryGetValue(plan.Group.GroupKey, out var fgn) ? fgn : "?";
                    Logger.LogError(
                        "[Fantasy] Entry FAILED. Name: {EntryName}, User: {UserName} ({UserId}), Group: {GroupName} ({GroupId}), GttKey: {GttKey}, Entry {EntryIndex}/{TotalEntries}. Reason: {ModelError}",
                        entryName, failUserName, plan.UserId, failGrpName, plan.Group.GroupKey, plan.Group.GroupToTournamentKey,
                        plan.EntryIndex, _totalNumberOfFantasyEntries, vmFantasyEntry.ViewModelErrorText);
                    _numberOfFantasyEntriesNotCreated++;
                    ReleaseEntryReservation(plan.UserId, TournamentToFantasyGameTypeKey);
                }
                else
                {
                    _numberOfFantasyEntriesCreated++;
                    var userName = GetUserDisplayName(plan.UserId);
                    var grpName = _groupNamesByGroupKey.TryGetValue(plan.Group.GroupKey, out var gn) ? gn : "?";
                    Logger.LogInformation("[Fantasy] Entry created. Name: {EntryName}, User: {UserName} ({UserId}), Group: {GroupName} ({GroupId}), Teams: {TeamCount}, Entry {Created}/{TotalEntries}",
                        entryName, userName, plan.UserId, grpName, plan.Group.GroupKey, plan.SelectedTeams.Count,
                        _numberOfFantasyEntriesCreated, _totalNumberOfFantasyEntries);
                }
            }
            catch (Exception ex)
            {
                ReleaseEntryReservation(plan.UserId, TournamentToFantasyGameTypeKey);
                Logger.LogError(ex, "[Fantasy] Exception adding entry. UserId: {UserId}, GroupId: {GroupId}, FallbackName: {FallbackName}",
                    plan.UserId, plan.Group.GroupKey, plan.FallbackName);
            }

            _progressValueFantasyEntry += _progressStepFantasyEntry;
            entriesProcessed++;

            // Update UI every 10 entries instead of every single entry
            if (entriesProcessed % uiUpdateBatchSize == 0 || entriesProcessed == entryPlans.Count)
            {
                await InvokeAsync(StateHasChanged);
            }
        }

        Logger.LogInformation("[Fantasy] Phase complete. Created: {Created}, Failed: {Failed}, Total: {Total}, Elapsed: {ElapsedMs}ms",
            _numberOfFantasyEntriesCreated, _numberOfFantasyEntriesNotCreated, _totalNumberOfFantasyEntries,
            _fantasyStopwatch?.ElapsedMilliseconds ?? 0);

        // Stop fantasy stopwatch and final UI update
        _fantasyStopwatch?.Stop();
        await InvokeAsync(StateHasChanged);
    }

    private sealed class FantasyEntryPlan
    {
        public GroupTournamentWithUsers Group { get; init; }
        public Guid UserId { get; init; }
        public List<TournamentToTeam> SelectedTeams { get; set; }
        public List<string> TeamNames { get; set; }
        public string FallbackName { get; init; }
        public EntryInfoRequest Request { get; set; }
        public int GroupIndex { get; init; }
        public int EntryIndex { get; init; }
        public EntryInfoResult? Info { get; set; }
        public int? TeamSelectionRequestIndex { get; set; }

        public FantasyEntryPlan(
            GroupTournamentWithUsers group,
            Guid userId,
            List<TournamentToTeam> selectedTeams,
            List<string> teamNames,
            string fallbackName,
            EntryInfoRequest request,
            int groupIndex,
            int entryIndex)
        {
            Group = group;
            UserId = userId;
            SelectedTeams = selectedTeams;
            TeamNames = teamNames;
            FallbackName = fallbackName;
            Request = request;
            GroupIndex = groupIndex;
            EntryIndex = entryIndex;
        }
    }

    /// <summary>
    /// Builds an AI team selection request with tournament context and user persona.
    /// Used for batch team selection API calls (BatchPerUser and BatchPerEntry strategies).
    /// </summary>
    /// <param name="userId">User ID to retrieve persona context for personalized selections.</param>
    /// <param name="desiredTeamCount">Number of teams to select (typically 5-6 for Fantasy).</param>
    /// <returns>A TeamSelectionRequest with team descriptors, salary cap, persona, and tournament info.</returns>
    /// <remarks>
    /// Team descriptors include:
    /// - Team handle (e.g., "duke1", "unc2") for AI to reference in structured output
    /// - Team name, fantasy value (salary), seed
    /// - Limited to top 20 teams for prompt size management
    ///
    /// Persona summary influences AI selection bias (favorite teams, risk tolerance, etc.)
    /// </remarks>
    private TeamSelectionRequest BuildTeamSelectionRequest(Guid userId, int desiredTeamCount)
    {
        var descriptors = TournamentToTeams
            .Select((team, index) => (team, index))
            .Where(tuple => tuple.team.Key.HasValue && tuple.team.Key.Value != Guid.Empty)
            .Take(20)
            .Select(tuple =>
            {
                var (team, index) = tuple;
                return new TeamDescriptor(
                    team.Key!.Value,
                    BuildTeamHandle(team, index, "team"),
                    team.TeamName,
                    (decimal)team.FantasyValue,
                    null,
                    team.Seed,
                    null);
            })
            .ToList();

        _userContextByUserId.TryGetValue(userId, out var personaContext);
        var personaSummary = BuildPersonaSummary(personaContext);

        return new TeamSelectionRequest(
            EntryType: "Fantasy",
            SalaryCap: _fantasyTournamentSalaryCap,
            Teams: descriptors,
            DesiredTeamCount: desiredTeamCount,
            TournamentName: _selectedTournament?.Name ?? "Tournament",
            PersonaSummary: personaSummary);
    }

    /// <summary>
    /// Selects Fantasy teams using AI or returns fallback random selection.
    /// Used for individual API calls (not batch) - logs warning if called when batch should be used.
    /// </summary>
    /// <param name="userId">User creating the entry (for persona context).</param>
    /// <param name="fallbackTeams">Pre-selected random teams to use if AI fails or is disabled.</param>
    /// <param name="salaryCap">Maximum total salary for selected teams.</param>
    /// <returns>List of selected teams, either AI-chosen (if valid) or fallback random teams.</returns>
    /// <remarks>
    /// Decision flow:
    /// 1. Returns fallback immediately if strategy is Fallback (no AI)
    /// 2. Builds team descriptors (max 20 teams) with handles, names, values, seeds
    /// 3. Requests AI selection via OpenAI API
    /// 4. Validates AI selection:
    ///    - Count matches desired team count
    ///    - All team keys exist in tournament
    ///    - Total salary ≤ salary cap (or cap is 0/unlimited)
    /// 5. Returns fallback if validation fails or exception occurs
    ///
    /// Note: This method makes individual API calls. Batch methods are preferred for performance.
    /// </remarks>
    private async Task<List<TournamentToTeam>> SelectFantasyTeamsAsync(
        Guid userId,
        List<TournamentToTeam> fallbackTeams,
        decimal salaryCap)
    {
        if (fallbackTeams.Count == 0 || TournamentToTeams.Count == 0)
        {
            return fallbackTeams;
        }

        // Check team selection strategy configuration
        var strategy = OpenAiSettingsOptions?.Value.TeamSelectionStrategy ?? Configuration.TeamSelectionStrategy.Fallback;

        // If Fallback strategy, skip AI and return random selection immediately
        if (strategy == Configuration.TeamSelectionStrategy.Fallback)
        {
            return fallbackTeams;
        }

        try
        {
            var descriptors = TournamentToTeams
                .Select((team, index) => (team, index))
                .Where(tuple => tuple.team.Key.HasValue && tuple.team.Key.Value != Guid.Empty)
                .Take(20)
                .Select(tuple =>
                {
                    var (team, index) = tuple;
                    return new TeamDescriptor(
                        team.Key!.Value,
                        BuildTeamHandle(team, index, "team"),
                        team.TeamName,
                        (decimal)team.FantasyValue,
                        null,
                        team.Seed,
                        null);
                })
                .ToList();

            if (descriptors.Count == 0)
            {
                return fallbackTeams;
            }

            _userContextByUserId.TryGetValue(userId, out var personaContext);
            var personaSummary = BuildPersonaSummary(personaContext);

            var request = new TeamSelectionRequest(
                EntryType: "Fantasy",
                SalaryCap: salaryCap,
                Teams: descriptors,
                DesiredTeamCount: fallbackTeams.Count,
                TournamentName: _selectedTournament?.Name ?? "Tournament",
                PersonaSummary: personaSummary);

            var aiSelection = await OpenAiGenerator.TrySelectTeamKeysAsync(request);
            if (aiSelection.Count == fallbackTeams.Count && aiSelection.Count > 0)
            {
                var selectionSet = new HashSet<Guid>(aiSelection);
                var aiTeams = TournamentToTeams
                    .Where(team => team.Key.HasValue && selectionSet.Contains(team.Key.Value))
                    .ToList();
                if (aiTeams.Count == selectionSet.Count)
                {
                    var totalCost = aiTeams.Sum(team => (decimal)team.FantasyValue);
                    if (salaryCap <= 0 || totalCost <= salaryCap)
                    {
                        return aiTeams;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Logger.LogDebug(ex, "Failed to select fantasy teams via OpenAI.");
        }

        return fallbackTeams;
    }

    #endregion
}


