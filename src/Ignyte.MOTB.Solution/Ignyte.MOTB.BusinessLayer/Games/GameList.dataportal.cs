using Csla;
using Ignyte.MOTB.DataAccess.Games;
using Ignyte.MOTB.DataAccess.Games.Query;
using System.Text.Json;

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

        [Fetch]
        private void Fetch(string jsonData, string emptyElement, [Inject] IGameDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {

            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<Game>();
                // Deserialize the JSON data
                var myData = JsonSerializer.Deserialize<GameListQueryPageObject>(jsonData);
                if (myData == null) return;
                var entryListWithTotalCountModel = dal.FetchPaged(myData);

                foreach (var item in entryListWithTotalCountModel.GameList)
                    Add(portal.FetchChild(item));
            }
        }

        [FetchChild]
        private async Task Child_Fetch(Guid bracketKey, [Inject] IGameDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<Game>();
                var gameDTOList = await dal.FetchListAsync(bracketKey);
                foreach (var item in gameDTOList)
                    Add(portal.FetchChild(item));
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
