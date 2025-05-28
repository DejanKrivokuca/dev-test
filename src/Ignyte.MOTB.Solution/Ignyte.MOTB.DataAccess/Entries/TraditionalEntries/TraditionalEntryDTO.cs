using Ignyte.MOTB.DataAccess.Games;
using Ignyte.MOTB.DataAccess.SharedModels;

namespace Ignyte.MOTB.DataAccess.Entries.TraditionalEntries
{
    public class TraditionalEntryDTO: BaseDTO
    {
        public TraditionalEntryDTO()
        {
            this.GameList = new List<GameDTO>();
        }

        public Guid? Key { get; set; }
        public Guid TIdentityUserId { get; set; }
        public Guid? AccessUserId { get; set; }
        public Guid TBracketKey { get; set; }
        public Guid? TOfficialTournamentToGameTypeKey { get; set; }
        public Guid? TGroupToTournamentKey { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime DateTimeEntered { get; set; }
        public DateTime? DateTimeUpdated { get; set; }
        public string AccessUserRole { get; set; } = string.Empty;
        public List<GameDTO> GameList { get; set; }
    }
}
