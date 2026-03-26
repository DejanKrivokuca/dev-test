using Csla;
using Csla.Rules.CommonRules;
using Ignyte.MOTB.BusinessLayer.Rules;
using Ignyte.MOTB.BusinessLayer.Service;
using Ignyte.MOTB.DataAccess.GroupUserInvites;

namespace Ignyte.MOTB.BusinessLayer.GroupUserInvites;

public partial class GroupUserInvite
{

    protected override void AddBusinessRules()
    {
        base.AddBusinessRules();
        BusinessRules.AddRule(new Required(EmailProperty) { MessageText = $"{EmailProperty.FriendlyName} is required" });
        BusinessRules.AddRule(new UserEmailRule(EmailProperty) { Priority = 1 });
    }

    [FetchChild]
    private void FetchChild
        (GroupUserInviteDTO data)
    {
        Key = data.Key;
        Email = data.Email;
        TIdentityUserId = data.TIdentityUserId;
        TGroupKey = data.TGroupKey;
        InvitationDate = data.InvitationDate;
        IsAccepted = data.IsAccepted;
        DateAccepted = data.DateAccepted;
        TotalNumber = data.TotalNumber;
    }

    [Fetch]
    private void Fetch(Guid key, [Inject] IGroupUserInviteDal dal)
    {
        var data = dal.Fetch(key);
        using (BypassPropertyChecks)
            Csla.Data.DataMapper.Map(data, this);
        BusinessRules.CheckRules();
    }

    [Insert]
    private async Task Insert([Inject] IGroupUserInviteDal dal)
    {
        using (BypassPropertyChecks)
        {
            var data = new GroupUserInviteDTO()
            {
                Email = Email,
                TGroupKey = TGroupKey,
                CreatedBy = UserService.CurrentUserId(this.ApplicationContext).ToString()
            };
            var result = await dal.InsertAsync(data);
            Key = result.Key;
        }
    }

    [Update]
    private void Update([Inject] IGroupUserInviteDal dal)
    {
        using (BypassPropertyChecks)
        {
            var data = new GroupUserInviteDTO()
            {
                Key = Key,
                Email = Email,
                DateAccepted = DateAccepted,
                IsAccepted = IsAccepted,
                CreatedBy = CreatedBy,
                LastUpdatedBy = LastUpdatedBy
            };
            dal.UpdateAsync(data);
        }
    }

    [DeleteSelf]
    private void DeleteSelf([Inject] IGroupUserInviteDal dal)
    {
        Delete(ReadProperty(KeyProperty), dal);
    }

    [Delete]
    private void Delete(Guid key, [Inject] IGroupUserInviteDal dal)
    {
        dal.DeleteAsync(key);
    }

    [DeleteSelfChild]
    private async Task DeleteSelfChild([Inject] IGroupUserInviteDal dal)
    {
        using (BypassPropertyChecks)
        {
            await dal.DeleteAsync(Key);
        }
    }

    [UpdateChild]
    private async Task UpdateChild([Inject] IGroupUserInviteDal dal)
    {
        using (BypassPropertyChecks)
        {
            var item = new GroupUserInviteDTO()
            {
                Key = Key,
                Email = Email,
                DateAccepted = DateAccepted,
                IsAccepted = IsAccepted,
                CreatedBy = CreatedBy,
                LastUpdatedBy = LastUpdatedBy
            };
            await dal.UpdateAsync(item);
            Key = item.Key;
        }
    }
}
