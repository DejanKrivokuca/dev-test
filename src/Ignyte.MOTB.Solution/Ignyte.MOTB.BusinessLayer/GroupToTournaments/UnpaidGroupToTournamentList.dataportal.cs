using Csla;
using Ignyte.MOTB.DataAccess.Groups;
using Ignyte.MOTB.DataAccess.GroupToTournaments;

namespace Ignyte.MOTB.BusinessLayer.GroupToTournaments
{
    /// <summary>
    /// Read-only list of unpaid GroupToTournament entries.
    /// Used when switching from Free to PerTournamentPerGameTypeFee payment.
    /// </summary>
    [Serializable]
    public class UnpaidGroupToTournamentList : ReadOnlyListBase<UnpaidGroupToTournamentList, ReadOnlyUnpaidGroupToTournamentInfo>
    {
        [FetchChild]
        private async Task Child_Fetch(Guid groupId, [Inject] IGroupDal groupDal, [Inject] IChildDataPortal<ReadOnlyUnpaidGroupToTournamentInfo> portal)
        {
            using (LoadListMode)
            {
                List<UnpaidGroupToTournamentDTO> list = await groupDal.FetchUnpaidListByGroupIdAsync(groupId);

                foreach (var item in list)
                {
                    Add(portal.FetchChild(item));
                }
            }
        }
    }
}
