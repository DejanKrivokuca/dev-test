using Ignyte.MOTB.DataAccess.SharedModels;
using System.ComponentModel.DataAnnotations;

namespace Ignyte.MOTB.DataAccess.Teams
{
    public class TeamDTO: BaseDTO
    {
        public Guid? Key { get; set; }
        [Required] [StringLength(100)] public string Name { get; set; } = "";
        [Required] [StringLength(25)] public string ShortName { get; set; } = "";
        [Required] [StringLength(100)] public string? Icon { get; set; } = "";
        [StringLength(50)] public string DataCollectorId { get; set; } = "";
    }
}

