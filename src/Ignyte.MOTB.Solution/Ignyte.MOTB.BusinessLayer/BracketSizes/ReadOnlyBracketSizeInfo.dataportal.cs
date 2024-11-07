using Csla;
using Ignyte.MOTB.DataAccess.BracketSizes;

namespace Ignyte.MOTB.BusinessLayer.BracketSizes;

public partial class ReadOnlyBracketSizeInfo
{
    [FetchChild]
    private void Fetch(BracketSizeDTO data)
    {
        Key = data.Key;
        Size = data.Size;
    }
}
