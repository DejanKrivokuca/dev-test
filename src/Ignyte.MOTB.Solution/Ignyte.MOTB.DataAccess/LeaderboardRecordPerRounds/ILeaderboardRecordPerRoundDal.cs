using Ignyte.MOTB.DataAccess.LeaderboardRecordPerRounds.Model;
using Ignyte.MOTB.DataAccess.LeaderboardRecordPerRounds.Query;
using Ignyte.MOTB.DataAccess.LeaderboardRecordPerRounds;

namespace Ignyte.MOTB.DataAccess.LeaderboardRecordPerRounds
{
    public interface ILeaderboardRecordPerRoundDal
    {
        List<LeaderboardRecordPerRoundDTO> Fetch();
        Task<List<LeaderboardRecordPerRoundDTO>> FetchAsync();

        List<LeaderboardRecordPerRoundDTO> Fetch(string nameFilter);
        Task<List<LeaderboardRecordPerRoundDTO>> FetchAsync(string nameFilter);

        LeaderboardRecordPerRoundDTO Fetch(Guid key);
        Task<LeaderboardRecordPerRoundDTO> FetchAsync(Guid key);

        LeaderboardRecordPerRoundListWithTotalCountModel FetchPaged(LeaderboardRecordPerRoundListQueryPageObject leaderboardRecordPerRoundListQueryPageObject);
        Task<LeaderboardRecordPerRoundListWithTotalCountModel> FetchPagedAsync(LeaderboardRecordPerRoundListQueryPageObject leaderboardRecordPerRoundListQueryPageObject);

        int FetchPagedTotalCount(LeaderboardRecordPerRoundListQueryPageObject leaderboardRecordPerRoundListQueryPageObject);
        Task<int> FetchPagedTotalCountAsync(LeaderboardRecordPerRoundListQueryPageObject leaderboardRecordPerRoundListQueryPageObject);

        //Task<LeaderboardRecordPerRoundDTO> InsertAsync(LeaderboardRecordPerRoundDTO leaderboardRecordPerRound);
        //Task<LeaderboardRecordPerRoundDTO> UpdateAsync(LeaderboardRecordPerRoundDTO leaderboardRecordPerRound);
        //Task<bool> DeleteAsync(Guid key);
    }
}

