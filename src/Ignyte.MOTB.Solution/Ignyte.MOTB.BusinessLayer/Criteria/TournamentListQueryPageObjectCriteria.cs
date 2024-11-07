using Csla;
using Ignyte.MOTB.DataAccess.Tournaments.Query;

namespace Ignyte.MOTB.BusinessLayer.Tournaments;

[Serializable]
public class TournamentListQueryPageObjectCriteria : CriteriaBase<TournamentListQueryPageObjectCriteria>
{
    public TournamentListQueryPageObject? TournamentListQueryPageObject { get; private set; }

    // Parameterless constructor for serialization
    public TournamentListQueryPageObjectCriteria()
    { }

    public TournamentListQueryPageObjectCriteria(TournamentListQueryPageObject tournamentListQueryPageObject)
    {
        TournamentListQueryPageObject = tournamentListQueryPageObject ?? throw new ArgumentNullException(nameof(tournamentListQueryPageObject));;
    }
}