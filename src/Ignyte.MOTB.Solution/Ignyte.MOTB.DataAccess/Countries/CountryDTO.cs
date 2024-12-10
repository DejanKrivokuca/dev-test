namespace Ignyte.MOTB.DataAccess.Countries
{
    public class CountryDTO
    {
        public Guid? Key { get; set; }
        public string Name { get; set; } = "";
        public string Code { get; set; } = "";
        public string? PhoneCode { get; set; }
        public string? CreatedBy { get; set; }
        public string? LastUpdatedBy { get; set; }
    }
}
