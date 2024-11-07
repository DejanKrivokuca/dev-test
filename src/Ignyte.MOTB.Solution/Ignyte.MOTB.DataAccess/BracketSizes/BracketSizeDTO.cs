using System.ComponentModel.DataAnnotations;

namespace Ignyte.MOTB.DataAccess.BracketSizes
{
    public class BracketSizeDTO
    {
        public Guid? Key { get; set; }

        [Required]
        public int Size { get; set; }
    }
}

