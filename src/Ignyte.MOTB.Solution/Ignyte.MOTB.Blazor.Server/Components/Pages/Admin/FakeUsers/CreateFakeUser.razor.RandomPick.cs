using System;
using System.Diagnostics;
using System.Threading.Tasks;
using Ignyte.MOTB.Blazor.Server.Services;
using Ignyte.MOTB.BusinessLayer.TournamentToTeams;
using Ignyte.MOTB.RazorComponents.SharedClasses;

namespace Ignyte.MOTB.Blazor.Server.Components.Pages.Admin.FakeUsers;

public partial class CreateFakeUser
{
    #region RandomPick entry

    /// <summary>
    /// Creates a single RandomPick entry for a fake user.
    /// Randomly selects a team from TournamentToTeams (or uses preSelectedTeam) and generates an entry name.
    /// </summary>
    /// <param name="userId">The fake user's identity ID.</param>
    /// <param name="groupToTournamentKey">The GroupToTournament key for the Official Group's RandomPick game type.</param>
    /// <param name="officialTournamentToGameTypeKey">The TOfficialTournamentToGameType key for RandomPick.</param>
    /// <param name="createdByUsername">The admin username creating the entry.</param>
    /// <param name="rnd">Random instance for team selection.</param>
    /// <param name="precomputedInfo">Precomputed entry name from batch API call (null triggers individual call).</param>
    /// <param name="preSelectedTeam">Pre-selected team from batch phase (null triggers random selection).</param>
    private async Task CreateRandomPickEntryAsync(
        Guid userId,
        Guid groupToTournamentKey,
        Guid officialTournamentToGameTypeKey,
        string createdByUsername,
        Random rnd,
        EntryInfoResult? precomputedInfo = null,
        TournamentToTeam? preSelectedTeam = null)
    {
        try
        {
            if (TournamentToTeams.Count == 0)
            {
                Logger.LogWarning("[RandomPick] No teams available for RandomPick entry for user {UserId}.", userId);
                _numberOfOfficialGroupEntriesNotCreated++;
                _progressValueOfficialGroup += _progressStepOfficialGroup;
                return;
            }

            await vmRandomPickEntry.RefreshAsync(() => randomPickEntryPortal.CreateAsync());

            var timeout = TimeSpan.FromSeconds(10);
            var sw = Stopwatch.StartNew();
            while (vmRandomPickEntry.Model == null)
            {
                if (sw.Elapsed > timeout)
                {
                    Logger.LogError("[RandomPick] RandomPick entry model did not initialize for user {UserId}.", userId);
                    _numberOfOfficialGroupEntriesNotCreated++;
                    _progressValueOfficialGroup += _progressStepOfficialGroup;
                    return;
                }
                await Task.Delay(50);
            }

            // Use pre-selected team from batch phase, or randomly select one
            var selectedTeam = preSelectedTeam ?? TournamentToTeams[rnd.Next(TournamentToTeams.Count)];

            var fallbackName = GetNextFallbackEntryName(userId);
            var entryName = await ResolveEntryNameAsync(
                Constants.Entry.Name.RandomPickNoSpace,
                userId,
                DataAccess.SharedConstants.EntityConstants.SystemGroups.SystemGroup,
                selectedTeam.TeamName != null ? [selectedTeam.TeamName] : [],
                fallbackName,
                _usedRandomPickEntryNames,
                precomputedInfo);

            vmRandomPickEntry.Model!.TIdentityUserId = userId;
            vmRandomPickEntry.Model.TGroupToTournamentKey = groupToTournamentKey;
            vmRandomPickEntry.Model.TOfficialTournamentToGameTypeKey = officialTournamentToGameTypeKey;
            vmRandomPickEntry.Model.TTeamKey = selectedTeam.TTeamKey;
            vmRandomPickEntry.Model.Name = entryName;
            vmRandomPickEntry.Model.AllowAdminOverride = true;
            vmRandomPickEntry.Model.CreatedBy = createdByUsername;

            await vmRandomPickEntry.SaveAsync();
            if (vmRandomPickEntry.Exception != null)
            {
                var failName = GetUserDisplayName(userId);
                Logger.LogError("[RandomPick] Entry FAILED. Name: {EntryName}, User: {UserName} ({UserId}), Team: {TeamName}, GttKey: {GttKey}. Reason: {Error}",
                    entryName, failName, userId, selectedTeam.TeamName, groupToTournamentKey, vmRandomPickEntry.ViewModelErrorText);
                _numberOfOfficialGroupEntriesNotCreated++;
            }
            else
            {
                _numberOfOfficialGroupEntriesCreated++;
                var userName = GetUserDisplayName(userId);
                Logger.LogInformation("[RandomPick] Entry created. Name: {EntryName}, User: {UserName} ({UserId}), Team: {TeamName}",
                    entryName, userName, userId, selectedTeam.TeamName);
            }
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "[RandomPick] Error creating RandomPick entry for user {UserId}.", userId);
            _numberOfOfficialGroupEntriesNotCreated++;
        }

        _progressValueOfficialGroup += _progressStepOfficialGroup;
    }

    #endregion
}
