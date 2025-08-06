using Ignyte.MOTB.RazorComponents.TournamentBracket.BracketData.BracketDto;
using Ignyte.MOTB.RazorComponents.TournamentBracketTwo.Components;
using Ignyte.MOTB.RazorComponents.TournamentBracketTwo.DTO;
using Ignyte.MOTB.RazorComponents.TournamentBracketTwo.EventArguments;
using Ignyte.MOTB.RazorComponents.TournamentBracketTwo.Models;

using System.Linq;

using Telerik.Blazor.Components;

namespace Ignyte.MOTB.RazorComponents.TournamentBracketTwo.Services;

public partial class TournamentStateService
{
    public string SearchValue
    {
        get => _searchValue;
        set
        {
            _searchValue = value;
            NotifyOnAllDataStateChanged();
        }
    }

    public BracketData? CurrentBracketData { get; set; }

    public List<string> DropSources { get; set; } = [];

    // The shared data
    private readonly Dictionary<string, List<Team>> _teamDataBySlot = new();
    private Dictionary<Guid, Team> _teamDataByKey = new();

    private readonly Dictionary<(int RoundNumber, int GameNumber), GameTwo> _gameData = new();
    private readonly Dictionary<(int RoundNumber, int GameNumber), BracketGameScoresWinners> _mobileGameReferences = new();
    private readonly Dictionary<(int RoundNumber, int GameNumber), BracketGameWinners> _mobileCustomerGameReferences = new();
    private readonly Dictionary<(int RoundNumber, int GameNumber), BracketGameScoresWinners> _desktopGameReferences = new();
    private readonly Dictionary<(int RoundNumber, int GameNumber), BracketGameWinners> _desktopCustomerGameReferences = new();

    // Team slot data for each team slot SlotId => (IsTopTeam, BracketKey, RoundNumber, GameNumber) => 
    private readonly Dictionary<string, TeamSlotData> _teamSlotData = new();
    private readonly Dictionary<string, BracketTeamScoresWinners> _mobileTeamReferences = new();
    private readonly Dictionary<string, BracketTeamWinners> _mobileCustomerTeamReferences = new();
    private readonly Dictionary<string, BracketTeamScoresWinners> _desktopTeamReferences = new();
    private readonly Dictionary<string, BracketTeamWinners> _desktopCustomerTeamReferences = new();

    // Inverse mapping for team slots to game data (RoundNumber, GameNumber) => SlotId
    private readonly Dictionary<(int RoundNumber, int GameNumber), TeamSlotInGameData> _inverseTeamSlotData = new();

    private string _searchValue = string.Empty;

