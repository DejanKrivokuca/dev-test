using Ignyte.MOTB.DataAccess.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ignyte.MOTB.DataAccess.Games
{
    public interface IGameDal
    {
        public Task<GameDTO> FetchAsync(Guid Key);

        public Task<List<GameDTO>> FetchListAsync(Guid bracketKey);
        
        public Task<GameDTO> UpdateAsync(GameDTO gameDTO);

        public Task<GameDTO> InsertAsync(GameDTO gameDTO);

        public Task<bool> DeleteAsync(Guid key);
    }
}
