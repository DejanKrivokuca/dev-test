using Ignyte.MOTB.BusinessLayer.Messages;
using Ignyte.MOTB.RazorComponents.TournamentBracket.BracketData.BracketDto;
using Ignyte.MOTB.RazorComponents.TournamentBracketTwo.Components;

using System.Runtime.CompilerServices;

namespace Ignyte.MOTB.RazorComponents.TournamentBracketTwo.Services;

public partial class TournamentStateService
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="teamSlotId"></param>
    /// <returns></returns>
    public List<Team> GetTeamDataBySlot(string teamSlotId)
    {
        if (teamSlotId == "teamListSelect")
        {
            return _teamDataBySlot["teamListSelect"].OrderBy(team => team.Seed)
                .Where(team => team.Name.Contains(SearchValue))
                .ToList() ?? [];
        }

        return _teamDataBySlot[teamSlotId];
    }


    /// <summary>
    /// 
    /// </summary>
    /// <param name="teamKey"></param>
    /// <returns></returns>
    public Team GetTeamDataByKey(Guid teamKey)
    {
        return _teamDataByKey[teamKey];
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="teamKey"></param>
    /// <returns></returns>
    public List<Team> GetTeamDataListByKey(Guid? teamKey)
    {
        if (teamKey != null)
        {
            return [_teamDataByKey[teamKey.Value]];

        }
        else
        {
            return [];
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public Dictionary<string, List<Team>> GetAllTeamDataBySlot()
    {
        return _teamDataBySlot;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="teamSlotId"></param>
    /// <param name="teamList"></param>
    public void AddTeamDataBySlot(string teamSlotId, List<Team> teamList)
    {
        _teamDataBySlot[teamSlotId] = teamList;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="teamSlotId"></param>
    public void DeleteTeamDataBySlot(string teamSlotId)
    {
        _teamDataBySlot[teamSlotId] = [];
    }


    /// <summary>
    /// 
    /// </summary>
    public void ClearTeamDataBySlot()
    {
        foreach (var keyValuePair in _teamDataBySlot)
        {
            DeleteTeamDataBySlot(keyValuePair.Key);
        }
    }

    #region Admin

    /// <summary>
    /// 
    /// </summary>
    /// <param name="dictionaryReferences"></param>
    public void SetMobileTeamReferences(Dictionary<string, BracketTeamScoresWinners> dictionaryReferences)
    {
        foreach (var teamReferencesKey in dictionaryReferences)
        {
            var teamSlotId= teamReferencesKey.Key;
            if (dictionaryReferences.TryGetValue(teamSlotId, out var bracketTeamReference))
            {
                _mobileTeamReferences[teamSlotId] = bracketTeamReference;
            }
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="dictionaryReferences"></param>
    public void SetDesktopTeamReferences(Dictionary<string, BracketTeamScoresWinners> dictionaryReferences)
    {
        foreach (var teamReferencesKey in dictionaryReferences)
        {
            var teamSlotId = teamReferencesKey.Key;
            if (dictionaryReferences.TryGetValue(teamSlotId, out var bracketTeamReference))
            {
                _desktopTeamReferences[teamSlotId] = bracketTeamReference;
            }
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="teamSlotId"></param>
    public BracketTeamScoresWinners? GetMobileTeamReference(string teamSlotId)
    {
        return _mobileTeamReferences.TryGetValue(teamSlotId, out var value) ? value : null;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="teamSlotId"></param>
    public BracketTeamScoresWinners? GetDesktopTeamReference(string teamSlotId)
    {
        return _desktopTeamReferences.TryGetValue(teamSlotId, out var value) ? value : null;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="teamSlotId"></param>
    public async Task UpdateMobileTeamReference(string teamSlotId)
    {
        var teamReference = GetMobileTeamReference(teamSlotId);
        if (teamReference != null) await teamReference.UpdateComponent();
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="teamSlotId"></param>
    public async Task UpdateDesktopTeamReference(string teamSlotId)
    {
        var teamReference = GetDesktopTeamReference(teamSlotId);
        if (teamReference != null) await teamReference.UpdateComponent();
    }

    #endregion


    #region Customer

    /// <summary>
    /// 
    /// </summary>
    /// <param name="dictionaryReferences"></param>
    public void SetMobileCustomerTeamReferences(Dictionary<string, BracketTeamWinners> dictionaryReferences)
    {
        foreach (var teamReferencesKey in dictionaryReferences)
        {
            var teamSlotId = teamReferencesKey.Key;
            if (dictionaryReferences.TryGetValue(teamSlotId, out var bracketTeamReference))
            {
                _mobileCustomerTeamReferences[teamSlotId] = bracketTeamReference;
            }
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="dictionaryReferences"></param>
    public void SetDesktopCustomerTeamReferences(Dictionary<string, BracketTeamWinners> dictionaryReferences)
    {
        foreach (var teamReferencesKey in dictionaryReferences)
        {
            var teamSlotId = teamReferencesKey.Key;
            if (dictionaryReferences.TryGetValue(teamSlotId, out var bracketTeamReference))
            {
                _desktopCustomerTeamReferences[teamSlotId] = bracketTeamReference;
            }
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="teamSlotId"></param>
    public BracketTeamWinners? GetMobileCustomerTeamReference(string teamSlotId)
    {
        return _mobileCustomerTeamReferences.TryGetValue(teamSlotId, out var value) ? value : null;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="teamSlotId"></param>
    public BracketTeamWinners? GetDesktopCustomerTeamReference(string teamSlotId)
    {
        return _desktopCustomerTeamReferences.TryGetValue(teamSlotId, out var value) ? value : null;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="teamSlotId"></param>
    public async Task UpdateMobileCustomerTeamReference(string teamSlotId)
    {
        var teamReference = GetMobileCustomerTeamReference(teamSlotId);
        if (teamReference != null) await teamReference.UpdateComponent();
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="teamSlotId"></param>
    public async Task UpdateDesktopCustomerTeamReference(string teamSlotId)
    {
        var teamReference = GetDesktopCustomerTeamReference(teamSlotId);
        if (teamReference != null) await teamReference.UpdateComponent();
    }

    #endregion
}