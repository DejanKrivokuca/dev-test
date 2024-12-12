using Ignyte.MOTB.DataAccess.SharedModels;

namespace Ignyte.MOTB.DataAccess.Settings
{
    public class SettingDTO: BaseDTO
    {
        public Guid? Key { get; set; }
        public string Name { get; set; } = "";
        public string Value { get; set; } = "";
        public string? Description { get; set; }
    }
}
