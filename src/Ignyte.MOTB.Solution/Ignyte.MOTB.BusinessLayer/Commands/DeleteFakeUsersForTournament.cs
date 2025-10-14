using Csla;
using Ignyte.MOTB.DataAccess.Users;

namespace Ignyte.MOTB.BusinessLayer.Commands
{
    [Serializable]
    public class DeleteFakeUsersForTournament : CommandBase<DeleteFakeUsersForTournament>
    {
        public static readonly PropertyInfo<Guid> TournamentKeyProperty = RegisterProperty<Guid>(nameof(TournamentKey));
        public Guid TournamentKey
        {
            get => ReadProperty(TournamentKeyProperty);
            set => LoadProperty(TournamentKeyProperty, value);
        }

        public static readonly PropertyInfo<int> DeletedCountProperty = RegisterProperty<int>(nameof(DeletedCount));
        public int DeletedCount
        {
            get => ReadProperty(DeletedCountProperty);
            private set => LoadProperty(DeletedCountProperty, value);
        }

        [Execute]
        private async Task Execute(Guid tournamentKey, [Inject] IUserDal dal)
        {
            DeletedCount = await dal.DeleteFakeUsersForTournamentAsync(tournamentKey);
        }
    }
}
