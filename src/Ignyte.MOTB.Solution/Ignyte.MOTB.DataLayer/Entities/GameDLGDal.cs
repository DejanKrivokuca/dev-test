using Ignyte.MOTB.DataAccess;
using Ignyte.MOTB.DataAccess.Games;
using Microsoft.AspNetCore.DataProtection.KeyManagement;

namespace Ignyte.MOTB.DataLayer.Entities
{
    public class GameDLGDal : IGameDal
    {
        public async Task<GameDTO> FetchAsync(Guid key)
        {
            TGame tGame = await TGame.SelectOneAsync(new TGamePrimaryKey(key));
            TTeam? tTeam1 = tGame.Team1TTeamKey != null ? await TTeam.SelectOneAsync(new TTeamPrimaryKey(tGame.Team1TTeamKey)) : null;
            TTeam? tTeam2 = tGame.Team2TTeamKey != null ? await TTeam.SelectOneAsync(new TTeamPrimaryKey(tGame.Team2TTeamKey)) : null;

            if (tGame != null)
            {
                GameDTO gameDTO = new GameDTO()
                {
                    Key = tGame.Key,
                    TBracketKey = tGame.TBracketKey,
                    Team1TTeamKey = tGame.Team1TTeamKey,
                    Team1PreviousTGameKey = tGame.Team1PreviousTGameKey,
                    Team2TTeamKey = tGame.Team2TTeamKey,
                    Team2PreviousTGameKey = tGame.Team2PreviousTGameKey,
                    WinnerTTeamKey = tGame.WinnerTTeamKey,
                    Team1Score = tGame.Team1Score,
                    Team2Score = tGame.Team2Score,
                    DateTimeStart = tGame.DateTimeStart,
                    RoundNumber = tGame.RoundNumber,
                    GameNumber = tGame.GameNumber,
                    Team1Name = tTeam1?.Name,
                    Team2Name = tTeam2?.Name,
                    DateLastUpdated = tGame.DateLastUpdated
                };

                return gameDTO;
            }
            else
            {
                throw new DataNotFoundException($"Game with key \"{key}\" not found");
            }

        }

        public async Task<List<GameDTO>> FetchListAsync(Guid bracketKey)
        {
            var gameDTOs = new List<GameDTO>();
            TGames tGames = await TGame.SelectByFieldAsync("TBracketKey", bracketKey);

            foreach (TGame tGame in tGames)
            {
                TTeam? tTeam1 = tGame.Team1TTeamKey != null ?
                                await TTeam.SelectOneAsync(new TTeamPrimaryKey(tGame.Team1TTeamKey))
                                : null;
                TTeam? tTeam2 = tGame.Team2TTeamKey != null ?
                                await TTeam.SelectOneAsync(new TTeamPrimaryKey(tGame.Team2TTeamKey))
                                : null;

                if (tGame != null)
                {
                    GameDTO gameDTO = new GameDTO()
                    {
                        Key = tGame.Key,
                        TBracketKey = tGame.TBracketKey,
                        Team1TTeamKey = tGame.Team1TTeamKey,
                        Team1PreviousTGameKey = tGame.Team1PreviousTGameKey,
                        Team2TTeamKey = tGame.Team2TTeamKey,
                        Team2PreviousTGameKey = tGame.Team2PreviousTGameKey,
                        WinnerTTeamKey = tGame.WinnerTTeamKey,
                        Team1Score = tGame.Team1Score,
                        Team2Score = tGame.Team2Score,
                        DateTimeStart = tGame.DateTimeStart,
                        RoundNumber = tGame.RoundNumber,
                        GameNumber = tGame.GameNumber,
                        Team1Name = tTeam1?.Name,
                        Team2Name = tTeam2?.Name,
                        DateLastUpdated = tGame.DateLastUpdated
                    };

                    gameDTOs.Add(gameDTO);
                }
                else
                {
                    throw new DataNotFoundException($"Game with key \"{tGame.Key}\" not found");
                }
            }

            return gameDTOs;
        }

