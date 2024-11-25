using Ignyte.MOTB.DataAccess.Games;

namespace Ignyte.MOTB.DataAccess.Games
{
    public interface IGameTypeDal
    {
        Task<List<GameTypeDTO>> FetchAsync();
        List<GameTypeDTO> Fetch();

        Task<List<GameTypeDTO>> FetchAsync(string nameFilter);
        List<GameTypeDTO> Fetch(string nameFilter);

        Task<GameTypeDTO> FetchAsync(Guid key);
        GameTypeDTO Fetch(Guid key);
    }
}
