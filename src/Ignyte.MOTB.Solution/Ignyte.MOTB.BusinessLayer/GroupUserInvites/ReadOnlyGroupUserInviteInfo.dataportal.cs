using Csla;
using Ignyte.MOTB.DataAccess.GroupUserInvites;

namespace Ignyte.MOTB.BusinessLayer.GroupUserInvites;

public partial class ReadOnlyGroupUserInviteInfo
{
    [FetchChild]
    private void Fetch(GroupUserInviteDTO data)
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
}
