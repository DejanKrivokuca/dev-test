using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Ignyte.MOTB.Blazor.Server.Services;
using Ignyte.MOTB.DataAccess.Users.Query;
using Newtonsoft.Json;
using Ignyte.MOTB.RazorComponents.SharedClasses;

namespace Ignyte.MOTB.Blazor.Server.Components.Pages.Admin.FakeUsers;

public partial class CreateFakeUser
{
    #region Groups

    /// <summary>
    /// Creates groups of fake users for the tournament with AI-generated names and random configurations.
    /// Groups users into teams for Fantasy or Traditional game types with varying sizes and settings.
    /// </summary>
    /// <param name="rnd">Random instance for generating group configurations (size, price, payment method, public/private).</param>
    /// <returns>A list of created GroupTournamentWithUsers containing group metadata and assigned user IDs.</returns>
    /// <remarks>
    /// Process flow:
    /// 1. Validates prerequisites (fake users exist, enabled game types available)
    /// 2. Starts groups stopwatch for time tracking
    /// 3. Iteratively builds group creation plans with random configurations
    /// 4. Batches plans and requests AI-generated group names
    /// 5. Persists groups to database with fallback names if AI fails
    /// 6. Assigns users to groups and tracks counters
    /// 7. Stops groups stopwatch
    ///
    /// Group configuration:
    /// - Size: Random between 3-10 users (or remaining users if fewer)
    /// - Public/Private: 30% chance of public group
    /// - Game type: Randomly selected from Fantasy/Traditional based on tournament settings
    /// - Max entries per player: Random 3-10, capped by tournament limit
    /// - Entry price: Random $5-$15 in $0.05 increments
    /// - Payment method: Random from Visa/MasterCard/Amex/Discover
    ///
    /// AI Integration:
    /// - Batch size configurable via appsettings (GroupNameBatchSize)
    /// - Provides tournament name, game type, group size, region, notable teams
    /// - Generates creative group names and short names (slugs)
    /// - Falls back to "Team {GUID}" if AI unavailable
    /// </remarks>
    private async Task<List<GroupTournamentWithUsers>> CreateGroupsAsync(Random rnd)
    {
        if (_fakeUsersAdded <= 0)
        {
            Logger.LogError("No fake users found to create groups.");
            return [];
        }

        var enabledGameTypes = GetEnabledGroupGameTypes();
        if (enabledGameTypes.Count == 0)
        {
            const string message = "Selected tournament does not have any enabled group game types.";
            Logger.LogError(message);
            TNS.ShowError(message, NotificationTarget.Server);
            return [];
        }

        var paymentMethods = new List<string> { "Visa", "MasterCard", "American Express", "Discover" };
        var groups = new List<GroupTournamentWithUsers>();

        _numberOfGroups = 0;
        _numberOfPrivateFantasyGroups = 0;
        _numberOfPrivateTraditionalGroups = 0;
        _numberOfPublicFantasyGroups = 0;
        _numberOfPublicTraditionalGroups = 0;

        _progressStepGroups = MaxValue / _fakeUsersAdded;
        _progressValueGroups = 0;

        const int minGroupSize = 3;
        const int maxGroupSize = 10;
        _currentRow = 0;

        // Start groups stopwatch - only runs during group creation
        _groupsStopwatch = Stopwatch.StartNew();

        var pendingPlans = new List<GroupCreationPlan>();
        var groupBatchSize = Math.Clamp(OpenAiSettingsOptions?.Value.GroupNameBatchSize ?? 25, 1, 100);

        while (_currentRow < _fakeUsersAdded)
        {
            var plan = BuildGroupCreationPlan(minGroupSize, maxGroupSize, _currentRow, paymentMethods, rnd, enabledGameTypes);
            if (plan is null)
            {
                break;
            }

            pendingPlans.Add(plan);
            _currentRow += plan.GroupSize;

            if (pendingPlans.Count >= groupBatchSize)
            {
                await PersistGroupBatchAsync(pendingPlans, groups);
                pendingPlans.Clear();
            }
        }

        if (pendingPlans.Count > 0)
        {
            await PersistGroupBatchAsync(pendingPlans, groups);
            pendingPlans.Clear();
        }

        // Stop groups stopwatch
        _groupsStopwatch?.Stop();
        await InvokeAsync(StateHasChanged);

        return groups;
    }

