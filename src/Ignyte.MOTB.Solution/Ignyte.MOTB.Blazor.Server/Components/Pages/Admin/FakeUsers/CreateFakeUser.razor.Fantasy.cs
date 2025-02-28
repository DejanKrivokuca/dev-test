using System.Diagnostics;
using Ignyte.MOTB.BusinessLayer.TournamentToTeams;
using Ignyte.MOTB.DataAccess.FantasyDraftedTeams;

namespace Ignyte.MOTB.Blazor.Server.Components.Pages.Admin.FakeUsers;

public partial class CreateFakeUser
{
    #region Fantasy entry

    /// <summary>
    /// 
    /// </summary>
    /// <param name="groups"></param>
    /// <returns></returns>
    private async Task CreateFantasyEntriesAsync(List<GroupTournamentWithUsers> groups)
    {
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
                                Logger.LogError("The vmFantasyEntry did not initialize within the expected time frame.");
                                shouldContinueInFor = true;
                                stopwatchModel.Stop();
                                break;
                            }
                            await Task.Delay(50); // short wait before the next check
                        }

                        if (shouldContinueInFor)
                        {
                            _numberOfFantasyEntriesNotCreated++;
                            continue;
                        }


                        vmFantasyEntry.Model!.Name = $"FE{Guid.NewGuid().ToString().Substring(0, 8)}";
                        vmFantasyEntry.Model.TOfficialTournamentToGameTypeKey = TournamentToFantasyGameTypeKey;
                        vmFantasyEntry.Model.TGroupToTournamentKey = elementGroup.GroupToTournamentKey;
                        vmFantasyEntry.Model.TIdentityUserId = elementUserId;
                        vmFantasyEntry.Model.CreatedBy = await GetUserName();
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
    ///
    /// </summary>
    /// <param name="fantasySalaryCup"></param>
    /// <param name="canAddMore"></param>
    /// <param name="remaining"></param>
    /// <param name="rand"></param>
    /// <param name="total"></param>
    /// <param name="selected"></param>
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