    // Consumers subscribe so they can call Rebind()

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public List<GameBracketData> GetBracketData()
    {
        var returnList = new List<GameBracketData>();

        var grouped = DropSources
            .Where(slot => slot != "teamListSelect" && _teamSlotData.ContainsKey(slot))
            .Select(slot => new
            {
                IsTopTeam = _teamSlotData[slot].IsTopTeam,
                VirtualGameNumber = _teamSlotData[slot].VirtualGameNumber,
                RoundNumber = _teamSlotData[slot].RoundNumber,
                GameTeam = _teamDataBySlot[slot].FirstOrDefault()
            })
            .GroupBy(x => new { x.VirtualGameNumber, x.RoundNumber });


        foreach (var group in grouped)
        {
            var key = group.Key;
            var topTeam = group.FirstOrDefault(x => x.IsTopTeam)?.GameTeam;
            var bottomTeam = group.FirstOrDefault(x => !x.IsTopTeam)?.GameTeam;

            returnList.Add(new GameBracketData(
                key.VirtualGameNumber,
                key.RoundNumber,
                topTeam,
                bottomTeam
            ));
        }

        // (opciono) sortiraj po rundi i game broju
        returnList = returnList
            .OrderBy(g => g.RoundNumber)
            .ThenBy(g => g.VirtualGameNumber)
            .ToList();

        return returnList;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public List<Game> GetBracketData(BracketData? currentBracketData)
    {
        if (currentBracketData == null)
        {
            return [];
        }

        List<Game> returnGameList = [];
        var tempGameList = currentBracketData.Games.ToList();
        currentBracketData.Games.Clear();

        var grouped = DropSources
            .Where(slot => slot != "teamListSelect")
            .Select(slot => new
            {
                IsTopTeam = _teamSlotData[slot].IsTopTeam,
                VirtualGameNumber = _teamSlotData[slot].VirtualGameNumber,
                RoundNumber = _teamSlotData[slot].RoundNumber,
                GameData = _gameData[(_teamSlotData[slot].RoundNumber, _teamSlotData[slot].VirtualGameNumber)],
                GameTeam = _teamDataBySlot[slot].FirstOrDefault()
            })
            .GroupBy(x => new { x.VirtualGameNumber, x.RoundNumber })
            .ToList();

        foreach (var group in grouped)
        {
            var key = group.Key;
            var topTeam = group.FirstOrDefault(x => x.IsTopTeam)?.GameTeam;
            var bottomTeam = group.FirstOrDefault(x => !x.IsTopTeam)?.GameTeam;
            var gameData = group.FirstOrDefault()?.GameData;

            var existingGame = tempGameList?.FirstOrDefault(game =>
                game.GameNumber == key.VirtualGameNumber &&
                game.RoundNumber == key.RoundNumber);

            if (existingGame != null)
            {
                returnGameList.Add(new Game
                {
                    Key = existingGame.Key,
                    RoundNumber = key.RoundNumber,
                    GameNumber = key.VirtualGameNumber,
                    Team1TTeamKey = topTeam?.Key,
                    Team2TTeamKey = bottomTeam?.Key,
                    Team1PreviousTGameKey = existingGame.Team1PreviousTGameKey,
                    Team2PreviousTGameKey = existingGame.Team2PreviousTGameKey,
                    WinnerTTeamKey = gameData?.WinnerTTeamKey,
                    Team1Score = gameData?.Team1Score,
                    Team2Score = gameData?.Team2Score,
                    DateTimeStart = gameData?.DateTimeStart ?? DateTime.MinValue,
                });
            }
            else
            {
                returnGameList.Add(new Game
                {
                    RoundNumber = key.RoundNumber,
                    GameNumber = key.VirtualGameNumber,
                    Team1TTeamKey = topTeam?.Key,
                    Team2TTeamKey = bottomTeam?.Key,
                    DateTimeStart = gameData?.DateTimeStart ?? DateTime.MinValue,
                });
            }
        }

        return returnGameList;
    }


    /// <summary>
    /// 
    /// </summary>
    /// <param name="args"></param>
    /// <param name="sourceId"></param>
    public void HandleDropList(ListBoxDropEventArgs<Team> args, string sourceId)
    {
        var destinationId = args.DestinationListBoxId;
        var destinationIdx = args.DestinationIndex ?? 0;

        var sourceData = _teamDataBySlot[sourceId];
        var destinationData = _teamDataBySlot[destinationId];

        if (args.DestinationListBoxId == "teamListSelect")
        {
            if (destinationId == sourceId)
            {
                ReorderItems(args.Items, sourceData, destinationIdx);
            }
            else
            {
                MoveItems(args.Items, sourceData, destinationData, destinationIdx);
            }

            NotifyOnAllDataStateChanged();
        }
        else
        {
            if (destinationId != sourceId)
            {
                MoveItemsForGame(args.Items, sourceData, destinationData, destinationIdx);
            }

            var destinationTeamSlotData = GetTeamSlotData(args.DestinationListBoxId);
            if (destinationTeamSlotData != null)
            {
                NotifyOnDataChanged(
                    new DataChangedEventArgs(
                        args.DestinationListBoxId,
                        destinationTeamSlotData.RoundNumber,
                        destinationTeamSlotData.VirtualGameNumber,
                        sourceId,
                        -1,
                        -1
                    )
                );
            }
            else
            {
                NotifyOnAllDataStateChanged();
            }
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="args"></param>
    /// <param name="destinationRoundNumber"></param>
    /// <param name="sourceId"></param>
    /// <param name="destinationVirtualGameNumber"></param>
    /// <param name="sourceVirtualGameNumber"></param>
    /// <param name="sourceRoundNumber"></param>
    public void HandleDropTeam(ListBoxDropEventArgs<Team> args,
        int destinationRoundNumber,
        int destinationVirtualGameNumber,
        string sourceId,
        int sourceRoundNumber,
        int sourceVirtualGameNumber)
    {
        var destinationId = args.DestinationListBoxId;
        var destinationIdx = args.DestinationIndex ?? 0;

        var sourceData = _teamDataBySlot[sourceId];
        var destinationData = _teamDataBySlot[destinationId];

        if (args.DestinationListBoxId == "teamListSelect")
        {
            if (destinationId == sourceId)
            {
                ReorderItems(args.Items, sourceData, destinationIdx);
            }
            else
            {
                MoveItems(args.Items, sourceData, destinationData, destinationIdx);
            }
        }
        else
        {
            if (destinationId != sourceId)
            {
                MoveItemsForGame(args.Items, sourceData, destinationData, destinationIdx);
            }
        }

        NotifyOnDataChanged(new DataChangedEventArgs(args.DestinationListBoxId, destinationRoundNumber,
            destinationVirtualGameNumber, sourceId, sourceRoundNumber, sourceVirtualGameNumber));
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="items"></param>
    /// <param name="collection"></param>
    /// <param name="destinationIndex"></param>
    private static void ReorderItems(
        List<Team> items, List<Team> collection, int destinationIndex)
    {
        collection.RemoveAll(items.Contains);
        if (destinationIndex >= 0)
        {
            collection.InsertRange(destinationIndex, items);
        }
        else
        {
            collection.AddRange(items);
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="items"></param>
    /// <param name="source"></param>
    /// <param name="dest"></param>
    /// <param name="destinationIndex"></param>
    private static void MoveItems(
        List<Team> items,
        List<Team> source,
        List<Team> dest,
        int destinationIndex)
    {
        source.RemoveAll(x => items.Any(y => y.Key == x.Key));

        foreach (var item in items)
            if (destinationIndex >= 0)
            {
                dest.Insert(destinationIndex++, item);
            }
            else
            {
                dest.Add(item);
            }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="items"></param>
    /// <param name="source"></param>
    /// <param name="dest"></param>
    /// <param name="destinationIndex"></param>
    private static void MoveItemsForGame(
        List<Team> items,
        List<Team> source,
        List<Team> dest,
        int destinationIndex)
    {
        try
        {
            source.RemoveAll(x => items.Any(y => y.Key == x.Key));
            var transferList = dest.ToArray();
            dest.Clear();

            foreach (var item in items)
                if (destinationIndex >= 0)
                {
                    dest.Insert(destinationIndex++, item);
                }
                else
                {
                    dest.Add(item);
                }

            source.AddRange(transferList);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
        }
    }

    /// <summary>
    /// Loads the tournament data into the service for further processing.
    /// </summary>
    /// <param name="data">
    /// An instance of <see cref="BracketData"/> containing the tournament bracket details, 
    /// including games, teams, and bracket metadata.
    /// </param>
    /// <param name="bracketSize">
    /// The size of the tournament bracket, typically representing the number of teams or slots.
    /// </param>
    public void LoadData(BracketData data, int bracketSize)
    {
        var operationalBracketData = new BracketData
        {
            BracketKey = data.BracketKey,
            BracketType = data.BracketType,
            Games = data.Games.ToArray().ToList(),
            Teams = data.Teams.ToArray().ToList()
        };

        operationalBracketData?.RemoveTeamsInGames();

        if (operationalBracketData != null)
        {
            LoadDataBase(operationalBracketData, bracketSize);
        }
    }

    /// <summary>
    /// Resets and loads the tournament data with the specified bracket size.
    /// </summary>
    /// <param name="data">
    /// An instance of <see cref="BracketData"/> containing the tournament bracket details, 
    /// including games, teams, and bracket metadata.
    /// </param>
    /// <param name="bracketSize">
    /// The size of the tournament bracket, typically representing the number of teams or slots.
    /// </param>
    public void LoadDataReset(BracketData data, int bracketSize)
    {
        LoadDataBase(data, bracketSize);
    }


    public void LoadDataScoresWinners(BracketData data, int bracketSize)
    {
        LoadDataBase(data, bracketSize);
    }


    /// <summary>
    /// Initializes the tournament data structure with the provided bracket data and size.
    /// </summary>
    /// <param name="data">
    /// An instance of <see cref="BracketData"/> containing the tournament bracket details, 
    /// including games, teams, and bracket metadata.
    /// </param>
    /// <param name="bracketSize">
    /// The size of the tournament bracket, typically representing the number of teams or slots.
    /// </param>
    /// <remarks>
    /// This method clears any existing team data and drop sources, then populates them based on the 
    /// provided bracket data and calculated tournament structure.
    /// </remarks>
    private void LoadDataBase(BracketData data, int bracketSize)
    {
        DropSources.Clear();
        _teamDataBySlot.Clear();
        _gameData.Clear();
        _inverseTeamSlotData.Clear();

        _teamDataBySlot["teamListSelect"] = data?.Teams ?? [];
        DropSources.Add("teamListSelect");

        var numberOfRounds = (int)Math.Ceiling(Math.Log2(bracketSize));
        var maximumNumberOfGames = (int)Math.Pow(2, numberOfRounds) - 1;
        var maximumNumberOfTeamSlots = maximumNumberOfGames * 2;

        for (var i = 0; i < maximumNumberOfTeamSlots; i++)
        {
            _teamDataBySlot.Add($"slot{i.ToString()}", []);
            DropSources.Add($"slot{i.ToString()}");
        }

        if (data != null)
        {
            _teamDataByKey = data.Teams.ToDictionary(t => t.Key, t => t);
            foreach (var game in data.Games)
            {
                _inverseTeamSlotData[(game.RoundNumber, game.GameNumber)] = new TeamSlotInGameData(null, null);
                var newGameTwo = game.ToGameTwo(_teamDataByKey, game.GameNumber, true);
                _gameData[(game.RoundNumber, game.GameNumber)] = newGameTwo;
            }
        }
    }


    /// <summary>
    /// Populates the bracket data with the provided <see cref="BracketData"/>.
    /// </summary>
    /// <param name="bracketData">
    /// The bracket data to populate, containing teams and games information.
    /// </param>
    /// <remarks>
    /// This method updates the internal state of the bracket by mapping the provided
    /// games and teams data to their respective slots and components. It ensures
    /// that the relevant UI components are updated accordingly.
    /// </remarks>
    public async Task PopulateBracketData(BracketData? bracketData)
    {
        if (bracketData != null)
        {
            ClearGameData();
            ClearTeamDataBySlot();
            
            var teams = bracketData.Teams.ToDictionary(t => t.Key, t => t);
            foreach (var game in bracketData.Games)
            {
                var gameToUpdate = GetGameData(game.RoundNumber, game.GameNumber);
                var teamSlotInGameData = GetInverseTeamSlotData(game.RoundNumber, game.GameNumber);
                if (gameToUpdate != null && teamSlotInGameData != null)
                {
                    AddGameData(game.RoundNumber, game.GameNumber,
                        game.ToGameTwo(teams, game.GameNumber, false),
                        gameToUpdate.IsGameForFirstParentTeam);
                    
                    UpdateBracketObjectGameData(game.RoundNumber, game.GameNumber);

                    
                    await UpdateDesktopGameReference(game.RoundNumber, game.GameNumber);
                    await UpdateMobileGameReference(game.RoundNumber, game.GameNumber);

                    if (teamSlotInGameData.TopTeamSlot != null)
                    {
                        var teamDataListByKey = GetTeamDataListByKey(game.Team1TTeamKey);
                        AddTeamDataBySlot(teamSlotInGameData.TopTeamSlot,  teamDataListByKey);

                        await UpdateMobileTeamReference(teamSlotInGameData.TopTeamSlot);
                        await UpdateDesktopTeamReference(teamSlotInGameData.TopTeamSlot);
                    }

                    if (teamSlotInGameData.BottomTeamSlot != null)
                    {
                        var teamDataListByKey = GetTeamDataListByKey(game.Team2TTeamKey);
                        AddTeamDataBySlot(teamSlotInGameData.BottomTeamSlot, teamDataListByKey);

                        await UpdateMobileTeamReference(teamSlotInGameData.BottomTeamSlot);
                        await UpdateDesktopTeamReference(teamSlotInGameData.BottomTeamSlot);
                    }
                }
            }
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="roundNumber"></param>
    /// <param name="gameNumber"></param>
    public void UpdateBracketObjectGameData(int roundNumber, int gameNumber)
    {
        var gameData = GetGameData(roundNumber, gameNumber);

        if (gameData == null) return;

        var gameToUpdate = CurrentBracketData?.Games.FirstOrDefault(game =>
            game.GameNumber == gameNumber && game.RoundNumber == roundNumber);

        if (gameToUpdate == null) return;

        gameToUpdate.Team1Score = gameData.Team1Score;
        gameToUpdate.Team2Score = gameData.Team2Score;
        gameToUpdate.Team1TTeamKey = gameData.Team1TTeamKey;
        gameToUpdate.Team2TTeamKey = gameData.Team2TTeamKey;
        gameToUpdate.WinnerTTeamKey = gameData.WinnerTTeamKey;
        gameToUpdate.DateTimeStart = gameData.DateTimeStart;
    }
}