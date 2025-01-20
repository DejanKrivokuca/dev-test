using Ignyte.MOTB.DataAccess.Leaderboards.Model;
using Ignyte.MOTB.DataAccess.Leaderboards.Query;
using System.Diagnostics.CodeAnalysis;

namespace Ignyte.MOTB.DataAccess.Leaderboards
{
    public interface ILeaderboardDal
    {
        Task<List<LeaderboardDTO>> FetchAsync();
        List<LeaderboardDTO> Fetch();

        Task<List<LeaderboardDTO>> FetchAsync(string nameFilter);
        List<LeaderboardDTO> Fetch(string nameFilter);

        Task<LeaderboardListWithTotalCountModel> FetchAsyncPaged(LeaderboardListQueryPageObject countryListQueryPageObject);
        LeaderboardListWithTotalCountModel FetchPaged(LeaderboardListQueryPageObject countryListQueryPageObject);

        Task<int> FetchAsyncPagedTotalCount(LeaderboardListQueryPageObject countryListQueryPageObject);
        int FetchPagedTotalCount(LeaderboardListQueryPageObject countryListQueryPageObject);

        Task<LeaderboardDTO> FetchAsync(Guid key);
        LeaderboardDTO Fetch(Guid key);

        Task<List<int>> FetchTournamentYearsAsync();
        List<int> FetchTournamentYears();
    }
}
