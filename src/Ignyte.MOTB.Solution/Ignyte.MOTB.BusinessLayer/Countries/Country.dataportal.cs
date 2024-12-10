using Csla;
using Csla.Rules.CommonRules;
using Ignyte.MOTB.BusinessLayer.Rules;
using Ignyte.MOTB.DataAccess.Countries;

namespace Ignyte.MOTB.BusinessLayer.Countries;

public partial class Country
{

    protected override void AddBusinessRules()
    {
        base.AddBusinessRules();

        BusinessRules.AddRule(new Required(NameProperty) { MessageText = $"{NameProperty.FriendlyName} required" });
        BusinessRules.AddRule(new MaxLength(NameProperty, 100) { Priority = 1, MessageText = "{0} cannot be longer than {1} chars" });

        BusinessRules.AddRule(new Required(CodeProperty) { MessageText = $"{CodeProperty.FriendlyName} required" });
        BusinessRules.AddRule(new MaxLength(CodeProperty, 3) { Priority = 1, MessageText = "{0} cannot be longer than {1} chars" });

        BusinessRules.AddRule(new Required(PhoneCodeProperty) { MessageText = $"{PhoneCodeProperty.FriendlyName} required" });
        BusinessRules.AddRule(new MaxLength(PhoneCodeProperty, 3) { Priority = 1, MessageText = "{0} cannot be longer than {1} chars" });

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
                PhoneCode = PhoneCode,
                CreatedBy = CreatedBy 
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
                PhoneCode = PhoneCode,
                LastUpdatedBy = LastUpdatedBy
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
                PhoneCode = PhoneCode,
                LastUpdatedBy = LastUpdatedBy   
            };
            await dal.UpdateAsync(item);
            Key = item.Key;
        }
    }
}