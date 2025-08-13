using Csla;

namespace Ignyte.MOTB.BusinessLayer.FantasyEntries;

public partial class ReadOnlyFantasyEntryWinner
{
    [FetchChild]
    private void Fetch((Guid WinnerTeamKey, string WinnerTeamName) data)
    {
        WinnerTeamKey = data.WinnerTeamKey;
        WinnerTeamName = data.WinnerTeamName;
    }
}
