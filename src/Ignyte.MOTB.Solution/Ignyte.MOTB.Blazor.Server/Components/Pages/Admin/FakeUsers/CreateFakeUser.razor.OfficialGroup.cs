using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Ignyte.MOTB.BusinessLayer.GroupToTournaments;
using Ignyte.MOTB.BusinessLayer.Games;
using Ignyte.MOTB.BusinessLayer.FantasyDraftedTeams;
using Ignyte.MOTB.DataAccess.SharedConstants;
using Ignyte.MOTB.DataAccess.FantasyDraftedTeams;
using Ignyte.MOTB.RazorComponents.SharedServices;
using Ignyte.MOTB.DataAccess.GroupToTournaments.Query;
using Ignyte.MOTB.Blazor.Server.Services;
using Ignyte.MOTB.BusinessLayer.TournamentToTeams;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Newtonsoft.Json;

namespace Ignyte.MOTB.Blazor.Server.Components.Pages.Admin.FakeUsers;

public partial class CreateFakeUser
{
    #region Official Group Entries

    /// <summary>
    /// Creates Fantasy, Traditional, and RandomPick entries for all fake users in the Official/System Group.
    /// This is Phase 4 of the fake user generation workflow, executed only if _includeOfficialGroupEntries is enabled.
    /// </summary>
    /// <remarks>
    /// Process:
    /// 1. Finds GroupToTournament records for the System Group and selected tournament
    /// 2. For each fake user, creates up to 3 entries (one per game type that has a GroupToTournament record)
    /// 3. No GroupToUser creation needed - System Group uses entry-based access (HybridTournamentStrategy)
    /// </remarks>
    private async Task CreateOfficialGroupEntriesAsync()
    {
        var systemGroupKey = EntityConstants.SystemGroups.SystemGroup;

        // Fetch GroupToTournament records for the System Group + selected tournament
        List<GroupToTournament> officialGroupToTournaments;
        try
        {
            var query = new GroupToTournamentListQueryPageObject()
            {
                TournamentIsPublishedSearchTerm = null,
                Skip = 0,
                Take = int.MaxValue,
                TournamentKeySearchTerm = _fakeUsersTournamentKey
            };
            var jsonData = JsonConvert.SerializeObject(query);
            var allGroupToTournaments = await groupToTournamentListPortal.FetchAsync(jsonData, string.Empty);

            officialGroupToTournaments = allGroupToTournaments
                .Where(gtt => gtt.TGroupKey == systemGroupKey)
                .ToList();
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "[OfficialGroup] Failed to fetch GroupToTournament records for System Group.");
            TNS.ShowError("Failed to load Official Group data.");
            return;
        }

        if (officialGroupToTournaments.Count == 0)
        {
            Logger.LogWarning("[OfficialGroup] No GroupToTournament records found for System Group and tournament {TournamentKey}.", _fakeUsersTournamentKey);
            return;
        }

        // Find GroupToTournament for each game type
        Guid? fantasyGttKey = null;
        Guid? traditionalGttKey = null;
        Guid? randomPickGttKey = null;

        foreach (var gtt in officialGroupToTournaments)
        {
            if (gtt.TGameTypeKey == _fantasyGameTypeKey && gtt.Key.HasValue)
                fantasyGttKey = gtt.Key.Value;
            else if (gtt.TGameTypeKey == _traditionalGameTypeKey && gtt.Key.HasValue)
                traditionalGttKey = gtt.Key.Value;
            else if (gtt.TGameTypeKey == _randomPickGameTypeKey && gtt.Key.HasValue)
                randomPickGttKey = gtt.Key.Value;
        }

        // If _randomPickGameTypeKey wasn't resolved by name, try matching by well-known GUID
        if (randomPickGttKey == null)
        {
            var rpGtt = officialGroupToTournaments.FirstOrDefault(gtt =>
                gtt.TGameTypeKey == EntityConstants.GameTypes.RandomPick && gtt.Key.HasValue);
            if (rpGtt != null)
                randomPickGttKey = rpGtt.Key!.Value;
        }

