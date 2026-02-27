using System.ComponentModel.DataAnnotations;
using Csla;

namespace Ignyte.MOTB.BusinessLayer.Conferences
{
    [Serializable]
    public partial class ReadOnlyConferenceInfo : ReadOnlyBase<ReadOnlyConferenceInfo>
    {
        public static readonly PropertyInfo<Guid> KeyProperty = RegisterProperty<Guid>(c => c.Key);
        public Guid? Key
        {
            get => GetProperty(KeyProperty);
            private set => LoadProperty(KeyProperty, value);
        }

        public static readonly PropertyInfo<Guid> TSportKeyProperty = RegisterProperty<Guid>(c => c.TSportKey);
        [Required]
        public Guid? TSportKey
        {
            get => GetProperty(TSportKeyProperty);
            private set => LoadProperty(TSportKeyProperty, value);
        }

        public static readonly PropertyInfo<string> NameProperty = RegisterProperty<string>(c => c.Name);
        [Required]
        public string Name
        {
            get => GetProperty(NameProperty);
            private set => LoadProperty(NameProperty, value);
        }

        public static readonly PropertyInfo<string> AbbreviationProperty = RegisterProperty<string>(c => c.Abbreviation);
        [Required]
        public string Abbreviation
        {
            get => GetProperty(AbbreviationProperty);
            private set => LoadProperty(AbbreviationProperty, value);
        }

        public static readonly PropertyInfo<string> CategoryProperty = RegisterProperty<string>(c => c.Category);
        [Required]
        public string Category
        {
            get => GetProperty(CategoryProperty);
            private set => LoadProperty(CategoryProperty, value);
        }
    }
}
