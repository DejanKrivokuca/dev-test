using Ignyte.MOTB.DataAccess.Teams.Models;
using Ignyte.MOTB.DataAccess.Teams.Query;

namespace Ignyte.MOTB.DataAccess.Teams
{
    public interface ITeamDal
    {
        Task<List<TeamDTO>> FetchAsync();
        List<TeamDTO> Fetch();

        Task<List<TeamDTO>> FetchAsync(string nameFilter);
        List<TeamDTO> Fetch(string nameFilter);

        Task<TeamListWithTotalCountModel> FetchPagedAsync(TeamListQueryPageObject teamListQueryPageObject);
        TeamListWithTotalCountModel FetchPaged(TeamListQueryPageObject teamListQueryPageObject);

        Task<int> FetchPagedTotalCountAsync(TeamListQueryPageObject teamListQueryPageObject);
        int FetchPagedTotalCount(TeamListQueryPageObject teamListQueryPageObject);

        Task<TeamDTO> FetchAsync(Guid key);
        TeamDTO Fetch(Guid key);

        Task<TeamDTO> InsertAsync(TeamDTO team);
        Task<TeamDTO> UpdateAsync(TeamDTO team);
        Task<bool> DeleteAsync(Guid key);

        Task<bool> ExistsAsync(Guid key);

        Task<bool> SwapTeamInTournamentAsync(Guid tournamentKey, Guid oldTeamKey, Guid newTeamKey);
    }
}

