using Ignyte.MOTB.RazorComponents.TournamentBracket.BracketData.BracketDto;
using Ignyte.MOTB.RazorComponents.TournamentBracketTwo.Components;
using Ignyte.MOTB.RazorComponents.TournamentBracketTwo.Models;

namespace Ignyte.MOTB.RazorComponents.TournamentBracketTwo.Services;

public partial class TournamentStateService
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="roundNumber"></param>
    /// <param name="virtualGameNumber"></param>
    /// <returns></returns>
    public GameTwo? GetGameData(int roundNumber, int virtualGameNumber)
    {
        return _gameData.TryGetValue((roundNumber, virtualGameNumber), out var value) ? value : null;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public Dictionary<(int RoundNumber, int GameNumber), GameTwo>
        GetAllGameData()
    {
        return _gameData;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="roundNumber"></param>
    /// <param name="virtualGameNumber"></param>
    /// <param name="game"></param>
    /// <param name="isGameForFirstParentTeam"></param>
    public void AddGameData(int roundNumber, int virtualGameNumber, GameTwo game, bool isGameForFirstParentTeam)
    {
        game.IsGameForFirstParentTeam = isGameForFirstParentTeam;
        _gameData[(roundNumber, virtualGameNumber)] = game;
    }


    /// <summary>
    /// 
    /// </summary>
    /// <param name="roundNumber"></param>
    /// <param name="virtualGameNumber"></param>
    public void DeleteGameData(int roundNumber, int virtualGameNumber)
    {
        var gameToDelete = GetGameData(roundNumber, virtualGameNumber);
        if (gameToDelete != null)
        {
            _gameData[(roundNumber, virtualGameNumber)] = new GameTwo()
            {
                Team1TTeamKey = null,
                Team2TTeamKey = null,
                Team1PreviousTGameKey = gameToDelete.Team1PreviousTGameKey,
                Team2PreviousTGameKey = gameToDelete.Team2PreviousTGameKey,
                WinnerTTeamKey = null,
                Team1Score = null,
                Team2Score = null,
                RoundNumber = gameToDelete.RoundNumber,
                GameNumber = gameToDelete.GameNumber,
                DateTimeStart = DateTime.MinValue,
                IsVirtual = false,
                IsBye = false,
                VirtualGameNumber = gameToDelete.GameNumber,
                Top = null,
                Bottom = null,
                TopIsWinner = false,
                BottomIsWinner = false,
                TopScore = null,
                BottomScore = null,
                WinnerSelected = false,
                IsGameForFirstParentTeam = gameToDelete.IsGameForFirstParentTeam


            };
        }
    }

    /// <summary>
    /// 
    /// </summary>
    public void ClearGameData()
    {
        foreach (var keyValuePair in _gameData)
        {
            DeleteGameData(keyValuePair.Key.RoundNumber, keyValuePair.Key.GameNumber);
        }
    }

    #region Admin

    #region Mobile game references

    /// <summary>
    /// 
    /// </summary>
    /// <param name="dictionaryReferences"></param>
    public void SetMobileGameReferences(Dictionary<(int RoundNumber, int VirtualGameNumber), BracketGameScoresWinners> dictionaryReferences)
    {
        foreach (var gameDataTuple in _gameData)
        {
            if (dictionaryReferences.TryGetValue(gameDataTuple.Key, out var bracketGameReference))
            {
                _mobileGameReferences[gameDataTuple.Key] =  bracketGameReference;
            }
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="roundNumber"></param>
    /// <param name="virtualGameNumber"></param>
    public BracketGameScoresWinners? GetMobileGameReference(int roundNumber, int virtualGameNumber)
    {
        return _mobileGameReferences.TryGetValue((roundNumber, virtualGameNumber),out var value) ? value : null;
    }


    /// <summary>
    /// 
    /// </summary>
    /// <param name="roundNumber"></param>
    /// <param name="virtualGameNumber"></param>
    /// <returns></returns>

    public async Task UpdateMobileGameReference(int roundNumber, int virtualGameNumber)
    {
        var gameReference = GetMobileGameReference(roundNumber, virtualGameNumber);
        if (gameReference != null) await gameReference.UpdateComponent();
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="roundNumber"></param>
    /// <param name="virtualGameNumber"></param>
    /// <param name="childTeamKeyForUpdate"></param>
    /// <param name="forParentTopTeamSlot"></param>
    /// <returns></returns>
    public async Task ChildChangedMobileGameReference(int roundNumber, int virtualGameNumber, Guid? childTeamKeyForUpdate, bool forParentTopTeamSlot)
    {
        var gameReference = GetMobileGameReference(roundNumber, virtualGameNumber);
        if (gameReference != null) await gameReference.ChildChanged(childTeamKeyForUpdate, forParentTopTeamSlot);
    }

    #endregion

    #region Desktop game references

    /// <summary>
    /// 
    /// </summary>
    /// <param name="dictionaryReferences"></param>
    public void SetDesktopGameReferences(Dictionary<(int RoundNumber, int VirtualGameNumber), BracketGameScoresWinners> dictionaryReferences)
    {
        foreach (var gameDataTuple in _gameData)
        {
            if (dictionaryReferences.TryGetValue(gameDataTuple.Key, out var bracketGameReference))
            {
                _desktopGameReferences[gameDataTuple.Key] = bracketGameReference;
            }
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="roundNumber"></param>
    /// <param name="virtualGameNumber"></param>
    public BracketGameScoresWinners? GetDesktopGameReference(int roundNumber, int virtualGameNumber)
    {
        var returnValue = _desktopGameReferences.TryGetValue((roundNumber, virtualGameNumber), out var value) ? value : null;
        return returnValue;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="roundNumber"></param>
    /// <param name="virtualGameNumber"></param>
    /// <returns></returns>

    public async Task UpdateDesktopGameReference(int roundNumber, int virtualGameNumber)
    {
        var gameReference = GetDesktopGameReference(roundNumber, virtualGameNumber);
        if (gameReference != null) await gameReference.UpdateComponent();
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="roundNumber"></param>
    /// <param name="virtualGameNumber"></param>
    /// <param name="childTeamKeyForUpdate"></param>
    /// <param name="forParentTopTeamSlot"></param>
    /// <returns></returns>
    public async Task ChildChangedDesktopGameReference(int roundNumber, int virtualGameNumber, Guid? childTeamKeyForUpdate, bool forParentTopTeamSlot)
    {
        var gameReference = GetDesktopGameReference(roundNumber, virtualGameNumber);
        if (gameReference != null) await gameReference.ChildChanged(childTeamKeyForUpdate, forParentTopTeamSlot);
    }

    #endregion

    #endregion


    #region Customer

    #region Mobile game references

    /// <summary>
    /// 
    /// </summary>
    /// <param name="dictionaryReferences"></param>
    public void SetMobileCustomerGameReferences(Dictionary<(int RoundNumber, int VirtualGameNumber), BracketGameWinners> dictionaryReferences)
    {
        foreach (var gameDataTuple in _gameData)
        {
            if (dictionaryReferences.TryGetValue(gameDataTuple.Key, out var bracketGameReference))
            {
                _mobileCustomerGameReferences[gameDataTuple.Key] = bracketGameReference;
            }
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="roundNumber"></param>
    /// <param name="virtualGameNumber"></param>
    public BracketGameWinners? GetMobileCustomerGameReference(int roundNumber, int virtualGameNumber)
    {
        return _mobileCustomerGameReferences.TryGetValue((roundNumber, virtualGameNumber), out var value) ? value : null;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="roundNumber"></param>
    /// <param name="virtualGameNumber"></param>
    /// <returns></returns>

    public async Task UpdateMobileCustomerGameReference(int roundNumber, int virtualGameNumber)
    {
        var gameReference = GetMobileCustomerGameReference(roundNumber, virtualGameNumber);
        if (gameReference != null) await gameReference.UpdateComponent();
    }


    /// <summary>
    /// 
    /// </summary>
    /// <param name="roundNumber"></param>
    /// <param name="virtualGameNumber"></param>
    /// <param name="childTeamKeyForUpdate"></param>
    /// <param name="forParentTopTeamSlot"></param>
    /// <returns></returns>
    public async Task ChildChangedMobileCustomerGameReference(int roundNumber, int virtualGameNumber, Guid? childTeamKeyForUpdate, bool forParentTopTeamSlot)
    {
        var gameReference = GetMobileCustomerGameReference(roundNumber, virtualGameNumber);
        if (gameReference != null) await gameReference.ChildChanged(childTeamKeyForUpdate, forParentTopTeamSlot);
    }

    #endregion

    #region Desktop game references

    /// <summary>
    /// 
    /// </summary>
    /// <param name="dictionaryReferences"></param>
    public void SetDesktopCustomerGameReferences(Dictionary<(int RoundNumber, int VirtualGameNumber), BracketGameWinners> dictionaryReferences)
    {
        foreach (var gameDataTuple in _gameData)
        {
            if (dictionaryReferences.TryGetValue(gameDataTuple.Key, out var bracketGameReference))
            {
                _desktopCustomerGameReferences[gameDataTuple.Key] = bracketGameReference;
            }
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="roundNumber"></param>
    /// <param name="virtualGameNumber"></param>
    public BracketGameWinners? GetDesktopCustomerGameReference(int roundNumber, int virtualGameNumber)
    {
        var returnValue = _desktopCustomerGameReferences.TryGetValue((roundNumber, virtualGameNumber), out var value) ? value : null;
        return returnValue;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="roundNumber"></param>
    /// <param name="virtualGameNumber"></param>
    /// <returns></returns>

    public async Task UpdateDesktopCustomerGameReference(int roundNumber, int virtualGameNumber)
    {
        var gameReference = GetDesktopCustomerGameReference(roundNumber, virtualGameNumber);
        if (gameReference != null) await gameReference.UpdateComponent();
    }


    /// <summary>
    /// 
    /// </summary>
    /// <param name="roundNumber"></param>
    /// <param name="virtualGameNumber"></param>
    /// <param name="childTeamKeyForUpdate"></param>
    /// <param name="forParentTopTeamSlot"></param>
    /// <returns></returns>
    public async Task ChildChangedDesktopCustomerGameReference(int roundNumber, int virtualGameNumber, Guid? childTeamKeyForUpdate, bool forParentTopTeamSlot)
    {
        var gameReference = GetDesktopCustomerGameReference(roundNumber, virtualGameNumber);
        if (gameReference != null) await gameReference.ChildChanged(childTeamKeyForUpdate, forParentTopTeamSlot);
    }

    #endregion

    #endregion

    /// <summary>
    /// 
    /// </summary>
    /// <param name="roundNumber"></param>
    /// <param name="virtualGameNumber"></param>
    /// <param name="game"></param>
    public void UpdateGameWinnerData(int roundNumber, int virtualGameNumber, GameTwo game)
    {
        var gameToUpdate = _gameData[(roundNumber, virtualGameNumber)];

        gameToUpdate.Top = game.Top;
        gameToUpdate.TopIsWinner = game.TopIsWinner;
        gameToUpdate.TopScore = game.TopScore;
        gameToUpdate.Team1Score = game.Team1Score;

        gameToUpdate.Bottom = game.Bottom;
        gameToUpdate.BottomIsWinner = game.BottomIsWinner;
        gameToUpdate.BottomScore = game.BottomScore;
        gameToUpdate.Team2Score = game.Team2Score;
        
        gameToUpdate.WinnerSelected = game.WinnerSelected;
        gameToUpdate.WinnerTTeamKey = game.WinnerTTeamKey;

        _gameData[(roundNumber, virtualGameNumber)] = gameToUpdate;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="roundNumber"></param>
    /// <param name="virtualGameNumber"></param>
    /// <param name="game"></param>
    public void UpdateParentGameData(int roundNumber, int virtualGameNumber, GameTwo game)
    {
        var gameToUpdate = _gameData[(roundNumber, virtualGameNumber)];

        gameToUpdate.Top = game.Top;
        gameToUpdate.TopIsWinner = false;
        gameToUpdate.TopScore = 0;
        gameToUpdate.Team1Score = game.Team1Score;
        gameToUpdate.Team1TTeamKey = game.Team1TTeamKey;

        gameToUpdate.Bottom = game.Bottom;
        gameToUpdate.BottomIsWinner = false;
        gameToUpdate.BottomScore = 0;
        gameToUpdate.Team2Score = game.Team2Score;
        gameToUpdate.Team2TTeamKey = game.Team2TTeamKey;

        gameToUpdate.WinnerSelected = false;
        gameToUpdate.WinnerTTeamKey = null;

        _gameData[(roundNumber, virtualGameNumber)] = gameToUpdate;
    }
}