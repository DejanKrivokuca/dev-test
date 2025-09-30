using System.Diagnostics;
using Ignyte.MOTB.BusinessLayer.Games;

namespace Ignyte.MOTB.Blazor.Server.Components.Pages.Admin.FakeUsers;

public partial class CreateFakeUser
{
    #region Traditional entry

    /// <summary>
    /// Asynchronously creates traditional entries for the specified groups of tournaments and users.
    /// </summary>
    /// <param name="groups">
    /// A list of <see cref="GroupTournamentWithUsers"/> objects representing the groups of tournaments and users 
    /// for which traditional entries are to be created.
    /// </param>
    /// <returns>
    /// A <see cref="Task"/> that represents the asynchronous operation.
    /// </returns>
    /// <remarks>
    /// This method processes the provided groups to generate traditional entries, ensuring that the tournament
    /// has a valid traditional game type mapping. It calculates the total number of entries and groups, updates
    /// progress, and handles exceptions during entry creation.
    /// </remarks>
    /// <exception cref="InvalidOperationException">
    /// Thrown if the tournament lacks a traditional game type mapping or if no games are found to create traditional entries.
    /// </exception>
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
            if (elementGroup.IsFantasy is true) continue;

            _totalNumberOfTraditionalEntries += elementGroup.GroupSize * elementGroup.MaxNumberOfEntriesPerUser;
            _totalNumberOfTraditionalGroups++;
        }

        if (_totalNumberOfTraditionalEntries <= 0)
        {
            Logger.LogError("No traditional entries to create.");
            Logger.LogError("No traditional entries to create.");
            return;
        }

        var stopwatch = new Stopwatch();
        stopwatch.Start();

        _progressStepTraditionalEntry = MaxValue / _totalNumberOfTraditionalEntries;
        _progressValueTraditionalEntry = 0;

            foreach (var elementGroup in groups)
            {
                if (elementGroup.IsFantasy is true) continue;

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

                        try
                        {
                            await vmTraditionalEntry.RefreshAsync(() => traditionalEntryPortal.CreateAsync());

                        bool shouldContinueInFor = false;
                        var timeout = TimeSpan.FromSeconds(10);
                        var stopwatchModel = Stopwatch.StartNew();
                        while (vmTraditionalEntry.Model == null)
                        {
                            if (stopwatchModel.Elapsed > timeout)
                            {
                                Logger.LogError("The vmTraditionalEntry did not initialize within the expected time frame.");
                                stopwatchModel.Stop();
                                shouldContinueInFor = true;
                                break;
                            }

                            await Task.Delay(50); // short wait before the next check
                        }

                        if (shouldContinueInFor)
                        {
                            ReleaseEntryReservation(elementUserId, TournamentToTraditionalGameTypeKey);
                            _numberOfTraditionalEntriesNotCreated++;
                            continue;
                        }

                        if (_tournamentGames != null)
                        {
                            var preparedGameList = BrockerConnectionWithOldBracketAndGames(_tournamentGames);
                            _tournamentGames?.Clear();
                            _tournamentGames?.AddRange(preparedGameList);
                        }

                        vmTraditionalEntry.Model!.Name = $"TE{Guid.NewGuid().ToString().Substring(0, 8)}";
                        vmTraditionalEntry.Model.TOfficialTournamentToGameTypeKey = TournamentToTraditionalGameTypeKey;
                        vmTraditionalEntry.Model.TGroupToTournamentKey = elementGroup.GroupToTournamentKey;
                        vmTraditionalEntry.Model.TIdentityUserId = elementUserId;
                        vmTraditionalEntry.Model.CreatedBy = await GetUserName();
                        vmTraditionalEntry.Model.AllowAdminOverride = true;
                        vmTraditionalEntry.Model.GameList.AddRange(PickForMe());

                        await vmTraditionalEntry.SaveAsync();
                        if (vmTraditionalEntry.Exception != null)
                        {
                            Logger.LogError(
                                "Traditional entry not created for GroupID: {GroupId}, index: {TraditionalGroupCount} with entryCounter: {EntryCounter}. Reason: {ModelError}",
                                elementGroup.GroupKey, groupCounter, entryCounter,
                                vmTraditionalEntry.ViewModelErrorText);
                            _numberOfTraditionalEntriesNotCreated++;
                            ReleaseEntryReservation(elementUserId, TournamentToTraditionalGameTypeKey);
                        }
                        else
                        {
                            _numberOfTraditionalEntriesCreated++;
                        }

                        _progressValueTraditionalEntry += _progressStepTraditionalEntry;
                        TimeSpentToCreateTraditionalEntries = stopwatch.Elapsed;
                        await InvokeAsync(StateHasChanged);
                    }
                    catch (Exception ex)
                    {
                        ReleaseEntryReservation(elementUserId, TournamentToTraditionalGameTypeKey);
                        Logger.LogError(ex, "Error adding TraditionalEntry");
                    }
                }
            }

            _numberOfTraditionalGroupsProcessed++;
            await InvokeAsync(StateHasChanged);
        }

        TimeSpentToCreateTraditionalEntries = stopwatch.Elapsed;
        await InvokeAsync(StateHasChanged);

        stopwatch.Stop();
    }

    /// <summary>
    /// Breaks the connection between the master bracket and the provided games, 
    /// and generates new unique identifiers for the games and their related keys.
    /// </summary>
    /// <param name="games">The list of games whose connections and keys need to be updated.</param>
    /// <returns>A collection of games with updated keys and disconnected from the master bracket.</returns>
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
        var currentGames = (_tournamentGames ?? new List<Game>()).OrderBy(game => game.RoundNumber).ToList();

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
