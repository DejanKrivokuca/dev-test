using Csla;
using Ignyte.MOTB.DataAccess.LogViewer;

namespace Ignyte.MOTB.BusinessLayer.LogViewer;

public partial class LogItem
{
    [FetchChild]
    private void Fetch(LogDTO data)
    {
        Id = data.Id;
        Message = data.Message;
        Level = data.Level;
        TimeStamp = data.TimeStamp;
        Exception = data.Exception ?? string.Empty;
        UserId = data.UserId ?? string.Empty;
    }
}
