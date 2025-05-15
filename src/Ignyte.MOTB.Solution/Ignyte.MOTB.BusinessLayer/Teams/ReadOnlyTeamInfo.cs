using System.ComponentModel.DataAnnotations;
using Csla;

namespace Ignyte.MOTB.BusinessLayer.Teams
{
    [Serializable]
    public partial class ReadOnlyTeamInfo : ReadOnlyBase<ReadOnlyTeamInfo>
    {
        public static readonly PropertyInfo<Guid> KeyProperty = RegisterProperty<Guid>(c => c.Key);

        public Guid? Key
        {
            get => GetProperty(KeyProperty);
            private set => LoadProperty(KeyProperty, value);
        }

        public static readonly PropertyInfo<string> NameProperty = RegisterProperty<string>(c => c.Name);

        [Required]
        public string Name
        {
            get => GetProperty(NameProperty);
            private set => LoadProperty(NameProperty, value);
        }
        
        public static readonly PropertyInfo<string> ShortNameProperty = RegisterProperty<string>(c => c.ShortName, friendlyName: "Short name");

        [Required]
        public string ShortName
        {
            get => GetProperty(ShortNameProperty);
            private set => LoadProperty(ShortNameProperty, value);
        }

        public static readonly PropertyInfo<string?> IconProperty = RegisterProperty<string?>(c => c.Icon);
        public string? Icon
        {
            get => GetProperty(IconProperty);
            private set => LoadProperty(IconProperty, value);
        }
    }
}

