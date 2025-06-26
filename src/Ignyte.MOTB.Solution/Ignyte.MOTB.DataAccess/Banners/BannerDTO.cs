using Ignyte.MOTB.DataAccess.SharedModels;

namespace Ignyte.MOTB.DataAccess.Banners
{
    public class BannerDTO: BaseDTO
    {
        public Guid? Key { get; set; }
        public string Title { get; set; } = "";
        public string? Description { get; set; }
        public string? ImageUrl { get; set; }
        public string? ButtonText { get; set; }
        public string? ButtonUrl { get; set; }
        public bool IsActive { get; set; } = true;
        public int ViewOrderIndex { get; set; } = 1;
        public string? CSSClass { get; set; }
    }
}

