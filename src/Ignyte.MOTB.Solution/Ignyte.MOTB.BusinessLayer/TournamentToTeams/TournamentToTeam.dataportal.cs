using System.Diagnostics;
using Csla;
using Csla.Rules.CommonRules;
using Ignyte.MOTB.DataAccess.TournamentToTeams;
using Ignyte.MOTB.BusinessLayer.Tournaments;
using Ignyte.MOTB.DataAccess.Teams;
using Microsoft.Extensions.Logging;
using Ignyte.MOTB.BusinessLayer.Rules;
using Ignyte.MOTB.BusinessLayer.Service;
using Ignyte.MOTB.DataAccess.Groups;

namespace Ignyte.MOTB.BusinessLayer.TournamentToTeams;

public partial class TournamentToTeam
{
    protected override void AddBusinessRules()
    {
        base.AddBusinessRules();

        BusinessRules.AddRule(new Required(TeamNameProperty) {MessageText = $"{TeamNameProperty.FriendlyName} required"});
        BusinessRules.AddRule(new Required(TeamShortNameProperty) {MessageText = $"{TeamNameProperty.FriendlyName} required"});
        BusinessRules.AddRule(new Required(ConferenceProperty) {MessageText = $"{ConferenceProperty.FriendlyName} required"});
        BusinessRules.AddRule(new Required(ConferenceRecordProperty) {MessageText = $"{ConferenceRecordProperty.FriendlyName} required"});
        BusinessRules.AddRule(new Required(OverallRecordProperty) {MessageText = $"{OverallRecordProperty.FriendlyName} required"});

        BusinessRules.AddRule(new MaxLength(TeamNameProperty,100) {Priority = 1, MessageText = "{0} cannot be longer than {1} chars"});
        BusinessRules.AddRule(new MaxLength(TeamShortNameProperty,25) {Priority = 1, MessageText = "{0} cannot be longer than {1} chars"});
        BusinessRules.AddRule(new MaxLength(ConferenceProperty,50) {Priority = 1, MessageText = "{0} cannot be longer than {1} chars"});
        BusinessRules.AddRule(new MaxLength(ConferenceRecordProperty,7) {Priority = 1, MessageText = "{0} cannot be longer than {1} chars"});
        BusinessRules.AddRule(new MaxLength(OverallRecordProperty,7) {Priority = 1, MessageText = "{0} cannot be longer than {1} chars"});
    }

    [FetchChild]
    private void FetchChild
        (TournamentToTeamDTO data)
    {
        Key = data.Key;
        TTournamentKey = data.TTournamentKey;
        TTeamKey = data.TTeamKey;
        TeamName = data.TeamName;
        TeamShortName = data.TeamShortName;
        TeamIcon = data.TeamIcon;
        Conference = data.Conference;
        OverallRecord = data.OverallRecord;
        ConferenceRecord = data.ConferenceRecord;
        Seed = data.Seed;
        FantasyValue = data.FantasyValue;
        LastUpdatedBy = data.LastUpdatedBy;
    }

    [Fetch]
    private void Fetch(Guid key, [Inject] ITournamentToTeamDal dal)
    {
        var data = dal.Fetch(key);
        using (BypassPropertyChecks)
            Csla.Data.DataMapper.Map(data, this);
        BusinessRules.CheckRules();
    }

    [Insert]
    private async Task Insert([Inject] ITournamentToTeamDal dal)
    {
        using (BypassPropertyChecks)
        {
            var data = new TournamentToTeamDTO()
            {
                TTournamentKey = TTournamentKey,
                TTeamKey = TTeamKey,
                Conference = Conference,
                OverallRecord = OverallRecord,
                ConferenceRecord = ConferenceRecord,
                Seed = Seed,
                FantasyValue = FantasyValue,
                CreatedBy = UserService.CurrentUserId(this.ApplicationContext).ToString()
            };
            var result = await dal.InsertAsync(data);
            Key = result.Key;
        }
    }

    [Insert]
    private async Task Insert(TournamentToTeamDTO tournamentToTeamDTO, [Inject] ITournamentToTeamDal dal)
    {
        using (BypassPropertyChecks)
        {
            var result = await dal.InsertAsync(tournamentToTeamDTO);
            Key = result.Key;
        }
    }

