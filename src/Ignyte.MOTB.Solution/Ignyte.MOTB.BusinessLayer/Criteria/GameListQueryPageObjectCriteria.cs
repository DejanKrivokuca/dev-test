using Csla;
using Ignyte.MOTB.DataAccess.Games.Query;

namespace Ignyte.MOTB.BusinessLayer.Criteria;

[Serializable]
public class GameListQueryPageObjectCriteria : CriteriaBase<GameListQueryPageObjectCriteria>
{
    public GameListQueryPageObject? GameListQueryPageObject { get; private set; }

    // Parameterless constructor for serialization
    public GameListQueryPageObjectCriteria()
    { }

    public GameListQueryPageObjectCriteria(GameListQueryPageObject gameListQueryPageObject)
    {
        GameListQueryPageObject = gameListQueryPageObject ?? throw new ArgumentNullException(nameof(gameListQueryPageObject)); ;
    }
}
