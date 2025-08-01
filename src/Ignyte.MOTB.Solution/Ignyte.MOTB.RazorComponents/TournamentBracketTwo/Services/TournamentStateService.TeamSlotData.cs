using System.Diagnostics.CodeAnalysis;
using Ignyte.MOTB.RazorComponents.TournamentBracketTwo.Models;

namespace Ignyte.MOTB.RazorComponents.TournamentBracketTwo.Services;

public partial class TournamentStateService
{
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
    /// <param name="roundNumber"></param>
    /// <param name="virtualGameNumber"></param>
    /// <param name="isWinner"></param>
    public void AddTeamSlotData(string slotName, bool isTopTeam, Guid? bracketKey, int roundNumber,
        int virtualGameNumber, bool isWinner = false)
    {
        _teamSlotData[slotName] = new TeamSlotData(isTopTeam, bracketKey, roundNumber, virtualGameNumber, isWinner);
    }


    /// <summary>
    /// 
    /// </summary>
    /// <param name="slotName"></param>
    /// <param name="teamSlotData"></param>
    public void UpdateTeamSlotData(string slotName, TeamSlotData teamSlotData)
    {
        var teamSlotToUpdate = GetTeamSlotData(slotName);

        if (teamSlotToUpdate != null)
        {
            _teamSlotData[slotName] = new TeamSlotData(
                teamSlotData.IsTopTeam,
                teamSlotData.BracketKey,
                teamSlotData.RoundNumber,
                teamSlotData.VirtualGameNumber,
                teamSlotData.IsWinner
            );
        }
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
    /// <param name="slotName"></param>
    /// <param name="value"></param>
    /// <returns></returns>
    public bool TryGetTeamSlotData(string slotName, [NotNullWhen(true)] out TeamSlotData? value)
    {
        return _teamSlotData.TryGetValue(slotName, out value);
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
    public void ClearInverseTeamSlotData()
    {
        _inverseTeamSlotData.Clear();
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="slotName"></param>
    /// <param name="virtualGameNumber"></param>
    /// <param name="roundNumber"></param>
    /// <param name="isTopTeam"></param>
    public void AddInverseTeamSlotData(int roundNumber, int virtualGameNumber, string slotName, bool isTopTeam)
    {
        var inverseTeamSlotData = _inverseTeamSlotData.TryGetValue((roundNumber, virtualGameNumber), out var value)
            ? value
            : null;
        if (inverseTeamSlotData != null)
        {
            inverseTeamSlotData.TopTeamSlot = isTopTeam ? slotName : inverseTeamSlotData.TopTeamSlot;
            inverseTeamSlotData.BottomTeamSlot = !isTopTeam ? slotName : inverseTeamSlotData.BottomTeamSlot;
            _inverseTeamSlotData[(roundNumber, virtualGameNumber)] = inverseTeamSlotData;
        }
        else
        {
            _inverseTeamSlotData[(roundNumber, virtualGameNumber)] =
                new TeamSlotInGameData(isTopTeam ? slotName : null, !isTopTeam ? slotName : null);
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="roundNumber"></param>
    /// <param name="virtualGameNumber"></param>
    /// <returns></returns>
    public TeamSlotInGameData? GetInverseTeamSlotData(int roundNumber, int virtualGameNumber)
    {
        return _inverseTeamSlotData.TryGetValue((roundNumber, virtualGameNumber), out var value) ? value : null;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public Dictionary<(int RoundNumber, int GameNumber), TeamSlotInGameData> GetAllInverseTeamSlotData()
    {
        return _inverseTeamSlotData;
    }
}