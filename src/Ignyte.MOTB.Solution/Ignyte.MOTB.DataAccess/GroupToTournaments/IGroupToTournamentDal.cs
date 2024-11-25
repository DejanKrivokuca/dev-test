using Ignyte.MOTB.DataAccess.Groups;
using Ignyte.MOTB.DataAccess.GroupToTournaments.Models;

namespace Ignyte.MOTB.DataAccess.GroupToTournaments
{
    public interface IGroupToTournamentDal
    {
        Task<GroupToTournamentDTO> InsertAsync(GroupToTournamentDTO groupToTournament);
    }
}
