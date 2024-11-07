using System.ComponentModel.DataAnnotations;
using Csla;

namespace Ignyte.MOTB.BusinessLayer.Sports
{
    [Serializable]
    public partial class ReadOnlySportInfo : ReadOnlyBase<ReadOnlySportInfo>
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

        public static readonly PropertyInfo<bool> IsActiveProperty = RegisterProperty<bool>(c => c.IsActive);
        [Required]
        public bool IsActive
        {
            get => GetProperty(IsActiveProperty);
            private set => LoadProperty(IsActiveProperty, value);
        }

    }
}

