using System.ComponentModel.DataAnnotations;
using Csla;

namespace Ignyte.MOTB.BusinessLayer.BracketSizes
{
    [Serializable]
    public partial class BracketSize : BusinessBase<BracketSize>
    {
        public static readonly PropertyInfo<Guid> KeyProperty = RegisterProperty<Guid>(c => c.Key);

        public Guid? Key
        {
            get => GetProperty(KeyProperty);
            set => SetProperty(KeyProperty, value);
        }

        public static readonly PropertyInfo<int> SizeProperty = RegisterProperty<int>(c => c.Size);
        [Required]
        public int Size
        {
            get => GetProperty(SizeProperty);
            set => SetProperty(SizeProperty, value);
        }

        [Create, RunLocal]
        private void Create()
        {
            Key = Guid.Empty;
            base.Child_Create();
        }
    }
}

