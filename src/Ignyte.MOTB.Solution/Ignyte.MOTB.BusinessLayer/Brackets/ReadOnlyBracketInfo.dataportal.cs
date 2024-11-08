using Csla;
using Ignyte.MOTB.DataAccess.Brackets;

namespace Ignyte.MOTB.BusinessLayer.Brackets
{
    public partial class ReadOnlyBracketInfo 
    {
        [FetchChild]
        private void Fetch(BracketDTO data)
        {
            Key = data.Key;
            DateTimeCreated = data.DateTimeCreated;
            DateTimeUpdated = data.DateTimeUpdated;
            IsCompleted = data.IsCompleted;
        }
    }
}

