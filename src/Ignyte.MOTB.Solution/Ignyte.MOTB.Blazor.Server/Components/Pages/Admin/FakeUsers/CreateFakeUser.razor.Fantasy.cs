using System;
using System.Collections.Generic;
using System.Linq;
using System.Diagnostics;
using Ignyte.MOTB.Blazor.Server.Services;
using Ignyte.MOTB.BusinessLayer.TournamentToTeams;
using Ignyte.MOTB.DataAccess.FantasyDraftedTeams;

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
                "Fantasy entries generation skipped because tournament lacks a fantasy game type mapping.");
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
                        var fallbackTeams = AddRandomElementsUpToBudget(TournamentToTeams, _selectedTeams,
                            _fantasyTournamentSalaryCap);

                        var fallbackName = $"FE{Guid.NewGuid():N}".Substring(0, 8);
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
                            // Add to both tracking HashSets
                            _existingFantasyEntryNames.Add(result.Name);
                            _usedFantasyEntryNames.Add(result.Name);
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
                                // FALLBACK - If retry still produces duplicates, add numeric suffix
                                var finalName = retryResult.Name;

                                if (_existingFantasyEntryNames.Contains(retryResult.Name) || _usedFantasyEntryNames.Contains(retryResult.Name))
                                {
                                    Logger.LogWarning("[DuplicatePrevention] Retry still produced duplicate fantasy entry name: {Name}. Applying numeric suffix fallback.", retryResult.Name);

                                    // Apply numeric suffix fallback (-2, -3, etc.)
                                    var counter = 2;
                                    while ((_existingFantasyEntryNames.Contains($"{retryResult.Name}-{counter}") ||
                                            _usedFantasyEntryNames.Contains($"{retryResult.Name}-{counter}")) && counter < 100)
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
                                _existingFantasyEntryNames.Add(finalName);
                                _usedFantasyEntryNames.Add(finalName);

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
                    Logger.LogError(
                        "Fantasy entry not created for GroupID: {GroupId}, index: {FantasyGroupCount} with entryCounter: {EntryCounter}. Reason: {ModelError}",
                        plan.Group.GroupKey, plan.GroupIndex, plan.EntryIndex, vmFantasyEntry.ViewModelErrorText);
                    _numberOfFantasyEntriesNotCreated++;
                    ReleaseEntryReservation(plan.UserId, TournamentToFantasyGameTypeKey);
                }
                else
                {
                    _numberOfFantasyEntriesCreated++;
                }
            }
            catch (Exception ex)
            {
                ReleaseEntryReservation(plan.UserId, TournamentToFantasyGameTypeKey);
                Logger.LogError(ex, "Error adding FantasyEntry");
            }

            _progressValueFantasyEntry += _progressStepFantasyEntry;
            entriesProcessed++;

            // Update UI every 10 entries instead of every single entry
            if (entriesProcessed % uiUpdateBatchSize == 0 || entriesProcessed == entryPlans.Count)
            {
                await InvokeAsync(StateHasChanged);
            }
        }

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

    /// <summary>
    /// Selects random teams up to the salary cap budget using greedy random selection.
    /// Used as fallback when AI selection is disabled or fails.
    /// </summary>
    /// <param name="allElements">All available teams in the tournament.</param>
    /// <param name="existingSelected">Already selected teams to build upon (usually empty for Fantasy).</param>
    /// <param name="fantasySalaryCup">Maximum total salary cap for the selection.</param>
    /// <returns>List of randomly selected teams that fit within the salary cap.</returns>
    /// <remarks>
    /// Selection algorithm:
    /// 1. Copies existing selected teams (if any)
    /// 2. Calculates remaining budget
    /// 3. Filters teams that fit in budget and aren't already selected
    /// 4. Randomly selects from available teams
    /// 5. Repeats until no more teams fit or no teams available
    ///
    /// Used by both Fantasy and Traditional entry creation as fallback selection method.
    /// </remarks>
    private static List<TournamentToTeam> AddRandomElementsUpToBudget(
        List<TournamentToTeam> allElements,
        List<TournamentToTeam> existingSelected,
        decimal fantasySalaryCup)
    {
        // Create a copy of the existing selected list to avoid modifying the original
        var selected = new List<TournamentToTeam>(existingSelected);
        var initialSelectedCount = selected.Count;
        decimal total = selected.Sum(e => e.FantasyValue);

        // Create a list of remaining elements (those not already selected)
        var remaining = allElements.Except(selected).ToList();

        var rand = new Random();
        var canAddMore = true;

        CreateListPickForMe(fantasySalaryCup, canAddMore, remaining, rand, total, selected);

        if (initialSelectedCount == selected.Count)
        {
            selected.Clear();
            total = 0;
            remaining = allElements.ToList();
            rand = new Random();
            canAddMore = true;
            CreateListPickForMe(fantasySalaryCup, canAddMore, remaining, rand, total, selected);
        }

        return selected;
    }

    /// <summary>
    /// Populates the selected list with random elements from the remaining list while adhering to the specified fantasy salary cap.
    /// </summary>
    /// <param name="fantasySalaryCup">The maximum allowable total fantasy value for the selected elements.</param>
    /// <param name="canAddMore">A flag indicating whether more elements can be added to the selected list.</param>
    /// <param name="remaining">The list of elements available for selection.</param>
    /// <param name="rand">An instance of <see cref="Random"/> used for shuffling and random selection.</param>
    /// <param name="total">The current total fantasy value of the selected elements.</param>
    /// <param name="selected">The list to which elements are added based on the selection criteria.</param>
    private static void CreateListPickForMe(decimal fantasySalaryCup, bool canAddMore, List<TournamentToTeam> remaining,
        Random rand,
        decimal total, List<TournamentToTeam> selected)
    {
        while (canAddMore && remaining.Count > 0)
        {
            // Shuffle the remaining elements
            var shuffled = remaining.OrderBy(e => rand.Next()).ToList();
            canAddMore = false;

            foreach (var elem in shuffled)
            {
                if (total + elem.FantasyValue <= fantasySalaryCup)
                {
                    selected.Add(elem);
                    total += elem.FantasyValue;
                    remaining.Remove(elem);
                    canAddMore = true; // We can try again
                }
            }
        }
    }

    #endregion
}


