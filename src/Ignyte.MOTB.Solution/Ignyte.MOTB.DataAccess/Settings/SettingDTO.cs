namespace Ignyte.MOTB.DataAccess.Settings
{
    public class SettingDTO
    {
        public Guid? Key { get; set; }
        public string Name { get; set; } = "";
        public string Value { get; set; } = "";
        public string? Description { get; set; }
    }
}