    /// <summary>
    /// Builds a group creation plan with randomized configuration and AI name generation request.
    /// Determines group size, public/private status, game type, pricing, and prepares fallback values.
    /// </summary>
    /// <param name="minGroupSize">Minimum allowed group size (typically 3).</param>
    /// <param name="maxGroupSize">Maximum allowed group size (typically 10).</param>
    /// <param name="currentRow">Current position in the fake user list (determines leader and members).</param>
    /// <param name="paymentMethods">List of available payment methods for random selection.</param>
    /// <param name="rnd">Random instance for generating configuration values.</param>
    /// <param name="enabledGameTypes">List of enabled game types (Fantasy/Traditional) for the tournament.</param>
    /// <returns>A GroupCreationPlan with all configuration details, or null if no remaining users.</returns>
    /// <remarks>
    /// Configuration randomization:
    /// - Group size: Random between min/max, capped by remaining users
    /// - Public probability: 30% (0.3)
    /// - Game type: Random selection from enabled types
    /// - Entry price: Random $5.00-$15.00 in $0.05 increments
    /// - Max entries: Random 3-10, capped by tournament limit
    /// - Leader: First user in the group (at currentRow)
    ///
    /// AI request context:
    /// - Tournament name, game type, group size
    /// - Region from leader's city
    /// - Top 6 seeded teams from tournament
    /// - Leader's favorite team as potential theme
    /// </remarks>
    private GroupCreationPlan? BuildGroupCreationPlan(
        int minGroupSize,
        int maxGroupSize,
        int currentRow,
        IReadOnlyList<string> paymentMethods,
        Random rnd,
        IReadOnlyList<GroupGameTypeOption> enabledGameTypes)
    {
        var remainingUsers = _fakeUsersAdded - currentRow;
        if (remainingUsers <= 0)
        {
            return null;
        }

        var groupSize = _random.Next(minGroupSize, maxGroupSize + 1);
        if (groupSize > remainingUsers)
        {
            groupSize = remainingUsers;
        }

        if (groupSize <= 0)
        {
            return null;
        }

        var isPublic = _random.NextDouble() < 0.3;
        var selectedGameType = enabledGameTypes[rnd.Next(enabledGameTypes.Count)];
        var isFantasy = selectedGameType.IsFantasy;
        var leaderUserId = _fakeUserList[currentRow];

        var fallbackGroupName = $"Team {Guid.NewGuid():N}".Substring(0, 8);
        var fallbackShortName = SanitizeSlug(fallbackGroupName, "group", 20);

        var notableTeams = TournamentToTeams
            .Where(t => !string.IsNullOrWhiteSpace(t.TeamName))
            .OrderBy(t => t.Seed)
            .Select(t => t.TeamName)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Take(6)
            .ToList();

        var request = new GroupNameRequest(
            TournamentName: _selectedTournament?.Name ?? "Tournament",
            IsFantasy: isFantasy,
            GroupSize: groupSize,
            Region: GetUserCity(leaderUserId),
            NotableTeams: notableTeams,
            ExistingTheme: GetUserFavoriteTeam(leaderUserId));

        var paymentMethod = paymentMethods[rnd.Next(paymentMethods.Count)];
        var requestedMaxEntriesPerPlayer = rnd.Next(8) + 3;
        var maxEntriesPerPlayer = Math.Min(requestedMaxEntriesPerPlayer, _tournamentMaxEntriesPerPlayer);
        maxEntriesPerPlayer = Math.Max(1, maxEntriesPerPlayer);

        const int steps = ((1500 - 500) / 5) + 1;
        var entryPrice = (rnd.Next(steps) * 5) + 500;

        return new GroupCreationPlan(
            StartIndex: currentRow,
            Group: new GroupTournamentWithUsers(),
            LeaderUserId: leaderUserId,
            GameType: selectedGameType,
            IsPublic: isPublic,
            IsFantasy: isFantasy,
            GroupSize: groupSize,
            MaxEntriesPerPlayer: maxEntriesPerPlayer,
            EntryPrice: entryPrice,
            PaymentMethod: paymentMethod,
            FallbackName: fallbackGroupName,
            FallbackShortName: fallbackShortName,
            Request: request);
    }

