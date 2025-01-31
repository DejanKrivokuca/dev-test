namespace Ignyte.MOTB.DataAccess.TournamentGameScores
{
    public interface ITournamentGameScoreDal
    {
        List<TournamentGameScoreDTO> FetchTournamentGameScores(Guid tournamentId);
    }
}
