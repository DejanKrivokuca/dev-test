using Csla;
using Ignyte.MOTB.DataAccess.Conferences;

namespace Ignyte.MOTB.BusinessLayer.Conferences;

public partial class ReadOnlyConferenceInfo
{
    [FetchChild]
    private void Fetch(ConferenceDTO data)
    {
        Key = data.Key;
        TSportKey = data.TSportKey;
        Name = data.Name;
        Abbreviation = data.Abbreviation;
        Category = data.Category;
    }
}