    /// <summary>
    /// Persists a batch of group creation plans to the database with AI-generated or fallback names.
    /// Requests AI names for entire batch, creates GroupToTournament records, and assigns users.
    /// </summary>
    /// <param name="plans">List of group creation plans to persist in this batch.</param>
    /// <param name="groups">Output list where successfully created groups are added.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    /// <remarks>
    /// Process flow:
    /// 1. Requests AI batch name generation for all plans
    /// 2. Iterates through plans and creates each group:
    ///    - Uses AI name if available, otherwise fallback GUID-based name
    ///    - Creates GroupToTournament record with all configuration
    ///    - Retrieves created group key
    ///    - Builds GroupTournamentWithUsers object
    ///    - Updates public/private and Fantasy/Traditional counters
    ///    - Assigns leader and remaining users to group
    ///    - Updates progress bar
    /// 3. Updates UI after each group creation
    ///
    /// Error handling:
    /// - Logs error if AI batch generation fails, continues with fallback names
    /// - Logs error if individual group creation fails via CSLA exception
    /// - Group is not added to output list if creation fails
    /// </remarks>
    private async Task PersistGroupBatchAsync(
        IReadOnlyList<GroupCreationPlan> plans,
        List<GroupTournamentWithUsers> groups)
    {
        if (plans.Count == 0)
        {
            return;
        }

        GroupNameResult?[] batchResults = [];

        try
        {
            // FIRST ATTEMPT - Generate group names without exclusions
            var firstAttempt = await OpenAiGenerator.TryGenerateGroupNamesAsync(
                plans.Select(plan => plan.Request).ToList(),
                excludedNames: null);  // No exclusions on first try

            // Convert to mutable array so we can update indices during retry
            batchResults = firstAttempt.ToArray();

            // VALIDATION - Check for duplicates against existing database names
            var duplicateNames = new List<string>();
            var retryIndices = new List<int>();

            for (var i = 0; i < batchResults.Length; i++)
            {
                var result = batchResults[i];
                if (result == null || string.IsNullOrWhiteSpace(result.Name)) continue;

                var hasDuplicateName = _existingGroupNames.Contains(result.Name);
                var hasDuplicateShortName = !string.IsNullOrWhiteSpace(result.ShortName) &&
                                           _existingGroupShortNames.Contains(result.ShortName);

                if (hasDuplicateName || hasDuplicateShortName)
                {
                    if (hasDuplicateName)
                    {
                        Logger.LogWarning("[DuplicatePrevention] Duplicate group name detected: {Name}", result.Name);
                    }
                    if (hasDuplicateShortName)
                    {
                        Logger.LogWarning("[DuplicatePrevention] Duplicate group short name detected: {ShortName}", result.ShortName);
                    }
                    duplicateNames.Add(result.Name);
                    retryIndices.Add(i);
                }
                else
                {
                    // Add to session tracking to prevent duplicates within same batch
                    _existingGroupNames.Add(result.Name);
                    if (!string.IsNullOrWhiteSpace(result.ShortName))
                    {
                        _existingGroupShortNames.Add(result.ShortName);
                    }
                }
            }

            // RETRY - Only for duplicates with small exclusion list
            if (retryIndices.Count > 0)
            {
                Logger.LogWarning("[DuplicatePrevention] Found {Count} duplicate group names. Retrying with exclusions...", retryIndices.Count);

                var retryRequests = retryIndices.Select(i => plans[i].Request).ToList();
                var retryResults = await OpenAiGenerator.TryGenerateGroupNamesAsync(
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
                        var finalShortName = retryResult.ShortName;

                        // Check for duplicate Name
                        if (_existingGroupNames.Contains(retryResult.Name))
                        {
                            Logger.LogWarning("[DuplicatePrevention] Retry still produced duplicate group name: {Name}. Applying numeric suffix fallback.", retryResult.Name);

                            // Apply numeric suffix fallback (-2, -3, etc.)
                            var counter = 2;
                            while (_existingGroupNames.Contains($"{retryResult.Name}-{counter}") && counter < 100)
                            {
                                counter++;
                            }
                            finalName = $"{retryResult.Name}-{counter}";
                        }

                        // Check for duplicate ShortName
                        if (!string.IsNullOrWhiteSpace(finalShortName) && _existingGroupShortNames.Contains(finalShortName))
                        {
                            Logger.LogWarning("[DuplicatePrevention] Retry still produced duplicate group short name: {ShortName}. Applying numeric suffix fallback.", finalShortName);

                            // Apply numeric suffix fallback (-2, -3, etc.)
                            var counter = 2;
                            while (_existingGroupShortNames.Contains($"{finalShortName}-{counter}") && counter < 100)
                            {
                                counter++;
                            }
                            finalShortName = $"{finalShortName}-{counter}";
                        }

                        // Create updated result with fallback name/shortname if needed
                        if (finalName != retryResult.Name || finalShortName != retryResult.ShortName)
                        {
                            retryResult = retryResult with { Name = finalName, ShortName = finalShortName };
                        }

                        // Add final validated name and short name to tracking HashSets
                        _existingGroupNames.Add(finalName);
                        if (!string.IsNullOrWhiteSpace(finalShortName))
                        {
                            _existingGroupShortNames.Add(finalShortName);
                        }

                        batchResults[retryIndices[i]] = retryResult;
                    }
                }

                Logger.LogInformation("[DuplicatePrevention] Retry complete. {Count} group names regenerated.", retryIndices.Count);
            }
        }
        catch (Exception ex)
        {
            Logger.LogDebug(ex, "Failed to generate AI group names batch; using fallback names.");
            batchResults = [];
        }

