using Ignyte.MOTB.DataAccess.GroupToTournamentViews.Model;
using Ignyte.MOTB.DataAccess.GroupToTournamentViews.Query;

namespace Ignyte.MOTB.DataAccess.GroupToTournamentViews
{
    public interface IGroupToTournamentViewDal
    {
        List<GroupToTournamentViewDTO> Fetch();
        Task<List<GroupToTournamentViewDTO>> FetchAsync();

        List<GroupToTournamentViewDTO> Fetch(string nameFilter);
        Task<List<GroupToTournamentViewDTO>> FetchAsync(string nameFilter);
        
        GroupToTournamentViewDTO Fetch(Guid key);
        Task<GroupToTournamentViewDTO> FetchAsync(Guid key);

        GroupToTournamentViewListWithTotalCountModel FetchPaged(GroupToTournamentViewListQueryPageObject groupToTournamentViewListQueryPageObject);
        Task<GroupToTournamentViewListWithTotalCountModel> FetchPagedAsync(GroupToTournamentViewListQueryPageObject groupToTournamentViewListQueryPageObject);

        int FetchPagedTotalCount(GroupToTournamentViewListQueryPageObject groupToTournamentViewListQueryPageObject);
        Task<int> FetchPagedTotalCountAsync(GroupToTournamentViewListQueryPageObject groupToTournamentViewListQueryPageObject);
    }
}

