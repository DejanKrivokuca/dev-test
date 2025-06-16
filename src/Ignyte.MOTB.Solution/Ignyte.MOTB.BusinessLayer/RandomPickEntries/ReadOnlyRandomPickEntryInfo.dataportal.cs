using Csla;
using Ignyte.MOTB.DataAccess.RandomPickEntries;

namespace Ignyte.MOTB.BusinessLayer.RandomPickEntries;

public partial class ReadOnlyRandomPickEntryInfo
{
    [FetchChild]
    private void Fetch(RandomPickEntryDTO data)
    {
        Key = data.Key;
        Name = data.Name;
        TGroupToTournamentKey = data.TGroupToTournamentKey;
        TIdentityUserId = data.TIdentityUserId;
        TOfficialTournamentToGameTypeKey = data.TOfficialTournamentToGameTypeKey;
        TTeamKey = data.TTeamKey;
        DateTimeEntered = data.DateTimeEntered;
        TeamName = data.TeamName;
    }
}
