using Ignyte.MOTB.DataAccess.TournamentToTeams.Model;
using Ignyte.MOTB.DataAccess.TournamentToTeams.Query;

namespace Ignyte.MOTB.DataAccess.TournamentToTeams
{
    public interface ITournamentToTeamDal
    {
        Task<List<TournamentToTeamDTO>> FetchAsync();
        List<TournamentToTeamDTO> Fetch();

        Task<List<TournamentToTeamDTO>> FetchAsync(string nameFilter);
        List<TournamentToTeamDTO> Fetch(string nameFilter);

        Task<TournamentToTeamListWithTotalCountModel> FetchAsyncPaged(TournamentToTeamListQueryPageObject tournamentToTeamListQueryPageObject);
        TournamentToTeamListWithTotalCountModel FetchPaged(TournamentToTeamListQueryPageObject tournamentToTeamListQueryPageObject);

        Task<int> FetchAsyncPagedTotalCount(TournamentToTeamListQueryPageObject tournamentToTeamListQueryPageObject);
        int FetchPagedTotalCount(TournamentToTeamListQueryPageObject tournamentToTeamListQueryPageObject);

        Task<TournamentToTeamDTO> FetchAsync(Guid key);
        Task<List<TournamentToTeamDTO>> FetchByTournamentKeyAsync(Guid key);
        TournamentToTeamDTO Fetch(Guid key);
        List<TournamentToTeamDTO> FetchByTournamentKey(Guid key);


        Task<TournamentToTeamDTO> InsertAsync(TournamentToTeamDTO tournamentToTeam);
        Task<TournamentToTeamDTO> InsertWithTeamAsync(TournamentToTeamDTO tournamentToTeam);
        Task<TournamentToTeamDTO> UpdateAsync(TournamentToTeamDTO tournamentToTeam);
        Task<TournamentToTeamDTO> UpdateWithTeamAsync(TournamentToTeamDTO tournamentToTeam);
        Task<bool> DeleteAsync(Guid key);

        Task<bool> ExistsAsync(Guid key);

        Task<List<TournamentToTeamDTO>> FetchByMasterBracketAsync(Guid tournamentKey);
    }
}

