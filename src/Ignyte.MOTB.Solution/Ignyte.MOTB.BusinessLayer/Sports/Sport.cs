using System.ComponentModel.DataAnnotations;
using Csla;

namespace Ignyte.MOTB.BusinessLayer.Sports
{
    [Serializable]
    public partial class Sport : BusinessBase<Sport>
    {
        public static readonly PropertyInfo<Guid> KeyProperty = RegisterProperty<Guid>(c => c.Key);

        public Guid? Key
        {
            get => GetProperty(KeyProperty);
            set => SetProperty(KeyProperty, value);
        }

        public static readonly PropertyInfo<string> NameProperty = RegisterProperty<string>(c => c.Name);
        [Required]
        public string Name
        {
            get => GetProperty(NameProperty);
            set => SetProperty(NameProperty, value);
        }

        public static readonly PropertyInfo<bool> IsActiveProperty = RegisterProperty<bool>(c => c.IsActive);
        [Required]
        public bool IsActive
        {
            get => GetProperty(IsActiveProperty);
            set => SetProperty(IsActiveProperty, value);
        }

        [Create, RunLocal]
        private void Create()
        {
            Key = Guid.Empty;
            base.Child_Create();
        }
    }
}