        var gameTypesAvailable = 0;
        if (fantasyGttKey.HasValue) gameTypesAvailable++;
        if (traditionalGttKey.HasValue) gameTypesAvailable++;
        if (randomPickGttKey.HasValue) gameTypesAvailable++;

        if (gameTypesAvailable == 0)
        {
            Logger.LogWarning("[OfficialGroup] No game types found for System Group. Skipping official group entries.");
            return;
        }

        _totalNumberOfOfficialGroupEntries = _fakeUserList.Count * gameTypesAvailable;
        if (_totalNumberOfOfficialGroupEntries <= 0) return;

        _progressStepOfficialGroup = MaxValue / (double)_totalNumberOfOfficialGroupEntries;
        _progressValueOfficialGroup = 0;

        Logger.LogInformation(
            "[OfficialGroup] Creating {Total} official group entries for {Users} users ({GameTypes} game types: F={Fantasy}, T={Traditional}, RP={RandomPick}).",
            _totalNumberOfOfficialGroupEntries, _fakeUserList.Count, gameTypesAvailable,
            fantasyGttKey.HasValue, traditionalGttKey.HasValue, randomPickGttKey.HasValue);

        var createdByUsername = await GetUserName();
        var rnd = new Random();
        var officialGroupName = _groupNamesByGroupKey.TryGetValue(systemGroupKey, out var gn) ? gn : "Official Group";
        var tournamentName = _selectedTournament?.Name ?? "Tournament";

        // ── Phase A: Build EntryInfoRequest list for ALL entries (batch pre-computation) ──
        var allRequests = new List<EntryInfoRequest>();
        var preSelectedRandomPickTeams = new Dictionary<Guid, TournamentToTeam>();
        var hasFantasy = fantasyGttKey.HasValue && TournamentToFantasyGameTypeKey.HasValue;
        var hasTraditional = traditionalGttKey.HasValue && TournamentToTraditionalGameTypeKey.HasValue;
        var hasRandomPick = randomPickGttKey.HasValue && TournamentToRandomPickGameTypeKey.HasValue && TournamentToTeams.Count > 0;

        foreach (var userId in _fakeUserList)
        {
            if (hasFantasy)
            {
                allRequests.Add(new EntryInfoRequest(
                     Constants.Entry.Name.Fantasy, GetUserDisplayName(userId), officialGroupName,
                    tournamentName, [], GetPersonaSummary(userId)));
            }

            if (hasTraditional)
            {
                allRequests.Add(new EntryInfoRequest(
                    Constants.Entry.Name.Traditional, GetUserDisplayName(userId), officialGroupName,
                    tournamentName, [], GetPersonaSummary(userId)));
            }

            if (hasRandomPick)
            {
                var selectedTeam = TournamentToTeams[rnd.Next(TournamentToTeams.Count)];
                preSelectedRandomPickTeams[userId] = selectedTeam;
                allRequests.Add(new EntryInfoRequest(
                    Constants.Entry.Name.RandomPickNoSpace, GetUserDisplayName(userId), officialGroupName,
                    tournamentName, selectedTeam.TeamName != null ? [selectedTeam.TeamName] : [],
                    GetPersonaSummary(userId)));
            }
        }

        // ── Phase B: Batch call to OpenAI for all entry names ──
        var batchResults = new EntryInfoResult?[allRequests.Count];

        if (allRequests.Count > 0)
        {
            var batchSize = Math.Clamp(OpenAiSettingsOptions?.Value.EntryInfoBatchSize ?? 25, 1, 100);
            Logger.LogInformation("[OfficialGroup] Requesting batch entry info for {Count} entries (batch size: {BatchSize}).",
                allRequests.Count, batchSize);

            for (var offset = 0; offset < allRequests.Count; offset += batchSize)
            {
                var slice = allRequests.Skip(offset).Take(batchSize).ToList();
                try
                {
                    var results = await OpenAiGenerator.TryGenerateEntryInfosAsync(slice, excludedNames: null);
                    for (var i = 0; i < results.Count && (offset + i) < batchResults.Length; i++)
                        batchResults[offset + i] = results[i];
                }
                catch (Exception ex)
                {
                    Logger.LogDebug(ex, "[OfficialGroup] Failed to generate AI entry info batch; entries will use fallback names.");
                }
            }

            var precomputed = batchResults.Count(r => r != null);
            Logger.LogInformation("[OfficialGroup] Batch complete. {Precomputed}/{Total} entries have precomputed AI info.",
                precomputed, allRequests.Count);
        }

