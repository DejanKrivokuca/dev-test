using Csla;
using Ignyte.MOTB.DataAccess.Entries.FantasyEntries;
using Ignyte.MOTB.DataAccess.FantasyEntries;

namespace Ignyte.MOTB.BusinessLayer.FantasyEntries;

public partial class ReadOnlyFantasyEntryInfo
{
    [FetchChild]
    private void Fetch(FantasyEntryDTO data)
    {
        Key = data.Key;
        Name = data.Name;

        TIdentityUserId = data.TIdentityUserId;
        TOfficialTournamentToGameTypeKey = data.TOfficialTournamentToGameTypeKey;
        TGroupToTournamentKey = data.TGroupToTournamentKey;
        DateTimeEntered = data.DateTimeEntered;
        DateTimeUpdated = data.DateTimeUpdated;
    }
}
