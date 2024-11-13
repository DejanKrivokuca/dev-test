using Csla;
using Ignyte.MOTB.BusinessLayer.Rules;
using Ignyte.MOTB.DataAccess.Countries;

namespace Ignyte.MOTB.BusinessLayer.Countries;

public partial class Country
{

    protected override void AddBusinessRules()
    {
        base.AddBusinessRules();
        //BusinessRules.AddRule(new InfoText(NameProperty, "Country name (required)"));
        //BusinessRules.AddRule(new CheckCase(NameProperty));
        //BusinessRules.AddRule(new NoZAllowed(NameProperty));
        BusinessRules.AddRule(new LetterCountRule(NameProperty, NameLengthProperty));
    }

    [FetchChild]
    private void FetchChild
        (CountryDTO data)
    {
        Key = data.Key;
        Name = data.Name;
        Code = data.Code;
        PhoneCode = data.PhoneCode;
    }

    [Fetch]
    private void Fetch(Guid key, [Inject] ICountryDal dal)
    {
        var data = dal.Fetch(key);
        using (BypassPropertyChecks)
            Csla.Data.DataMapper.Map(data, this);
        BusinessRules.CheckRules();
    }

    [Insert]
    private async Task Insert([Inject] ICountryDal dal)
    {
        using (BypassPropertyChecks)
        {
            var data = new CountryDTO()
            {
                Name = Name,
                Code = Code,
                PhoneCode = PhoneCode
            };
            var result = await dal.InsertAsync(data);
            Key = result.Key;
        }
    }

    [Update]
    private void Update([Inject] ICountryDal dal)
    {
        using (BypassPropertyChecks)
        {
            var data = new CountryDTO()
            {
                Key = Key,
                Name = Name,
                Code = Code,
                PhoneCode = PhoneCode
            };
            dal.UpdateAsync(data);
        }
    }

    [DeleteSelf]
    private void DeleteSelf([Inject] ICountryDal dal)
    {
        Delete(ReadProperty(KeyProperty), dal);
    }

    [Delete]
    private void Delete(Guid key, [Inject] ICountryDal dal)
    {
        dal.DeleteAsync(key);
    }

    [DeleteSelfChild]
    private async Task DeleteSelfChild([Inject] ICountryDal dal)
    {
        using (BypassPropertyChecks)
        {
            if (Key is not null) await dal.DeleteAsync(Key.Value);
        }
    }

    [UpdateChild]
    private async Task UpdateChild([Inject] ICountryDal dal)
    {
        using (BypassPropertyChecks)
        {
            var item = new CountryDTO()
            {
                Key = Key,
                Name = Name,
                Code = Code,
                PhoneCode = PhoneCode
            };
            await dal.UpdateAsync(item);
            Key = item.Key;
        }
    }
}