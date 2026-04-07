using Csla;
using Ignyte.MOTB.BusinessLayer.Rules;
using Ignyte.MOTB.DataAccess.Caching;
using Ignyte.MOTB.DataAccess.Settings;

namespace Ignyte.MOTB.BusinessLayer.Settings;

public partial class Setting
{

    protected override void AddBusinessRules()
    {
        base.AddBusinessRules();
        //BusinessRules.AddRule(new InfoText(NameProperty, "Setting name (required)"));
        //BusinessRules.AddRule(new CheckCase(NameProperty));
        //BusinessRules.AddRule(new NoZAllowed(NameProperty));
        BusinessRules.AddRule(new LetterCountRule(NameProperty, NameLengthProperty));
    }

    [FetchChild]
    private void FetchChild
        (SettingDTO data)
    {
        Key = data.Key;
        Name = data.Name;
        Value = data.Value;
        Description = data.Description;
    }

    [Fetch]
    private void Fetch(Guid key, [Inject] ISettingDal dal)
    {
        var data = dal.Fetch(key);
        using (BypassPropertyChecks)
            Csla.Data.DataMapper.Map(data, this);
        BusinessRules.CheckRules();
    }

    [Insert]
    private async Task Insert([Inject] ISettingDal dal, [Inject] ICacheInvalidator cacheInvalidator)
    {
        using (BypassPropertyChecks)
        {
            var data = new SettingDTO()
            {
                Name = Name,
                Value = Value,
                Description = Description,
                CreatedBy = CreatedBy,
                LastUpdatedBy = LastUpdatedBy
            };
            var result = await dal.InsertAsync(data);
            Key = result.Key;
        }
        await cacheInvalidator.InvalidateSettingsAsync();
    }

    [Update]
    private async Task Update([Inject] ISettingDal dal, [Inject] ICacheInvalidator cacheInvalidator)
    {
        using (BypassPropertyChecks)
        {
            var data = new SettingDTO()
            {
                Key = Key,
                Name = Name,
                Value = Value,
                Description = Description,
                CreatedBy = CreatedBy,
                LastUpdatedBy = LastUpdatedBy
            };
            await dal.UpdateAsync(data);
        }
        await cacheInvalidator.InvalidateSettingsAsync();
    }

    [DeleteSelf]
    private async Task DeleteSelf([Inject] ISettingDal dal, [Inject] ICacheInvalidator cacheInvalidator)
    {
        await Delete(ReadProperty(KeyProperty), dal, cacheInvalidator);
    }

    [Delete]
    private async Task Delete(Guid key, [Inject] ISettingDal dal, [Inject] ICacheInvalidator cacheInvalidator)
    {
        await dal.DeleteAsync(key);
        await cacheInvalidator.InvalidateSettingsAsync();
    }

    [DeleteSelfChild]
    private async Task DeleteSelfChild([Inject] ISettingDal dal, [Inject] ICacheInvalidator cacheInvalidator)
    {
        using (BypassPropertyChecks)
        {
            if (Key is not null) await dal.DeleteAsync(Key.Value);
        }
        await cacheInvalidator.InvalidateSettingsAsync();
    }

    [UpdateChild]
    private async Task UpdateChild([Inject] ISettingDal dal, [Inject] ICacheInvalidator cacheInvalidator)
    {
        using (BypassPropertyChecks)
        {
            var item = new SettingDTO()
            {
                Key = Key,
                Name = Name,
                Value = Value,
                Description = Description,
                CreatedBy = CreatedBy,
                LastUpdatedBy = LastUpdatedBy
            };
            await dal.UpdateAsync(item);
            Key = item.Key;
        }
        await cacheInvalidator.InvalidateSettingsAsync();
    }
}