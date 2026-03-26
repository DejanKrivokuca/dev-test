using Csla;
using Ignyte.MOTB.BusinessLayer.Rules;
using Ignyte.MOTB.BusinessLayer.Service;
using Ignyte.MOTB.DataAccess.Teams;

namespace Ignyte.MOTB.BusinessLayer.Teams;

public partial class Team
{

    protected override void AddBusinessRules()
    {
        base.AddBusinessRules();
        BusinessRules.AddRule(new LetterCountRule(NameProperty, NameLengthProperty));
    }

    [FetchChild]
    private void FetchChild
        (TeamDTO data)
    {
        Key = data.Key;
        Name = data.Name;
        ShortName = data.ShortName;
        Icon = data.Icon;
        DataCollectorId = data.DataCollectorId;
    }

    [Fetch]
    private void Fetch(Guid key, [Inject] ITeamDal dal)
    {
        var data = dal.Fetch(key);
        using (BypassPropertyChecks)
            Csla.Data.DataMapper.Map(data, this);
        BusinessRules.CheckRules();
    }

    [Insert]
    private async Task Insert([Inject] ITeamDal dal)
    {
        using (BypassPropertyChecks)
        {
            var data = new TeamDTO()
            {
                Name = Name,
                ShortName = ShortName,
                Icon = Icon,
                CreatedBy = UserService.CurrentUserId(this.ApplicationContext).ToString()
            };
            var result = await dal.InsertAsync(data);
            Key = result.Key;
        }
    }

    [Update]
    private void Update([Inject] ITeamDal dal)
    {
        using (BypassPropertyChecks)
        {
            var data = new TeamDTO()
            {
                Key = Key,
                Name = Name,
                ShortName = ShortName,
                Icon = Icon,
                LastUpdatedBy = UserService.CurrentUserId(this.ApplicationContext).ToString()
            };
            dal.UpdateAsync(data);
        }
    }

    [DeleteSelf]
    private void DeleteSelf([Inject] ITeamDal dal)
    {
        Delete(ReadProperty(KeyProperty), dal);
    }

    [Delete]
    private void Delete(Guid key, [Inject] ITeamDal dal)
    {
        dal.DeleteAsync(key);
    }

    [DeleteSelfChild]
    private async Task DeleteSelfChild([Inject] ITeamDal dal)
    {
        using (BypassPropertyChecks)
        {
            if (Key is not null) await dal.DeleteAsync(Key.Value);
        }
    }

    [UpdateChild]
    private async Task UpdateChild([Inject] ITeamDal dal)
    {
        using (BypassPropertyChecks)
        {
            var item = new TeamDTO()
            {
                Key = Key,
                Name = Name,
                ShortName = ShortName,
                Icon = Icon,
                LastUpdatedBy = UserService.CurrentUserId(this.ApplicationContext).ToString()
            };
            await dal.UpdateAsync(item);
            Key = item.Key;
        }
    }
}
