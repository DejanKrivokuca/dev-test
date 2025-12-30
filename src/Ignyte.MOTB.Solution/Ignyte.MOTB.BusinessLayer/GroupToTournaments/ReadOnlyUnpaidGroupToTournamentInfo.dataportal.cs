using Csla;
using Ignyte.MOTB.DataAccess.GroupToTournaments;

namespace Ignyte.MOTB.BusinessLayer.GroupToTournaments;

public partial class ReadOnlyUnpaidGroupToTournamentInfo
{
    [FetchChild]
    private void Fetch(UnpaidGroupToTournamentDTO data)
    {
        ExistingGTTKey = data.ExistingGTTKey;
        TournamentKey = data.TournamentKey;
        GameTypeKey = data.GameTypeKey;
        MaxEntriesPerPlayer = data.MaxEntriesPerPlayer ?? 1;
    }
}