    [Update]
    private void Update([Inject] ITournamentToTeamDal dal)
    {
        using (BypassPropertyChecks)
        {
            var data = new TournamentToTeamDTO()
            {
                Key = Key,
                TTournamentKey = TTournamentKey,
                TTeamKey = TTeamKey,
                Conference = Conference,
                OverallRecord = OverallRecord,
                ConferenceRecord = ConferenceRecord,
                Seed = Seed,
                FantasyValue = FantasyValue,
                LastUpdatedBy = UserService.CurrentUserId(this.ApplicationContext).ToString()
            };
            dal.UpdateAsync(data);
        }
    }


    [Update]
    private void Update(TournamentToTeamDTO tournamentToTeamDTO, [Inject] ITournamentToTeamDal dal)
    {
        using (BypassPropertyChecks)
        {
            dal.UpdateAsync(tournamentToTeamDTO);
        }
    }

    [DeleteSelf]
    private void DeleteSelf([Inject] ITournamentToTeamDal dal)
    {
        Delete(ReadProperty(KeyProperty), dal);
    }

    [Delete]
    private void Delete(Guid key, [Inject] ITournamentToTeamDal dal)
    {
        dal.DeleteAsync(key);
    }

    [CreateChild]
    private void CreateChildWithValues(TournamentToTeamDTO data)
    {
        Key = data.Key;
        TTournamentKey = data.TTournamentKey;
        TTeamKey = data.TTeamKey;
        TeamName = data.TeamName;
        TeamShortName = data.TeamShortName;
        TeamIcon = data.TeamIcon;
        Conference = data.Conference;
        OverallRecord = data.OverallRecord;
        ConferenceRecord = data.ConferenceRecord;
        Seed = data.Seed;
        FantasyValue = data.FantasyValue;
        LastUpdatedBy = data.LastUpdatedBy;
    }

    [InsertChild]
    private async Task InsertChild(Tournament parent, [Inject] ITournamentToTeamDal dal, [Inject] ITeamDal dalTeam)
    {
        using (BypassPropertyChecks)
        {
                var tournamentToTeamDTO = new TournamentToTeamDTO()
                {
                    // fill in all elements of DTO with values from tournamentToTeam
                    TTournamentKey = parent.Key!.Value,
                    TTeamKey = this.TTeamKey,
                    TeamName = this.TeamName,
                    TeamShortName = this.TeamShortName,
                    TeamIcon = this.TeamIcon,
                    Conference = this.Conference,
                    OverallRecord = this.OverallRecord,
                    ConferenceRecord = this.ConferenceRecord,
                    Seed = this.Seed,
                    FantasyValue = this.FantasyValue,
                    CreatedBy = UserService.CurrentUserId(this.ApplicationContext).ToString()
                };

                if (this.IsSavable)
                {
                    if (this.IsNew)
                    {
                        var result = await dal.InsertWithTeamAsync(tournamentToTeamDTO);
                        Key = result.Key;
                    }
                    else
                    {
                        tournamentToTeamDTO.Key = this.Key;
                        await dal.UpdateWithTeamAsync(tournamentToTeamDTO);
                    }
                }

                Debug.WriteLine($"tournamentToTeam - Key: {this.Key}, IsSavable: {this.IsSavable}, IsNew: {this.IsNew}, TeamName: {this.TeamName}");
            
        }
    }

    [DeleteSelfChild]
    private async Task DeleteSelfChild([Inject] ITournamentToTeamDal dal)
    {
        using (BypassPropertyChecks)
        {
            if (Key is not null) await dal.DeleteAsync(Key.Value);
        }
    }

    [UpdateChild]
    private async Task UpdateChild([Inject] ITournamentToTeamDal dal)
    {
        using (BypassPropertyChecks)
        {
            var item = new TournamentToTeamDTO()
            {
                Key = Key,
                TTournamentKey = TTournamentKey,
                TTeamKey = TTeamKey,
                Conference = Conference,
                OverallRecord = OverallRecord,
                ConferenceRecord = ConferenceRecord,
                Seed = Seed,
                FantasyValue = FantasyValue,
                TeamName = TeamName,
                TeamShortName = TeamShortName,
                TeamIcon = TeamIcon,
                LastUpdatedBy = UserService.CurrentUserId(this.ApplicationContext).ToString()
            };
            await dal.UpdateWithTeamAsync(item);
            Key = item.Key;
        }
    }
}