        for (var index = 0; index < plans.Count; index++)
        {
            var plan = plans[index];
            var aiResult = batchResults.Length > index ? batchResults[index] : null;

            var groupName = UseOrFallback(aiResult?.Name, plan.FallbackName);
            var shortGroupName = SanitizeSlug(aiResult?.ShortName ?? plan.FallbackShortName, "group", 20);

            await vmGroupToTournament.RefreshAsync(() => groupToTournamentPortal.CreateAsync());
            vmGroupToTournament.Model.CreatedBy = await GetUserName();
            vmGroupToTournament.Model.IsPublic = plan.IsPublic;
            vmGroupToTournament.Model.Name = groupName;
            vmGroupToTournament.Model.ShortName = shortGroupName;
            vmGroupToTournament.Model.GroupLeaderId = plan.LeaderUserId;
            vmGroupToTournament.Model.EntryPaymentMethod = plan.PaymentMethod;
            vmGroupToTournament.Model.MaxEntriesPerPlayer = plan.MaxEntriesPerPlayer;
            vmGroupToTournament.Model.EntryPrice = plan.EntryPrice;
            vmGroupToTournament.Model.TTournamentKey = _fakeUsersTournamentKey!.Value;
            vmGroupToTournament.Model.TGameTypeKey = plan.GameType.GameTypeKey;

            await vmGroupToTournament.SaveAsync();

            if (vmGroupToTournament.Exception == null)
            {
                var groupId = (await groupToTournamentPortal.FetchAsync(vmGroupToTournament.Model.Key)).TGroupKey;

                var group = plan.Group;
                group.GroupKey = groupId;
                group.GroupSize = plan.GroupSize;
                group.MaxNumberOfEntriesPerUser = plan.MaxEntriesPerPlayer;
                group.IsPublic = plan.IsPublic;
                group.IsFantasy = plan.IsFantasy;
                group.GroupToTournamentKey = vmGroupToTournament.Model.Key!.Value;
                group.UserIds.Add(plan.LeaderUserId);
                _groupNamesByGroupKey[groupId] = groupName;

                ManageCounters(plan.IsPublic, plan.IsFantasy);

                await AddUsersToGroupsAsync(plan.StartIndex, group);
                groups.Add(group);

                _progressValueGroups += _progressStepGroups * group.GroupSize;
            }
            else
            {
                Logger.LogError("Error creating group: {ExceptionObject}", vmGroupToTournament.Exception);
            }

            await InvokeAsync(StateHasChanged);
        }
    }

    /// <summary>
    /// Updates the group counters based on visibility (public/private) and type (Fantasy/Traditional).
    /// Increments the appropriate category counter and total group count.
    /// </summary>
    /// <param name="isPublic">True if the group is public, false if private.</param>
    /// <param name="isFantasy">True if the group is Fantasy, false if Traditional.</param>
    /// <remarks>
    /// Counters updated:
    /// - _numberOfPublicFantasyGroups
    /// - _numberOfPublicTraditionalGroups
    /// - _numberOfPrivateFantasyGroups
    /// - _numberOfPrivateTraditionalGroups
    /// - _numberOfGroups (total across all categories)
    /// </remarks>
    private void ManageCounters(bool isPublic, bool isFantasy)
    {
        if (isPublic)
        {
            if (isFantasy)
            {
                _numberOfPublicFantasyGroups++;
            }
            else
            {
                _numberOfPublicTraditionalGroups++;
            }
        }
        else
        {
            if (isFantasy)
            {
                _numberOfPrivateFantasyGroups++;
            }
            else
            {
                _numberOfPrivateTraditionalGroups++;
            }
        }

        _numberOfGroups++;
    }

    /// <summary>
    /// Adds remaining users to a group after the leader has been assigned.
    /// Creates GroupToUser associations and updates the GroupTournamentWithUsers object.
    /// </summary>
    /// <param name="currentRow">Starting index in _fakeUserList where this group begins (leader is at this index).</param>
    /// <param name="groupTournamentUsers">The group object to add users to (leader already added at index 0).</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    /// <remarks>
    /// Process:
    /// 1. Starts at index 1 (skips leader who's already at currentRow)
    /// 2. Iterates through next (groupSize - 1) users from _fakeUserList
    /// 3. Creates GroupToUser record for each user
    /// 4. Adds userId to groupTournamentUsers.UserIds tracking list
    /// 5. Saves each association individually to database
    ///
    /// Note: Leader (currentRow + 0) is handled separately in PersistGroupBatchAsync
    /// </remarks>
    private async Task AddUsersToGroupsAsync(int currentRow, GroupTournamentWithUsers groupTournamentUsers)
    {
        for (var j = 1; j < groupTournamentUsers.GroupSize; j++)
        {
            var userId = _fakeUserList[currentRow + j];
            await vmGroupToUser.RefreshAsync(() => groupToUserPortal.CreateAsync());
            vmGroupToUser.Model.CreatedBy = await GetUserName();
            vmGroupToUser.Model.TGroupKey = groupTournamentUsers.GroupKey;
            vmGroupToUser.Model.TIdentityUserId = userId;
            groupTournamentUsers.UserIds.Add(userId);

            await vmGroupToUser.SaveAsync();
        }
    }

    /// <summary>
    /// Represents a complete plan for creating a group, including all configuration and AI generation request.
    /// Created by BuildGroupCreationPlan and persisted by PersistGroupBatchAsync.
    /// </summary>
    /// <param name="StartIndex">Index in _fakeUserList where this group's users start (leader position).</param>
    /// <param name="Group">Empty GroupTournamentWithUsers object to be populated during persistence.</param>
    /// <param name="LeaderUserId">User ID of the group leader (first user in the group).</param>
    /// <param name="GameType">Selected game type (Fantasy or Traditional) for this group.</param>
    /// <param name="IsPublic">True if group is public (30% probability), false if private.</param>
    /// <param name="IsFantasy">True if Fantasy game type, false if Traditional.</param>
    /// <param name="GroupSize">Number of users in this group (3-10, or remaining users if fewer).</param>
    /// <param name="MaxEntriesPerPlayer">Maximum entries per player for this group (random 3-10, capped by tournament limit).</param>
    /// <param name="EntryPrice">Entry price in cents (random $5-$15 in $0.05 increments).</param>
    /// <param name="PaymentMethod">Payment method (random from Visa/MasterCard/Amex/Discover).</param>
    /// <param name="FallbackName">GUID-based fallback group name if AI generation fails.</param>
    /// <param name="FallbackShortName">GUID-based fallback short name (slug) if AI generation fails.</param>
    /// <param name="Request">AI generation request with context (tournament, size, region, notable teams, theme).</param>
    private sealed record GroupCreationPlan(
        int StartIndex,
        GroupTournamentWithUsers Group,
        Guid LeaderUserId,
        GroupGameTypeOption GameType,
        bool IsPublic,
        bool IsFantasy,
        int GroupSize,
        int MaxEntriesPerPlayer,
        int EntryPrice,
        string PaymentMethod,
        string FallbackName,
        string FallbackShortName,
        GroupNameRequest Request);

    #endregion
}
