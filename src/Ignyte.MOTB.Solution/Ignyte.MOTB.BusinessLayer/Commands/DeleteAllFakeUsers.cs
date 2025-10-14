using Csla;
using Ignyte.MOTB.DataAccess.Users;

namespace Ignyte.MOTB.BusinessLayer.Commands
{
    [Serializable]
    public class DeleteAllFakeUsers : CommandBase<DeleteAllFakeUsers>
    {
        public static readonly PropertyInfo<int> DeletedCountProperty = RegisterProperty<int>(nameof(DeletedCount));
        public int DeletedCount
        {
            get => ReadProperty(DeletedCountProperty);
            private set => LoadProperty(DeletedCountProperty, value);
        }

        [Execute]
        private async Task Execute([Inject] IUserDal dal)
        {
            DeletedCount = await dal.DeleteAllFakeUsersAsync();
        }
    }
}
