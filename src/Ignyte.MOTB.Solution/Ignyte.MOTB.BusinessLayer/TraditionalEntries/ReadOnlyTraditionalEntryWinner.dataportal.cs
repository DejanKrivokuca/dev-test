using Csla;

namespace Ignyte.MOTB.BusinessLayer.TraditionalEntries;

public partial class ReadOnlyTraditionalEntryWinner
{
    [FetchChild]
    private void Fetch((Guid WinnerTeamKey, string WinnerTeamName) data)
    {
        WinnerTeamKey = data.WinnerTeamKey;
        WinnerTeamName = data.WinnerTeamName;
    }
}
