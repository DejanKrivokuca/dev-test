using System.Diagnostics;
using Ignyte.MOTB.BusinessLayer.TournamentToTeams;
using Ignyte.MOTB.DataAccess.FantasyDraftedTeams;

namespace Ignyte.MOTB.Blazor.Server.Components.Pages.Admin.FakeUsers;

public partial class CreateFakeUser
{
    #region Fantasy entry

    /// <summary>
    /// Asynchronously creates fantasy entries for the specified groups of users.
    /// </summary>
    /// <param name="groups">
    /// A list of <see cref="GroupTournamentWithUsers"/> representing the groups of users 
    /// for which fantasy entries need to be created.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> representing the asynchronous operation.
    /// </returns>
    /// <remarks>
    /// This method processes each group to calculate the total number of fantasy entries 
    /// and groups. It then iterates through the groups and users to create the fantasy entries.
    /// Progress is updated throughout the process, and the total time spent is recorded.
    /// </remarks>
    /// <exception cref="Exception">
    /// An exception may be thrown during the creation of fantasy entries if an error occurs.
    /// </exception>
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
            if (elementGroup.IsFantasy is false) continue;

            _totalNumberOfFantasyEntries += elementGroup.GroupSize * elementGroup.MaxNumberOfEntriesPerUser;
            _totalNumberOfFantasyGroups++;
        }

        if (_totalNumberOfFantasyEntries <= 0)
        {
            Logger.LogError("No fantasy entries to create.");
            return;
        }

        var stopwatch = new Stopwatch();
        stopwatch.Start();

        _progressStepFantasyEntry = MaxValue / _totalNumberOfFantasyEntries;
        _progressValueFantasyEntry = 0;


        foreach (var elementGroup in groups)
        {
            if (elementGroup.IsFantasy is false) continue;

            groupCounter++;

            await InvokeAsync(StateHasChanged);

            foreach (var elementUserId in elementGroup.UserIds)
            {
                for (int i = 0; i < elementGroup.MaxNumberOfEntriesPerUser; i++)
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
                        var listOfTeams = AddRandomElementsUpToBudget(TournamentToTeams, _selectedTeams,
                            _fantasyTournamentSalaryCap);

                        await vmFantasyEntry.RefreshAsync(() => fantasyEntryPortal.CreateAsync());

                        bool shouldContinueInFor = false;
                        var timeout = TimeSpan.FromSeconds(10);
                        var stopwatchModel = Stopwatch.StartNew();
                        while (vmFantasyEntry.Model == null)
                        {
                            if (stopwatchModel.Elapsed > timeout)
                            {
                                Logger.LogError(
                                    "The vmFantasyEntry did not initialize within the expected time frame.");
                                shouldContinueInFor = true;
                                stopwatchModel.Stop();
                                break;
                            }

                            await Task.Delay(50); // short wait before the next check
                        }

                        if (shouldContinueInFor)
                        {
                            ReleaseEntryReservation(elementUserId, TournamentToFantasyGameTypeKey);
                            _numberOfFantasyEntriesNotCreated++;
                            continue;
                        }


                        vmFantasyEntry.Model!.Name = $"FE{Guid.NewGuid().ToString().Substring(0, 8)}";
                        vmFantasyEntry.Model.TOfficialTournamentToGameTypeKey = TournamentToFantasyGameTypeKey;
                        vmFantasyEntry.Model.TGroupToTournamentKey = elementGroup.GroupToTournamentKey;
                        vmFantasyEntry.Model.TIdentityUserId = elementUserId;
                        vmFantasyEntry.Model.CreatedBy = await GetUserName();
                        vmFantasyEntry.Model.AllowAdminOverride = true;
                        foreach (var team in listOfTeams)
                        {
                            var dtoElement = new FantasyDraftedTeamDTO()
                            {
                                TeamKey = team.TTeamKey,
                                CreatedBy = await GetUserName()
                            };
                            vmFantasyEntry.Model.FantasyDraftedTeamList.Add(
                                fantasyDraftedTeamChildPortal.CreateChild(dtoElement));
                        }

                        await vmFantasyEntry.SaveAsync();
                        if (vmFantasyEntry.Exception != null)
                        {
                            Logger.LogError(
                                "Fantasy entry not created for GroupID: {GroupId}, index: {FantasyGroupCount} with entryCounter: {EntryCounter}. Reason: {ModelError}",
                                elementGroup.GroupKey, groupCounter, entryCounter, vmFantasyEntry.ViewModelErrorText);
                            _numberOfFantasyEntriesNotCreated++;
                            ReleaseEntryReservation(elementUserId, TournamentToFantasyGameTypeKey);
                        }
                        else
                        {
                            _numberOfFantasyEntriesCreated++;
                        }

                        _progressValueFantasyEntry += _progressStepFantasyEntry;
                        TimeSpentToCreateFantasyEntries = stopwatch.Elapsed;
                        await InvokeAsync(StateHasChanged);
                    }
                    catch (Exception ex)
                    {
                        ReleaseEntryReservation(elementUserId, TournamentToFantasyGameTypeKey);
                        Logger.LogError(ex, "Error adding FantasyEntry");
                    }
                }
            }

            _numberOfFantasyGroupsProcessed++;
            await InvokeAsync(StateHasChanged);
        }

        TimeSpentToCreateFantasyEntries = stopwatch.Elapsed;
        await InvokeAsync(StateHasChanged);

        stopwatch.Stop();
    }

    /// <summary>
    /// Adds random elements to an existing list as long as the sum of their FantasyValue does not exceed FantasySalaryCup.
    /// </summary>
    /// <param name="allElements">The original list of all elements.</param>
    /// <param name="existingSelected">The existing list of selected elements.</param>
    /// <param name="fantasySalaryCup">The maximum allowed sum of FantasyValue.</param>
    /// <returns>The updated list of selected elements.</returns>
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

        Random rand = new Random();
        bool canAddMore = true;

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
