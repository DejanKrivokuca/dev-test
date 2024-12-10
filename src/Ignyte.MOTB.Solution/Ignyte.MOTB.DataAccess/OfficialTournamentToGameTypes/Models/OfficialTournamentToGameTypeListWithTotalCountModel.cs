using Ignyte.MOTB.DataAccess.OfficialTournamentToGameTypes;
using Ignyte.MOTB.DataAccess.SharedModels;

namespace Ignyte.MOTB.DataAccess.OfficialTournamentToGameTypes.Models
{
    public class OfficialTournamentToGameTypeListWithTotalCountModel : IModel
    {
        public int TotalCount { get; set; } = 0;

        public List<OfficialTournamentToGameTypeDTO> OfficialTournamentToGameTypeList { get; set; } = [];
    }
}

