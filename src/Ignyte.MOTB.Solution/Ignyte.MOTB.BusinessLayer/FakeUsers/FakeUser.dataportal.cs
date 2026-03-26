using Csla;
using Ignyte.MOTB.BusinessLayer.Rules;
using Ignyte.MOTB.BusinessLayer.Service;
using Ignyte.MOTB.DataAccess.FakeUsers;

namespace Ignyte.MOTB.BusinessLayer.FakeUsers;

public partial class FakeUser
{

    protected override void AddBusinessRules()
    {
        base.AddBusinessRules();
    }

    [FetchChild]
    private void FetchChild
        (FakeUserDTO data)
    {
        Key = data.Key;
        FirstName = data.FirstName;
        LastName = data.LastName;
        Username = data.Username;
        Email = data.Email;
        StreetAddress1 = data.StreetAddress1;
        StreetAddress2 = data.StreetAddress2;
        City = data.City;
        ZipPostalCode = data.ZipPostalCode;
    }

    [Fetch]
    private void Fetch(Guid key, [Inject] IFakeUserDal dal)
    {
        var data = dal.Fetch(key);
        using (BypassPropertyChecks)
            Csla.Data.DataMapper.Map(data, this);
        BusinessRules.CheckRules();
    }

    [Insert]
    private async Task Insert([Inject] IFakeUserDal dal)
    {
        using (BypassPropertyChecks)
        {
            var data = new FakeUserDTO()
            {
                FirstName = FirstName,
                LastName = LastName,
                Username = Username,
                Email = Email,
                StreetAddress1 = StreetAddress1,
                StreetAddress2 = StreetAddress2,
                City = City,
                ZipPostalCode = ZipPostalCode,
                CreatedBy = UserService.CurrentUserId(this.ApplicationContext).ToString()
            };
            var result = await dal.InsertAsync(data);
            Key = result.Key;
        }
    }

    [Update]
    private void Update([Inject] IFakeUserDal dal)
    {
        using (BypassPropertyChecks)
        {
            var data = new FakeUserDTO()
            {
                Key = Key,
                FirstName = FirstName,
                LastName = LastName,
                Username = Username,
                Email = Email,
                StreetAddress1 = StreetAddress1,
                StreetAddress2 = StreetAddress2,
                City = City,
                ZipPostalCode = ZipPostalCode,
                LastUpdatedBy = UserService.CurrentUserId(this.ApplicationContext).ToString()
            };
            dal.UpdateAsync(data);
        }
    }

    [DeleteSelf]
    private void DeleteSelf([Inject] IFakeUserDal dal)
    {
        Delete(ReadProperty(KeyProperty), dal);
    }

    [Delete]
    private void Delete(Guid key, [Inject] IFakeUserDal dal)
    {
        dal.DeleteAsync(key);
    }

    [DeleteSelfChild]
    private async Task DeleteSelfChild([Inject] IFakeUserDal dal)
    {
        using (BypassPropertyChecks)
        {
            await dal.DeleteAsync(Key);
        }
    }

    [UpdateChild]
    private async Task UpdateChild([Inject] IFakeUserDal dal)
    {
        using (BypassPropertyChecks)
        {
            var item = new FakeUserDTO()
            {
                Key = Key,
                FirstName = FirstName,
                LastName = LastName,
                Username = Username,
                Email = Email,
                StreetAddress1 = StreetAddress1,
                StreetAddress2 = StreetAddress2,
                City = City,
                ZipPostalCode = ZipPostalCode,
                LastUpdatedBy = UserService.CurrentUserId(this.ApplicationContext).ToString()
            };
            await dal.UpdateAsync(item);
            Key = item.Key;
        }
    }
}
