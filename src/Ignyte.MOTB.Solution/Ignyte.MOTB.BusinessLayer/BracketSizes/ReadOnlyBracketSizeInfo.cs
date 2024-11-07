using System.ComponentModel.DataAnnotations;
using Csla;

namespace Ignyte.MOTB.BusinessLayer.BracketSizes
{
    [Serializable]
    public partial class ReadOnlyBracketSizeInfo : ReadOnlyBase<ReadOnlyBracketSizeInfo>
    {
        public static readonly PropertyInfo<Guid> KeyProperty = RegisterProperty<Guid>(c => c.Key);

        public Guid? Key
        {
            get => GetProperty(KeyProperty);
            private set => LoadProperty(KeyProperty, value);
        }

        public static readonly PropertyInfo<int> SizeProperty = RegisterProperty<int>(c => c.Size);
        [Required]
        public int Size
        {
            get => GetProperty(SizeProperty);
            private set => LoadProperty(SizeProperty, value);
        }

    }
}