        public async Task<GameDTO> UpdateAsync(GameDTO gameDTO)
        {
            if (await TGame.ExistsAsync(new TGamePrimaryKey(gameDTO.Key)))
            {
                TGame tGame = await TGame.SelectOneAsync(new TGamePrimaryKey(gameDTO.Key));

                if (tGame != null)
                {
                    var isGameUpdated = IsGameUpdated(tGame, gameDTO);
                    if (isGameUpdated)
                    {
                        // Game should be marked is updated only if there are any change on the properties

                        tGame.TBracketKey = gameDTO.TBracketKey;
                        tGame.Team1TTeamKey = gameDTO.Team1TTeamKey;
                        tGame.Team1PreviousTGameKey = gameDTO.Team1PreviousTGameKey;
                        tGame.Team2TTeamKey = gameDTO.Team2TTeamKey;
                        tGame.Team2PreviousTGameKey = gameDTO.Team2PreviousTGameKey;
                        tGame.WinnerTTeamKey = gameDTO.WinnerTTeamKey;
                        tGame.Team1Score = gameDTO.Team1Score;
                        tGame.Team2Score = gameDTO.Team2Score;
                        tGame.DateTimeStart = gameDTO.DateTimeStart;
                        tGame.RoundNumber = gameDTO.RoundNumber;
                        tGame.GameNumber = gameDTO.GameNumber;
                        tGame.DateLastUpdated = gameDTO.DateLastUpdated;

                        await tGame.UpdateAsync();
                    }
                }
            }

            return await Task.FromResult(gameDTO);
        }

        private bool IsGameUpdated(TGame tGame, GameDTO gameDTO)
        {
            var result = (tGame.TBracketKey != gameDTO.TBracketKey) ||
                        (tGame.Team1TTeamKey != gameDTO.Team1TTeamKey) ||
                        (tGame.Team1PreviousTGameKey != gameDTO.Team1PreviousTGameKey) ||
                        (tGame.Team2TTeamKey != gameDTO.Team2TTeamKey) ||
                        (tGame.Team2PreviousTGameKey != gameDTO.Team2PreviousTGameKey) ||
                        (tGame.WinnerTTeamKey != gameDTO.WinnerTTeamKey) ||
                        (tGame.Team1Score != gameDTO.Team1Score) ||
                        (tGame.Team2Score != gameDTO.Team2Score) ||
                        (tGame.DateTimeStart != gameDTO.DateTimeStart) ||
                        (tGame.RoundNumber != gameDTO.RoundNumber) ||
                        (tGame.GameNumber != gameDTO.GameNumber);
            return result;
        }

        public async Task<GameDTO> InsertAsync(GameDTO gameDTO)
        {
            try
            {
                TGame tGame = new TGame()
                {
                    Key = gameDTO.Key,
                    TBracketKey = gameDTO.TBracketKey,
                    Team1TTeamKey = gameDTO.Team1TTeamKey,
                    Team1PreviousTGameKey = gameDTO.Team1PreviousTGameKey,
                    Team2TTeamKey = gameDTO.Team2TTeamKey,
                    Team2PreviousTGameKey = gameDTO.Team2PreviousTGameKey,
                    WinnerTTeamKey = gameDTO.WinnerTTeamKey,
                    Team1Score = gameDTO.Team1Score,
                    Team2Score = gameDTO.Team2Score,
                    DateTimeStart = gameDTO.DateTimeStart,
                    RoundNumber = gameDTO.RoundNumber,
                    GameNumber = gameDTO.GameNumber,
                    DateLastUpdated = gameDTO.DateLastUpdated
                };
                await tGame.InsertAsync(true);

                gameDTO.Key = tGame.Key;
            }
            catch (Exception ex)
            {
                TransactionHelper.RollbackTransaction();
                throw ex;
            }

            return await Task.FromResult(gameDTO);
        }

        public async Task<bool> DeleteAsync(Guid key)
        {
            if (await TGame.ExistsAsync(new TGamePrimaryKey(key)))
            {
                return await TGame.DeleteAsync(new TGamePrimaryKey(key));
            }

            return await Task.FromResult(false);
        }
    }
}
