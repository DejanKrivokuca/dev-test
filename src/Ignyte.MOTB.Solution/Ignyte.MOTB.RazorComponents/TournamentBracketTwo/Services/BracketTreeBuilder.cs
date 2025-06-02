using Ignyte.MOTB.RazorComponents.SharedClasses;
using Ignyte.MOTB.RazorComponents.TournamentBracket.BracketData.BracketDto;
using Ignyte.MOTB.RazorComponents.TournamentBracketTwo.DTO;
using Ignyte.MOTB.RazorComponents.TournamentBracketTwo.Models;

namespace Ignyte.MOTB.RazorComponents.TournamentBracketTwo.Services
{
    public static class BracketTreeBuilder
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="bracketData"></param>
        /// <param name="totalTeams"></param>
        /// <returns></returns>
        public static List<RoundTwo> BuildFullBracketTree(BracketData bracketData, int totalTeams)
        {
            // rounds = ceil(log2(totalTeams)) to handle non-power-of-two brackets
            int totalRounds = (int)Math.Ceiling(Math.Log(totalTeams, 2));

            var teams = bracketData.Teams.ToDictionary(t => t.Key,
                t => new TeamTwo(t.Name, t.ShortName, t.Icon, t.Seed, t.ConferenceRecord, t.OverallRecord));

            var byRoundGame = bracketData.Games.ToDictionary(g => (g.RoundNumber, g.GameNumber), g => g);
            var byKey = bracketData.Games.ToDictionary(g => g.Key, g => g);

            // The root slot is always gameNumber=1 in the top round
            // Prefer a single expression to avoid nullable issues
            Game rootGame;
            if (byRoundGame.TryGetValue((totalRounds, 1), out var found))
                rootGame = found;
            else
                rootGame = new Game
                {
                    Key = Guid.NewGuid(),
                    RoundNumber = totalRounds,
                    GameNumber = 1,
                    DateTimeStart = DateTime.MinValue
                };
            var bracketTree = BuildNode(teams,rootGame.ToGameTwo(teams, rootGame.GameNumber, false), totalRounds,
                byRoundGame, byKey);
            
            return GetRounds(bracketTree, teams, totalRounds);
        }

        /// <summary>
        /// Gets the rounds from the bracket tree.
        /// </summary>
        /// <param name="bracketTree"></param>
        /// <param name="teams"></param>
        /// <param name="totalRounds"></param>
        /// <returns></returns>
        private static List<RoundTwo> GetRounds(BracketNode bracketTree, Dictionary<Guid, TeamTwo> teams, int totalRounds)
        {
            var gamesList = FlattenIterativeBFS(bracketTree);

            var grouped = gamesList
                .OrderBy(g => g.RoundNumber)
                .ThenBy(g => g.VirtualGameNumber)
                .GroupBy(g => g.RoundNumber)
                .OrderBy(grp => grp.Key)
                .ToList();

            var gamesInFirst = grouped.First().Count(); // works even with “bye” matches
            var finalRowSize = gamesInFirst * 2; // 16-team → 16; 12-team → 8

            var rounds = grouped.Select(grp =>
            {
                var roundNo = grp.Key;
                var gamesInRound = grp.Count(); // 1, 2, 4, 6 …

                var rowSize = roundNo == totalRounds
                    ? finalRowSize // final
                    : roundNo; // 1, 2, 3 …

                // --- ROUND NAME ------------------------------------------------------  
                var name = gamesInRound switch
                {
                    1 => Constants.RoundNames.Final,
                    2 => Constants.RoundNames.SemiFinals,
                    4 => Constants.RoundNames.QuarterFinals,
                    _ => Constants.RoundNames.GetRoundName(gamesInRound * 2) // or "Round of {gamesInRound*2}"
                };

                return new RoundTwo(
                    RoundNumber: roundNo,
                    Name: name,
                    RowSize: rowSize,
                    Games: grp.ToList()
                );
            }).ToList();
            return rounds;
        }


