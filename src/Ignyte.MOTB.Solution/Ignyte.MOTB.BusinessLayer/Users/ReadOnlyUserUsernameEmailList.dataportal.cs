using Csla;
using Ignyte.MOTB.DataAccess.Users;

namespace Ignyte.MOTB.BusinessLayer.Users;

[Serializable]
public partial class ReadOnlyUserUsernameEmailList() : ReadOnlyListBase<ReadOnlyUserUsernameEmailList, ReadOnlyUserUsernameEmail>
{
    [Fetch]
    private async Task FetchAsync([Inject] IUserDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
    {
        using (LoadListMode)
        {
            var portal = childPortalFactory.GetPortal<ReadOnlyUserUsernameEmail>();
            var usernamesAndEmails = await dal.FetchUsernamesAndEmailsAsync();

            foreach (var item in usernamesAndEmails)
            {
                Add(portal.FetchChild(item));
            }
        }
    }
}
