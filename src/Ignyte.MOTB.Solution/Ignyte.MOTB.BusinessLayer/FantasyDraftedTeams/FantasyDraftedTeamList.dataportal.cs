using Csla;
using Ignyte.MOTB.DataAccess.FantasyDraftedTeams;

namespace Ignyte.MOTB.BusinessLayer.FantasyDraftedTeams
{
    [Serializable]
    public class FantasyDraftedTeamList : BusinessListBase<FantasyDraftedTeamList, FantasyDraftedTeam>
    {
        [Fetch]
        private async Task FetchAsync(Guid fantasyEntryKey, [Inject] IFantasyDraftedTeamDal fantasyDraftedTeamDal, [Inject] IChildDataPortal<FantasyDraftedTeam> portal)
        {
            using (LoadListMode)
            {
                List<FantasyDraftedTeamDTO> list = await fantasyDraftedTeamDal.FetchListAsync(fantasyEntryKey);

                foreach (var item in list)
                {
                    Add(await portal.FetchChildAsync(item));
                }
            }
        }

        [FetchChild]
        private async Task Child_Fetch(Guid fantasyEntryKey, [Inject] IFantasyDraftedTeamDal fantasyDraftedTeamDal, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<FantasyDraftedTeam>();
                var fantasyDraftedTeamDTOList = await fantasyDraftedTeamDal.FetchListAsync(fantasyEntryKey);
                foreach (var item in fantasyDraftedTeamDTOList)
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
