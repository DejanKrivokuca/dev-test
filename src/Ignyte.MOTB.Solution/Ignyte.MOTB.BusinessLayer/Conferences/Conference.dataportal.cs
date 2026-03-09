using Csla;
using Ignyte.MOTB.DataAccess.Conferences;

namespace Ignyte.MOTB.BusinessLayer.Conferences;

public partial class Conference
{
    protected override void AddBusinessRules()
    {
        base.AddBusinessRules();
    }

    [FetchChild]
    private void FetchChild(ConferenceDTO data)
    {
        Key = data.Key;
        TSportKey = data.TSportKey;
        Name = data.Name;
        Abbreviation = data.Abbreviation;
        Category = data.Category;
        DataCollectorId = data.DataCollectorId;
    }

    [Fetch]
    private void Fetch(Guid key, [Inject] IConferenceDal dal)
    {
        var data = dal.Fetch(key);
        using (BypassPropertyChecks)
            Csla.Data.DataMapper.Map(data, this);
        BusinessRules.CheckRules();
    }

    [Insert]
    private async Task Insert([Inject] IConferenceDal dal)
    {
        using (BypassPropertyChecks)
        {
            var data = new ConferenceDTO()
            {
                TSportKey = TSportKey,
                Name = Name,
                Abbreviation = Abbreviation,
                Category = Category,
                CreatedBy = CreatedBy
            };
            var result = await dal.InsertAsync(data);
            Key = result.Key;
        }
    }

    [Update]
    private async Task Update([Inject] IConferenceDal dal)
    {
        using (BypassPropertyChecks)
        {
            var data = new ConferenceDTO()
            {
                Key = Key,
                TSportKey = TSportKey,
                Name = Name,
                Abbreviation = Abbreviation,
                Category = Category,
                LastUpdatedBy = LastUpdatedBy
            };
            await dal.UpdateAsync(data);
        }
    }

    [DeleteSelf]
    private async Task DeleteSelf([Inject] IConferenceDal dal)
    {
        await Delete(ReadProperty(KeyProperty), dal);
    }

    [Delete]
    private async Task Delete(Guid key, [Inject] IConferenceDal dal)
    {
        await dal.DeleteAsync(key);
    }

    [DeleteSelfChild]
    private async Task DeleteSelfChild([Inject] IConferenceDal dal)
    {
        using (BypassPropertyChecks)
        {
            if (Key is not null) await dal.DeleteAsync(Key.Value);
        }
    }

    [UpdateChild]
    private async Task UpdateChild([Inject] IConferenceDal dal)
    {
        using (BypassPropertyChecks)
        {
            var item = new ConferenceDTO()
            {
                Key = Key,
                TSportKey = TSportKey,
                Name = Name,
                Abbreviation = Abbreviation,
                Category = Category
            };
            await dal.UpdateAsync(item);
            Key = item.Key;
        }
    }
}
