using Csla;
using Ignyte.MOTB.DataAccess.Settings.Query;
using Ignyte.MOTB.DataAccess.TournamentToTeams.Query;

namespace Ignyte.MOTB.BusinessLayer.Criteria;

[Serializable]
public class TournamentToTeamListQueryPageObjectCriteria : CriteriaBase<TournamentToTeamListQueryPageObjectCriteria>
{
    public TournamentToTeamListQueryPageObject? TournamentToTeamListQueryPageObject { get; private set; }

    // Parameterless constructor for serialization
    public TournamentToTeamListQueryPageObjectCriteria()
    { }

    public TournamentToTeamListQueryPageObjectCriteria(TournamentToTeamListQueryPageObject tournamentToTeamListQueryPageObject)
    {
        TournamentToTeamListQueryPageObject = tournamentToTeamListQueryPageObject ?? throw new ArgumentNullException(nameof(tournamentToTeamListQueryPageObject)); ;
    }
}
