using Csla;
using Ignyte.MOTB.DataAccess.Users.Query;

namespace Ignyte.MOTB.BusinessLayer.Criterias
{
    [Serializable]
    public class UserListQueryPageObjectCriteria : CriteriaBase<UserListQueryPageObjectCriteria>
    {
        public UserListQueryPageObject? UserListQueryPageObject { get; private set; }

        // Parameterless constructor for serialization
        public UserListQueryPageObjectCriteria()
        { }

        public UserListQueryPageObjectCriteria(UserListQueryPageObject userListQueryPageObject)
        {
            UserListQueryPageObject = userListQueryPageObject ?? throw new ArgumentNullException(nameof(userListQueryPageObject)); ;
        }
    }
}