        // ── Phase C: Create entries using precomputed info ──
        var resultIndex = 0;

        foreach (var userId in _fakeUserList)
        {
            // Fantasy entry in Official Group
            if (hasFantasy)
            {
                await CreateOfficialFantasyEntryAsync(userId, fantasyGttKey!.Value, createdByUsername, rnd,
                    batchResults[resultIndex++]);
            }

            // Traditional entry in Official Group
            if (hasTraditional)
            {
                await CreateOfficialTraditionalEntryAsync(userId, traditionalGttKey!.Value, createdByUsername,
                    batchResults[resultIndex++]);
            }

            // RandomPick entry in Official Group
            if (hasRandomPick)
            {
                await CreateRandomPickEntryAsync(userId, randomPickGttKey!.Value, TournamentToRandomPickGameTypeKey!.Value,
                    createdByUsername, rnd, batchResults[resultIndex++],
                    preSelectedRandomPickTeams[userId]);
            }
        }

        await InvokeAsync(StateHasChanged);
        Logger.LogInformation("[OfficialGroup] Completed. Created: {Created}, Not created: {NotCreated}.",
            _numberOfOfficialGroupEntriesCreated, _numberOfOfficialGroupEntriesNotCreated);
    }

    /// <summary>
    /// Creates a single Fantasy entry for a fake user in the Official Group.
    /// </summary>
    private async Task CreateOfficialFantasyEntryAsync(Guid userId, Guid groupToTournamentKey, string createdByUsername, Random rnd,
        EntryInfoResult? precomputedInfo = null)
    {
        try
        {
            await vmFantasyEntry.RefreshAsync(() => fantasyEntryPortal.CreateAsync());

            var timeout = TimeSpan.FromSeconds(10);
            var sw = Stopwatch.StartNew();
            while (vmFantasyEntry.Model == null)
            {
                if (sw.Elapsed > timeout)
                {
                    Logger.LogError("[OfficialGroup] Fantasy entry model did not initialize for user {UserId}.", userId);
                    _numberOfOfficialGroupEntriesNotCreated++;
                    _progressValueOfficialGroup += _progressStepOfficialGroup;
                    return;
                }
                await Task.Delay(50);
            }

            var fallbackName = GetNextFallbackEntryName(userId);
            var entryName = await ResolveEntryNameAsync(
                Constants.Entry.Name.Fantasy,
                userId,
                EntityConstants.SystemGroups.SystemGroup,
                [],
                fallbackName,
                _usedFantasyEntryNames,
                precomputedInfo);

            vmFantasyEntry.Model!.Name = entryName;
            vmFantasyEntry.Model.TOfficialTournamentToGameTypeKey = TournamentToFantasyGameTypeKey;
            vmFantasyEntry.Model.TGroupToTournamentKey = groupToTournamentKey;
            vmFantasyEntry.Model.TIdentityUserId = userId;
            vmFantasyEntry.Model.CreatedBy = createdByUsername;
            vmFantasyEntry.Model.AllowAdminOverride = true;

            // Select random teams within salary cap
            var selectedTeams = FantasyPickForMeService.AddRandomElementsUpToBudget(TournamentToTeams, [], _fantasyTournamentSalaryCap);
            foreach (var team in selectedTeams)
            {
                var dtoElement = new FantasyDraftedTeamDTO
                {
                    TeamKey = team.TTeamKey,
                    CreatedBy = createdByUsername
                };
                vmFantasyEntry.Model.FantasyDraftedTeamList.Add(
                    await fantasyDraftedTeamChildPortal.CreateChildAsync(dtoElement));
            }

            await vmFantasyEntry.SaveAsync();
            if (vmFantasyEntry.Exception != null)
            {
                var failName = GetUserDisplayName(userId);
                Logger.LogError("[OfficialGroup] Fantasy entry FAILED. Name: {EntryName}, User: {UserName} ({UserId}), GttKey: {GttKey}. Reason: {Error}",
                    entryName, failName, userId, groupToTournamentKey, vmFantasyEntry.ViewModelErrorText);
                _numberOfOfficialGroupEntriesNotCreated++;
            }
            else
            {
                _numberOfOfficialGroupEntriesCreated++;
                var userName = GetUserDisplayName(userId);
                Logger.LogInformation("[OfficialGroup] Fantasy entry created. Name: {EntryName}, User: {UserName} ({UserId}), Teams: {TeamCount}",
                    entryName, userName, userId, selectedTeams.Count);
            }
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "[OfficialGroup] Error creating Fantasy entry for user {UserId}.", userId);
            _numberOfOfficialGroupEntriesNotCreated++;
        }

        _progressValueOfficialGroup += _progressStepOfficialGroup;
    }

    /// <summary>
    /// Creates a single Traditional entry for a fake user in the Official Group.
    /// </summary>
    private async Task CreateOfficialTraditionalEntryAsync(Guid userId, Guid groupToTournamentKey, string createdByUsername,
        EntryInfoResult? precomputedInfo = null)
    {
        try
        {
            await vmTraditionalEntry.RefreshAsync(() => traditionalEntryPortal.CreateAsync());

            var timeout = TimeSpan.FromSeconds(10);
            var sw = Stopwatch.StartNew();
            while (vmTraditionalEntry.Model == null)
            {
                if (sw.Elapsed > timeout)
                {
                    Logger.LogError("[OfficialGroup] Traditional entry model did not initialize for user {UserId}.", userId);
                    _numberOfOfficialGroupEntriesNotCreated++;
                    _progressValueOfficialGroup += _progressStepOfficialGroup;
                    return;
                }
                await Task.Delay(50);
            }

            if (_tournamentGames is not null)
            {
                var preparedGameList = BrockerConnectionWithOldBracketAndGames(_tournamentGames);
                _tournamentGames.Clear();
                _tournamentGames.AddRange(preparedGameList);
            }

            var fallbackName = GetNextFallbackEntryName(userId);
            var entryName = await ResolveEntryNameAsync(
                Constants.Entry.Name.Traditional,
                userId,
                EntityConstants.SystemGroups.SystemGroup,
                [],
                fallbackName,
                _usedTraditionalEntryNames,
                precomputedInfo);

            vmTraditionalEntry.Model!.Name = entryName;
            vmTraditionalEntry.Model.TOfficialTournamentToGameTypeKey = TournamentToTraditionalGameTypeKey;
            vmTraditionalEntry.Model.TGroupToTournamentKey = groupToTournamentKey;
            vmTraditionalEntry.Model.TIdentityUserId = userId;
            vmTraditionalEntry.Model.CreatedBy = createdByUsername;
            vmTraditionalEntry.Model.AllowAdminOverride = true;
            vmTraditionalEntry.Model.GameList.AddRange(PickForMe());

            await vmTraditionalEntry.SaveAsync();
            if (vmTraditionalEntry.Exception != null)
            {
                var failName = GetUserDisplayName(userId);
                Logger.LogError("[OfficialGroup] Traditional entry FAILED. Name: {EntryName}, User: {UserName} ({UserId}), GttKey: {GttKey}. Reason: {Error}",
                    entryName, failName, userId, groupToTournamentKey, vmTraditionalEntry.ViewModelErrorText);
                _numberOfOfficialGroupEntriesNotCreated++;
            }
            else
            {
                _numberOfOfficialGroupEntriesCreated++;
                var userName = GetUserDisplayName(userId);
                Logger.LogInformation("[OfficialGroup] Traditional entry created. Name: {EntryName}, User: {UserName} ({UserId})",
                    entryName, userName, userId);
            }
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "[OfficialGroup] Error creating Traditional entry for user {UserId}.", userId);
            _numberOfOfficialGroupEntriesNotCreated++;
        }

        _progressValueOfficialGroup += _progressStepOfficialGroup;
    }

    #endregion
}
