using Ignyte.MOTB.DataAccess.Tournaments.Models;
using Ignyte.MOTB.DataAccess.Tournaments.Query;

namespace Ignyte.MOTB.DataAccess.Tournaments
{
    public interface ITournamentDal
    {
        Task<List<TournamentDTO>> FetchAsync();
        List<TournamentDTO> Fetch();

        Task<List<TournamentDTO>> FetchAsync(string nameFilter);
        List<TournamentDTO> Fetch(string nameFilter);

        Task<TournamentListWithTotalCountModel> FetchPagedAsync(TournamentListQueryPageObject tournamentListQueryPageObject);
        TournamentListWithTotalCountModel FetchPaged(TournamentListQueryPageObject tournamentListQueryPageObject);
        
        Task<int> FetchPagedTotalCountAsync(TournamentListQueryPageObject tournamentListQueryPageObject);
        int FetchPagedTotalCount(TournamentListQueryPageObject tournamentListQueryPageObject);

        Task<TournamentDTO> FetchAsync(Guid key);
        TournamentDTO Fetch(Guid key);

        Task<TournamentDTO> InsertAsync(TournamentDTO tournament);
        Task<TournamentDTO> UpdateAsync(TournamentDTO tournament);
        Task<bool> DeleteAsync(Guid key);
    }
}
