using Csla;
using Ignyte.MOTB.BusinessLayer.TournamentToTeams;
using Ignyte.MOTB.DataAccess.Entries.TraditionalEntry;
using Ignyte.MOTB.DataAccess.Games;
using Ignyte.MOTB.DataAccess.TournamentToTeams;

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
