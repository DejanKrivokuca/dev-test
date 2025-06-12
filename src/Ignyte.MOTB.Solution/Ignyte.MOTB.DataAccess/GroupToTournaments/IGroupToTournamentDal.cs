using Ignyte.MOTB.DataAccess.Groups;
using Ignyte.MOTB.DataAccess.GroupToTournaments.Models;
using Ignyte.MOTB.DataAccess.GroupToTournaments.Query;
using Ignyte.MOTB.DataAccess.Tournaments;

namespace Ignyte.MOTB.DataAccess.GroupToTournaments
{
    public interface IGroupToTournamentDal
    {
        List<GroupToTournamentDTO> Fetch();
        Task<List<GroupToTournamentDTO>> FetchAsync(string nameFilter);
        Task<List<GroupToTournamentDTO?>> FetchByGroupId(Guid groupId);

        Task<GroupToTournamentDTO> InsertAsync(GroupToTournamentDTO groupToTournament);
        Task<GroupToTournamentDTO> UpdateAsync(GroupToTournamentDTO groupToTournament);
        Task<GroupToTournamentDTO> InsertGroupToTournamentAsync(GroupToTournamentDTO groupToTournament);
        List<GroupToTournamentDTO> Fetch(string nameFilter);
        Task<GroupToTournamentListWithTotalCountModel> FetchPagedPublic(GroupToTournamentListQueryPageObject GroupToTournamentListQueryPageObject);
        Task<GroupToTournamentListWithTotalCountModel> FetchPaged(GroupToTournamentListQueryPageObject GroupToTournamentListQueryPageObject);
        GroupToTournamentDTO Fetch(Guid key);
        int FetchPagedTotalCount(GroupToTournamentListQueryPageObject GroupToTournamentListQueryPageObject);
        Task<int> FetchAsyncPagedTotalCount(GroupToTournamentListQueryPageObject GroupToTournamentListQueryPageObject);


    }
}
