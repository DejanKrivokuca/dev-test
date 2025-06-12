using Csla;
using Ignyte.MOTB.DataAccess.GroupToTournaments;
using Ignyte.MOTB.DataAccess.GroupToTournaments.Query;

namespace Ignyte.MOTB.BusinessLayer.Groups
{
    public partial class GroupJoinOfficial
    {
        [Create]
        private void Create()
        {
            GroupKey = Guid.Empty;
            base.Child_Create();
        }

        [FetchChild]
        private void Fetch(GroupToTournamentDTO data)
        {
            GroupKey = data.TGroupKey;
            TournamentName = data.TournamentName;
        }

        [Fetch]
        private async Task Fetch(Guid tournamentId, [Inject] IGroupToTournamentDal dalGroupToTournament)
        {
            var filter = new GroupToTournamentListQueryPageObject()
            {
                TournamentKeySearchTerm = tournamentId,
                GroupIsOfficialSearchTerm = true,
                SortBy = String.Empty
            };

            var officialGroupToTournament = (await dalGroupToTournament.FetchPaged(filter)).GroupToTournamentList.FirstOrDefault();

            using (BypassPropertyChecks)
            {
                //Csla.Data.DataMapper.Map(officialGroupToTournament, this);
                this.GroupKey = officialGroupToTournament != null ? officialGroupToTournament.TGroupKey : Guid.Empty;
                this.TournamentName = officialGroupToTournament != null ? officialGroupToTournament.TournamentName : String.Empty;
            }

            BusinessRules.CheckRules();
        }
    }
}
