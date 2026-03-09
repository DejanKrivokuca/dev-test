using Ignyte.MOTB.DataAccess.SharedModels;
using System.ComponentModel.DataAnnotations;

namespace Ignyte.MOTB.DataAccess.Conferences
{
    public class ConferenceDTO : BaseDTO
    {
        public Guid? Key { get; set; }
        public Guid TSportKey { get; set; }
        [Required][StringLength(100)] public string Name { get; set; } = "";
        [Required][StringLength(20)] public string Abbreviation { get; set; } = "";
        [Required][StringLength(20)] public string Category { get; set; } = "";
        [StringLength(50)] public string DataCollectorId { get; set; } = "";
    }
}
