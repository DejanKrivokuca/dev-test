using Csla;
using Ignyte.MOTB.DataAccess.Entries.FantasyEntries;
using Ignyte.MOTB.DataAccess.Entries.TraditionalEntries;

namespace Ignyte.MOTB.BusinessLayer.TraditionalEntries;

[Serializable]
public partial class ReadOnlyTraditionalEntryWinnerList() : ReadOnlyListBase<ReadOnlyTraditionalEntryWinnerList, ReadOnlyTraditionalEntryWinner>
{
    [Fetch]
    private void Fetch(Guid traditionalEntryKey, [Inject] ITraditionalEntryDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
    {
        using (LoadListMode)
        {
            var portal = childPortalFactory.GetPortal<ReadOnlyTraditionalEntryWinner>();

            var elementList = dal.FetchWinnersForEntry(traditionalEntryKey);

            foreach (var item in elementList)
                Add(portal.FetchChild(item));
        }
    }
}
