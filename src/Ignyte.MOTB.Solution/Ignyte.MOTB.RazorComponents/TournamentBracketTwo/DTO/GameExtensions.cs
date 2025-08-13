using Ignyte.MOTB.RazorComponents.TournamentBracket.BracketData.BracketDto;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ignyte.MOTB.RazorComponents.TournamentBracketTwo.Models;

namespace Ignyte.MOTB.RazorComponents.TournamentBracketTwo.DTO
{
    public static class GameExtensions
    {
        public static Game ToGame(this GameTwo gameWithVirtual)
        {
            return new Game
            {
                Key = gameWithVirtual.Key,
                Team1TTeamKey = gameWithVirtual.Team1TTeamKey,
                Team2TTeamKey = gameWithVirtual.Team2TTeamKey,
                Team1PreviousTGameKey = gameWithVirtual.Team1PreviousTGameKey,
                Team2PreviousTGameKey = gameWithVirtual.Team2PreviousTGameKey,
                WinnerTTeamKey = gameWithVirtual.WinnerTTeamKey,
                Team1Score = gameWithVirtual.Team1Score,
                Team2Score = gameWithVirtual.Team2Score,
                RoundNumber = gameWithVirtual.RoundNumber,
                GameNumber = gameWithVirtual.GameNumber,
                DateTimeStart = gameWithVirtual.DateTimeStart,
                MasterBracketWinnerTTeamKey = gameWithVirtual.MasterBracketWinnerTTeamKey
            };
        }


        public static GameTwo ToGameTwo(
            this Game game,
            Dictionary<Guid, Team> teams,
            int virtualGameNumber = -1, // Default value or custom logic
            bool isVirtual = false, // Default value or custom logic
            bool isGameForFirstParentTeam = false
        )
        {

            if (game == null) return new GameTwo();
            var topTeam = game.Team1TTeamKey is null
                ? null
                : teams.GetValueOrDefault(game.Team1TTeamKey ?? Guid.Empty);

            var topTeamWinner = game.WinnerTTeamKey is not null && game.WinnerTTeamKey == game.Team1TTeamKey;

            var bottomTeam = game.Team2TTeamKey is null
                ? null
                : teams.GetValueOrDefault(game.Team2TTeamKey ?? Guid.Empty);
            var bottomTeamWinner = game.WinnerTTeamKey is not null && game.WinnerTTeamKey == game.Team2TTeamKey;

            var isByeMatch = ((topTeam is null && bottomTeamWinner) || (bottomTeam is null && topTeamWinner))
                             && game.Team1PreviousTGameKey is null
                             && game.Team2PreviousTGameKey is null; // bye match

            var winnerSelected = game.WinnerTTeamKey is not null;

            return new GameTwo
            {
                // Inherited properties from Game
                Key = game.Key,
                Team1TTeamKey = game.Team1TTeamKey,
                Team2TTeamKey = game.Team2TTeamKey,
                Team1PreviousTGameKey = game.Team1PreviousTGameKey,
                Team2PreviousTGameKey = game.Team2PreviousTGameKey,
                WinnerTTeamKey = game.WinnerTTeamKey,
                Team1Score = game.Team1Score,
                Team2Score = game.Team2Score,
                RoundNumber = game.RoundNumber,
                GameNumber = virtualGameNumber,
                DateTimeStart = game.DateTimeStart,
                MasterBracketWinnerTTeamKey = game.MasterBracketWinnerTTeamKey,

                Top = topTeam,
                Bottom = bottomTeam,
                TopIsWinner = topTeamWinner,
                BottomIsWinner = bottomTeamWinner,
                WinnerSelected = winnerSelected,
                TopScore = game.Team1Score,
                BottomScore = game.Team2Score,

                // Additional properties in GameWithVirtual
                VirtualGameNumber = virtualGameNumber,
                IsVirtual = isVirtual,
                IsBye = isByeMatch,
                IsGameForFirstParentTeam = isGameForFirstParentTeam
            };
        }
    }
}
