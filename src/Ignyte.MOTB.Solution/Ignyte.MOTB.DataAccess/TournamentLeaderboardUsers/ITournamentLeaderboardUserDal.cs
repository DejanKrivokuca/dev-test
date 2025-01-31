namespace Ignyte.MOTB.DataAccess.TournamentLeaderboardUsers
{
    public interface ITournamentLeaderboardUserDal
    {
        List<TournamentLeaderboardUserDTO> FetchTopTenUsers(Guid tournamentId);
    }
}
