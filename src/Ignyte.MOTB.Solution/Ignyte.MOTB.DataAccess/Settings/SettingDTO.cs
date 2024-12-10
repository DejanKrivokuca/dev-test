namespace Ignyte.MOTB.DataAccess.Settings
{
    public class SettingDTO
    {
        public Guid? Key { get; set; }
        public string Name { get; set; } = "";
        public string Value { get; set; } = "";
        public string? Description { get; set; }
        public string? CreatedBy { get; set; }
        public string? LastUpdatedBy { get; set; }
    }
}
