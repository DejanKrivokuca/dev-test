using Csla;
using Ignyte.MOTB.DataAccess.Games;

namespace Ignyte.MOTB.BusinessLayer.Games
{
    [Serializable]
    public class GameList : BusinessListBase<GameList, Game>
    {
        [Fetch]
        private async Task FetchAsync(Guid bracketKey, [Inject] IGameDal gameDal, [Inject] IChildDataPortal<Game> portal)
        {
            using (LoadListMode)
            {
                List<GameDTO> list = await gameDal.FetchListAsync(bracketKey);
                
                foreach (var item in list)
                {
                    Add(await portal.FetchChildAsync(item));
                }
            }
        }

        [Update]
        private void Update()
        {
            using (LoadListMode)
            {
                Child_Update();
            }
        }
    }
}
