using Ignyte.MOTB.RazorComponents.TournamentBracket.BracketData.BracketDto;
using Telerik.Blazor.Components;
using Telerik.SvgIcons;

namespace Ignyte.MOTB.RazorComponents.TournamentBracketTwo.Services
{
    public class TournamentStateService
    {
        public string SearchValue
        {
            get => _searchValue;
            set
            {
                _searchValue = value;
                NotifyAllDataStateChanged();
            }
        }

        public List<string> DropSources { get; set; } = [];

        // The shared data
        private readonly Dictionary<string, List<Team>> _teamData = new();
        private readonly Dictionary<string, TeamSlotData> _teamSlotData = new();
        private string _searchValue = string.Empty;

        // Consumers subscribe so they can call Rebind()
        public event EventHandler<DataChangedEventArgs>? OnDataChanged;
        public event Action? OnAllDataChanged;
        public event Action? OnAllDataReset;

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public List<GameBracketData> GetBracketData()
        {
            var returnList = new List<GameBracketData>();

            var temporaryTeamList = DropSources
                .Where(slot => slot != "teamListSelect")
                .Select(slot => new
                {
                    IsTopTeam = _teamSlotData[slot].IsTopTeam,
                    VirtualGameNumber = _teamSlotData[slot].VirtualGameNumber,
                    RoundNumber = _teamSlotData[slot].RoundNumber,
                    GameTeam = _teamData[slot].FirstOrDefault()
                })
                .ToList();

            var grouped = temporaryTeamList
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
            if (currentBracketData == null) return [];

            List<Game> returnGameList = [];
            var lokaGameList = currentBracketData.Games.ToList();
            currentBracketData.Games.Clear();

            var temporaryTeamList = DropSources
                .Where(slot => slot != "teamListSelect")
                .Select(slot => new
                {
                    IsTopTeam = _teamSlotData[slot].IsTopTeam,
                    VirtualGameNumber = _teamSlotData[slot].VirtualGameNumber,
                    RoundNumber = _teamSlotData[slot].RoundNumber,
                    GameTeam = _teamData[slot].FirstOrDefault()
                })
                .ToList();

            var grouped = temporaryTeamList
                .GroupBy(x => new {x.VirtualGameNumber, x.RoundNumber });
            
            foreach (var group in grouped)
            {
                var key = group.Key;

                var topTeam = group.FirstOrDefault(x => x.IsTopTeam)?.GameTeam;
                var bottomTeam = group.FirstOrDefault(x => !x.IsTopTeam)?.GameTeam;

                var existingGame = lokaGameList?.FirstOrDefault(game =>
                    game.GameNumber == key.VirtualGameNumber &&
                    game.RoundNumber == key.RoundNumber);

                if (existingGame != null)
                {
                    returnGameList.Add(new Game()
                    {
                        Key = existingGame.Key,
                        RoundNumber = key.RoundNumber,
                        GameNumber = key.VirtualGameNumber,
                        Team1TTeamKey = topTeam?.Key,
                        Team2TTeamKey = bottomTeam?.Key,
                        Team1PreviousTGameKey = existingGame.Team1PreviousTGameKey,
                        Team2PreviousTGameKey = existingGame.Team2PreviousTGameKey,
                    });
                }
                else
                {
                    returnGameList.Add(new Game()
                    {
                        RoundNumber = key.RoundNumber,
                        GameNumber = key.VirtualGameNumber,
                        Team1TTeamKey = topTeam?.Key,
                        Team2TTeamKey = bottomTeam?.Key
                    });
                }

            }

            return returnGameList;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="slotId"></param>
        /// <returns></returns>
        public List<Team> GetTeamData(string slotId)
        {
            if (slotId == "teamListSelect")
            {
                return _teamData["teamListSelect"].OrderBy(team => team.Seed)
                    .Where(team => team.Name.Contains(SearchValue))
                    .ToList() ?? [];
            }

            return _teamData[slotId];
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="slotId"></param>
        /// <param name="teamList"></param>
        public void AddTeamData(string slotId, List<Team> teamList)
        {
            _teamData[slotId] = teamList;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public Dictionary<string, List<Team>> GetAllTeamData()
        {
            return _teamData;
        }

        /// <summary>
        /// 
        /// </summary>
        public void ClearTeamSlotData()
        {
            _teamSlotData.Clear();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="slotName"></param>
        /// <param name="isTopTeam"></param>
        /// <param name="bracketKey"></param>
        /// <param name="virtualGameNumber"></param>
        /// <param name="roundNumber"></param>
        public void AddTeamSlotData(string slotName, bool isTopTeam, Guid? bracketKey, int virtualGameNumber, int roundNumber)
        {
            _teamSlotData[slotName] = new TeamSlotData(isTopTeam, bracketKey, virtualGameNumber, roundNumber);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="slotName"></param>
        /// <returns></returns>
        public TeamSlotData? GetTeamSlotData(string slotName)
        {
            return _teamSlotData.TryGetValue(slotName, out var value) ? value : null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public Dictionary<string, TeamSlotData> GetAllTeamSlotData()
        {
            return _teamSlotData;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="args"></param>
        /// <param name="sourceId"></param>
        public void HandleDropList(ListBoxDropEventArgs<Team> args, string sourceId)
        {
            if (args.DestinationListBoxId == "teamListSelect")
            {
                var destinationId = args.DestinationListBoxId;
                var destinationIdx = args.DestinationIndex ?? 0;

                var sourceData = _teamData[sourceId];
                var destinationData = _teamData[destinationId];

                if (destinationId == sourceId)
                {
                    ReorderItems(args.Items, sourceData, destinationIdx);
                }
                else
                {
                    MoveItems(args.Items, sourceData, destinationData, destinationIdx);
                }

                NotifyAllDataStateChanged();
            }
            else
            {
                // Other drop targets
                var destinationId = args.DestinationListBoxId;
                var destinationIdx = -1;

                var sourceData = _teamData[sourceId];
                var destinationData = _teamData[destinationId];

                if (destinationId != sourceId)
                {
                    MoveItemsForGame(args.Items, sourceData, destinationData, destinationIdx);
                }

                var destinationTeamSlotData = GetTeamSlotData(args.DestinationListBoxId);
                if (destinationTeamSlotData != null)
                {
                    NotifyDataStateChanged(args.DestinationListBoxId, destinationTeamSlotData.VirtualGameNumber,
                        destinationTeamSlotData.RoundNumber, sourceId, -1, -1);
                }
                else
                {
                    NotifyAllDataStateChanged();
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
        public void HandleDropTeam(ListBoxDropEventArgs<Team> args, int destinationVirtualGameNumber,
            int destinationRoundNumber, string sourceId, int sourceVirtualGameNumber, int sourceRoundNumber)
        {
            if (args.DestinationListBoxId == "teamListSelect")
            {
                var destinationId = args.DestinationListBoxId;
                var destinationIdx = args.DestinationIndex ?? 0;

                var sourceData = _teamData[sourceId];
                var destinationData = _teamData[destinationId];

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
                // Other drop targets
                var destinationId = args.DestinationListBoxId;
                var destinationIdx = -1;

                var sourceData = _teamData[sourceId];
                var destinationData = _teamData[destinationId];

                if (destinationId != sourceId)
                {
                    MoveItemsForGame(args.Items, sourceData, destinationData, destinationIdx);
                }
            }

            NotifyDataStateChanged(args.DestinationListBoxId, destinationVirtualGameNumber, destinationRoundNumber,
                sourceId, sourceVirtualGameNumber, sourceRoundNumber);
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
            if (destinationIndex >= 0) collection.InsertRange(destinationIndex, items);
            else collection.AddRange(items);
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
            {
                if (destinationIndex >= 0) dest.Insert(destinationIndex++, item);
                else dest.Add(item);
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
                {
                    if (destinationIndex >= 0) dest.Insert(destinationIndex++, item);
                    else dest.Add(item);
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
            var operationalBracketData = new BracketData()
            {
                BracketKey = data.BracketKey,
                BracketType = data.BracketType,
                Games = data.Games.ToArray().ToList(),
                Teams = data.Teams.ToArray().ToList(),
            };

            operationalBracketData?.RemoveTeamsInGames();

            if (operationalBracketData != null) LoadDataBase(operationalBracketData, bracketSize);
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
            _teamData.Clear();
            
            _teamData["teamListSelect"] = data?.Teams ?? [];
            DropSources.Add("teamListSelect");

            var numberOfRounds = (int)Math.Ceiling(Math.Log2(bracketSize));
            var maximumNumberOfGames = (int)Math.Pow(2, numberOfRounds) - 1;
            var maximumNumberOfTeamSlots = maximumNumberOfGames * 2;

            for (var i = 0; i < maximumNumberOfTeamSlots; i++)
            {
                _teamData.Add($"slot{i.ToString()}", []);
                DropSources.Add($"slot{i.ToString()}");
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="destinationId"></param>
        /// <param name="destinationVirtualGameNumber"></param>
        /// <param name="destinationRoundNumber"></param>
        /// <param name="sourceId"></param>
        /// <param name="sourceVirtualGameNumber"></param>
        /// <param name="sourceRoundNumber"></param>
        private void NotifyDataStateChanged(string destinationId, int destinationVirtualGameNumber,
            int destinationRoundNumber, string sourceId, int sourceVirtualGameNumber, int sourceRoundNumber)
        {
            OnDataChanged?.Invoke(this,
                new DataChangedEventArgs(destinationId, destinationVirtualGameNumber, destinationRoundNumber, sourceId,
                    sourceVirtualGameNumber, sourceRoundNumber));
        }

        public void NotifyAllDataStateChanged() => OnAllDataChanged?.Invoke();
        public void NotifyAllDataStateReset() => OnAllDataReset?.Invoke();
    }
}