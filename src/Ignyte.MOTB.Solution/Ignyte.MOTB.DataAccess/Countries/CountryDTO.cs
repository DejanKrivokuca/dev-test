using Ignyte.MOTB.DataAccess.SharedModels;

namespace Ignyte.MOTB.DataAccess.Countries
{
    public class CountryDTO: BaseDTO
    {
        public Guid? Key { get; set; }
        public string Name { get; set; } = "";
        public string Code { get; set; } = "";
        public string? PhoneCode { get; set; }
    }
}
