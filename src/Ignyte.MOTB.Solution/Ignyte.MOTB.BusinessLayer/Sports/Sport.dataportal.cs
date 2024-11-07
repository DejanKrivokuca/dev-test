using Csla;
using Ignyte.MOTB.BusinessLayer.Rules;
using Ignyte.MOTB.DataAccess.Sports;

namespace Ignyte.MOTB.BusinessLayer.Sports;

public partial class Sport
{

    protected override void AddBusinessRules()
    {
        base.AddBusinessRules();
        //BusinessRules.AddRule(new InfoText(NameProperty, "Sport name (required)"));
        //BusinessRules.AddRule(new CheckCase(NameProperty));
        //BusinessRules.AddRule(new NoZAllowed(NameProperty));
        //BusinessRules.AddRule(new LetterCount(NameProperty, NameLengthProperty));
    }

    [FetchChild]
    private void FetchChild
        (SportDTO data)
    {
        Key = data.Key;
        Name = data.Name;
        IsActive = data.IsActive;
    }

    [Fetch]
    private void Fetch(Guid key, [Inject] ISportDal dal)
    {
        var data = dal.Fetch(key);
        using (BypassPropertyChecks)
            Csla.Data.DataMapper.Map(data, this);
        BusinessRules.CheckRules();
    }

    [Insert]
    private async Task Insert([Inject] ISportDal dal)
    {
        using (BypassPropertyChecks)
        {
            var data = new SportDTO()
            {
                Name = Name,
                IsActive = IsActive
            };
            var result = await dal.InsertAsync(data);
            Key = result.Key;
        }
    }

    [Update]
    private void Update([Inject] ISportDal dal)
    {
        using (BypassPropertyChecks)
        {
            var data = new SportDTO()
            {
                Key = Key,
                Name = Name,
                IsActive = IsActive
            };
            dal.UpdateAsync(data);
        }
    }

    [DeleteSelf]
    private void DeleteSelf([Inject] ISportDal dal)
    {
        Delete(ReadProperty(KeyProperty), dal);
    }

    [Delete]
    private void Delete(Guid key, [Inject] ISportDal dal)
    {
        dal.DeleteAsync(key);
    }

    [DeleteSelfChild]
    private async Task DeleteSelfChild([Inject] ISportDal dal)
    {
        using (BypassPropertyChecks)
        {
            if (Key is not null) await dal.DeleteAsync(Key.Value);
        }
    }

    [UpdateChild]
    private async Task UpdateChild([Inject] ISportDal dal)
    {
        using (BypassPropertyChecks)
        {
            var item = new SportDTO()
            {
                Key = Key,
                Name = Name,
                IsActive = IsActive
            };
            await dal.UpdateAsync(item);
            Key = item.Key;
        }
    }
}
