using Ignyte.MOTB.DataAccess.AdministratorDashboards.Query;
using Ignyte.MOTB.DataAccess.Brackets.Models;

namespace Ignyte.MOTB.DataAccess.AdministratorDashboards
{
    public interface IAdministratorDashboardDal
    {
        Task<List<AdministratorDashboardDTO>> FetchAsync();
        List<AdministratorDashboardDTO> Fetch();
    }
}

