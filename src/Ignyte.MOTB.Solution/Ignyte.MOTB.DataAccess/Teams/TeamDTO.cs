using System.ComponentModel.DataAnnotations;

namespace Ignyte.MOTB.DataAccess.Teams
{
    public class TeamDTO
    {
        public Guid? Key { get; set; }
        [Required] [StringLength(100)] public string Name { get; set; } = "";
        [Required] [StringLength(25)] public string ShortName { get; set; } = "";
    }
}

