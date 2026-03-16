using Ignyte.MOTB.DataAccess.LogViewer.Query;

namespace Ignyte.MOTB.DataAccess.LogViewer
{
    public interface ILogDal
    {
        List<LogDTO> FetchPaged(LogListQueryPageObject query);
        int FetchPagedTotalCount(LogListQueryPageObject query);
    }
}
