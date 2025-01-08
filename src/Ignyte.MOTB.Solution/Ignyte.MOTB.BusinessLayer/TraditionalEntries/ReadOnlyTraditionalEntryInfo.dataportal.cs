using Csla;
using Ignyte.MOTB.DataAccess.Entries.TraditionalEntries;

namespace Ignyte.MOTB.BusinessLayer.TraditionalEntries;

public partial class ReadOnlyTraditionalEntryInfo
{
    [FetchChild]
    private void Fetch(TraditionalEntryDTO data)
    {
        Key = data.Key;
        Name = data.Name;
        TIdentityUserId = data.TIdentityUserId;
        TBracketKey = data.TBracketKey;
        TOfficialTournamentToGameTypeKey = data.TOfficialTournamentToGameTypeKey;
        TGroupToTournamentKey = data.TGroupToTournamentKey;
        DateTimeEntered = data.DateTimeEntered;
        DateTimeUpdated = data.DateTimeUpdated;
    }
}
