using Ignyte.MOTB.DataAccess.Games.Model;
using Ignyte.MOTB.DataAccess.Games.Query;

namespace Ignyte.MOTB.DataAccess.Games
{
    public interface IGameDal
    {
        public Task<GameDTO> FetchAsync(Guid Key);

        public Task<List<GameDTO>> FetchListAsync(Guid bracketKey);
        
        GameListWithTotalCountModel FetchPaged(GameListQueryPageObject gameListQueryPageObject);
        Task<GameListWithTotalCountModel> FetchPagedAsync(GameListQueryPageObject gameListQueryPageObject);

        int FetchPagedTotalCount(GameListQueryPageObject gameListQueryPageObject);
        Task<int> FetchPagedTotalCountAsync(GameListQueryPageObject gameListQueryPageObject);
        
        public Task<GameDTO> UpdateAsync(GameDTO gameDTO);
        public Task<GameDTO> InsertAsync(GameDTO gameDTO);
        public Task<bool> DeleteAsync(Guid key);
    }
}
