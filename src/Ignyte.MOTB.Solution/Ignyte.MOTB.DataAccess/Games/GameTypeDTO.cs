using System.ComponentModel.DataAnnotations;

namespace Ignyte.MOTB.DataAccess.Games
{
    public class GameTypeDTO
    {
        public Guid? Key { get; set; }
        public string Name { get; set; } = "";
    }
}
