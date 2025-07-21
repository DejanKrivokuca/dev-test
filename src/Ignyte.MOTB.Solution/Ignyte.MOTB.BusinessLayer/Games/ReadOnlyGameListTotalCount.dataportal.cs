using System.Text.Json;
using Csla;
using Ignyte.MOTB.BusinessLayer.Criteria;
using Ignyte.MOTB.DataAccess.Games;
using Ignyte.MOTB.DataAccess.Games.Query;

namespace Ignyte.MOTB.BusinessLayer.Games;

public partial class ReadOnlyGameListTotalCount
{
    [Fetch]
    private void Fetch(GameListQueryPageObjectCriteria criteria, [Inject] IGameDal dal)
    {
        if (criteria.GameListQueryPageObject == null) return;
        TotalCount = dal.FetchPagedTotalCount(criteria.GameListQueryPageObject);
    }

    [Fetch]
    private void Fetch(string jsonData, [Inject] IGameDal dal)
    {
        var myData = JsonSerializer.Deserialize<GameListQueryPageObject>(jsonData);
        if (myData == null) return;
        TotalCount = dal.FetchPagedTotalCount(myData);
    }
}