        /// <summary>
        /// Recursively builds the bracket tree.
        /// </summary>
        /// <param name="teams"></param>
        /// <param name="g"></param>
        /// <param name="totalRounds"></param>
        /// <param name="byRoundGame"></param>
        /// <param name="byKey"></param>
        /// <returns></returns>
        private static BracketNode BuildNode(
        Dictionary<Guid, TeamTwo> teams, GameTwo g, int totalRounds,
            Dictionary<(int round, int gameNum), Game> byRoundGame,
            Dictionary<Guid, Game> byKey)
        {
            var me = g;
            var node = new BracketNode { Data = me };

            var prevRound = g.RoundNumber - 1;

            if (prevRound < 1) return node;


            var baseVirtualGameNumber = (me.VirtualGameNumber - 1) * 2;
            // left child
            if (g.Team1PreviousTGameKey.HasValue && byKey.TryGetValue(g.Team1PreviousTGameKey.Value, out var leftGame))
            {
                node.Left = BuildNode(teams, leftGame.ToGameTwo(teams, baseVirtualGameNumber + 1), totalRounds, byRoundGame, byKey);
            }
            else
            {
                node.Left = BuildVirtualSubtree(prevRound, baseVirtualGameNumber + 1, totalRounds, byRoundGame, byKey);
            }

            // right child
            if (g.Team2PreviousTGameKey.HasValue && byKey.TryGetValue(g.Team2PreviousTGameKey.Value, out var rightGame))
            {
                node.Right = BuildNode(teams, rightGame.ToGameTwo(teams, baseVirtualGameNumber + 2), totalRounds, byRoundGame, byKey);
            }
            else
            {
                node.Right = BuildVirtualSubtree(prevRound, baseVirtualGameNumber + 2, totalRounds, byRoundGame, byKey);
            }

            return node;
        }

        /// <summary>
        /// Recursively builds a virtual subtree for the given round and virtual game number.
        /// </summary>
        /// <param name="round"></param>
        /// <param name="virtualNumber"></param>
        /// <param name="totalRounds"></param>
        /// <param name="byRoundGame"></param>
        /// <param name="byKey"></param>
        /// <returns></returns>
        private static BracketNode BuildVirtualSubtree(int round, int virtualNumber, int totalRounds,
            Dictionary<(int round, int gameNum), Game> byRoundGame,
            Dictionary<Guid, Game> byKey)
        {
            var placeholder = new GameTwo
            {
                Key = Guid.Empty,
                RoundNumber = round,
                GameNumber = 0,
                VirtualGameNumber = virtualNumber,
                IsVirtual = true
            };
            var node = new BracketNode { Data = placeholder };
            if (round > 1)
            {
                var baseVirtualGameNumber = (virtualNumber - 1) * 2;
                node.Left = BuildVirtualSubtree(round - 1, baseVirtualGameNumber + 1, totalRounds, byRoundGame, byKey);
                node.Right = BuildVirtualSubtree(round - 1, baseVirtualGameNumber + 2, totalRounds, byRoundGame, byKey);
            }
            return node;
        }

        /// <summary>
        /// Flattens the bracket tree into a list of games using iterative DFS.
        /// </summary>
        /// <param name="root"></param>
        /// <returns></returns>
        public static IEnumerable<GameTwo> FlattenIterativeDFS(BracketNode? root)
        {
            if (root is null)
                return [];

            var stack = new Stack<BracketNode>();
            var all = new List<GameTwo>();

            stack.Push(root);

            while (stack.Count > 0)
            {
                var node = stack.Pop();
                all.Add(node.Data);

                // Push right first, then left, so that popping gives "left then right"
                if (node.Right != null)
                    stack.Push(node.Right);
                if (node.Left != null)
                    stack.Push(node.Left);
            }

            return all
                .OrderBy(g => g.RoundNumber)
                .ThenBy(g => g.VirtualGameNumber)
                .ToArray();
        }

        /// <summary>
        /// Flattens the bracket tree into a list of games using iterative BFS.
        /// </summary>
        /// <param name="root"></param>
        /// <returns></returns>
        public static IEnumerable<GameTwo> FlattenIterativeBFS(BracketNode? root)
        {
            if (root is null)
                return [];

            var queue = new Queue<BracketNode>();
            var all = new List<GameTwo>();

            queue.Enqueue(root);

            while (queue.Count > 0)
            {
                var node = queue.Dequeue();
                all.Add(node.Data);

                if (node.Left != null) queue.Enqueue(node.Left);
                if (node.Right != null) queue.Enqueue(node.Right);
            }

            return all
                .OrderBy(g => g.RoundNumber)
                .ThenBy(g => g.VirtualGameNumber)
                .ToArray();
        }
    }
}

