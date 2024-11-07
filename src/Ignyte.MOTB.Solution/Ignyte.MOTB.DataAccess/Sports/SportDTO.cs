using System.ComponentModel.DataAnnotations;

namespace Ignyte.MOTB.DataAccess.Sports
{
    public class SportDTO
    {
        public Guid? Key { get; set; }

        [Required] [StringLength(50)] public string Name { get; set; } = "";

        [Required] public bool IsActive { get; set; }
    }
}

