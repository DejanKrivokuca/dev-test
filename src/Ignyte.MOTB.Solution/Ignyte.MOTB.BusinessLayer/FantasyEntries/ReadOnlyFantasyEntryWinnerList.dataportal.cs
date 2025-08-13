using System.Text.Json;
using Csla;
using Ignyte.MOTB.BusinessLayer.Criteria;
using Ignyte.MOTB.DataAccess.Entries.FantasyEntries;
using Ignyte.MOTB.DataAccess.FantasyEntries.Query;

namespace Ignyte.MOTB.BusinessLayer.FantasyEntries;

[Serializable]
public partial class ReadOnlyFantasyEntryWinnerList() : ReadOnlyListBase<ReadOnlyFantasyEntryWinnerList, ReadOnlyFantasyEntryWinner>
{
    [Fetch]
    private void Fetch(Guid fantasyEntryKey, [Inject] IFantasyEntryDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
    {
        using (LoadListMode)
        {
            var portal = childPortalFactory.GetPortal<ReadOnlyFantasyEntryWinner>();

            var elementList = dal.FetchWinnersForEntry(fantasyEntryKey);

            foreach (var item in elementList)
                Add(portal.FetchChild(item));
        }
    }
}
