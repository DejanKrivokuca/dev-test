using System.ComponentModel.DataAnnotations;
using Csla;

namespace Ignyte.MOTB.BusinessLayer.Conferences
{
    [Serializable]
    public partial class Conference : BusinessBase<Conference>
    {
        public static readonly PropertyInfo<Guid> KeyProperty = RegisterProperty<Guid>(c => c.Key);
        public Guid? Key
        {
            get => GetProperty(KeyProperty);
            set => SetProperty(KeyProperty, value);
        }

        public static readonly PropertyInfo<Guid> TSportKeyProperty = RegisterProperty<Guid>(c => c.TSportKey);
        [Required]
        public Guid TSportKey
        {
            get => GetProperty(TSportKeyProperty);
            set => SetProperty(TSportKeyProperty, value);
        }

        public static readonly PropertyInfo<string> NameProperty = RegisterProperty<string>(c => c.Name);
        [Required]
        public string Name
        {
            get => GetProperty(NameProperty);
            set => SetProperty(NameProperty, value);
        }

        public static readonly PropertyInfo<string> AbbreviationProperty = RegisterProperty<string>(c => c.Abbreviation);
        [Required]
        public string Abbreviation
        {
            get => GetProperty(AbbreviationProperty);
            set => SetProperty(AbbreviationProperty, value);
        }

        public static readonly PropertyInfo<string> CategoryProperty = RegisterProperty<string>(c => c.Category);
        [Required]
        public string Category
        {
            get => GetProperty(CategoryProperty);
            set => SetProperty(CategoryProperty, value);
        }

        public static readonly PropertyInfo<string> DataCollectorIdProperty = RegisterProperty<string>(c => c.DataCollectorId);
        public string DataCollectorId
        {
            get => GetProperty(DataCollectorIdProperty);
            set => SetProperty(DataCollectorIdProperty, value);
        }

        public static readonly PropertyInfo<string> CreatedByProperty = RegisterProperty<string>(c => c.CreatedBy);
        public string CreatedBy
        {
            get => GetProperty(CreatedByProperty);
            set => SetProperty(CreatedByProperty, value);
        }

        public static readonly PropertyInfo<string> LastUpdatedByProperty = RegisterProperty<string>(c => c.LastUpdatedBy);
        public string LastUpdatedBy
        {
            get => GetProperty(LastUpdatedByProperty);
            set => SetProperty(LastUpdatedByProperty, value);
        }

        [Create, RunLocal]
        private void Create()
        {
            Key = Guid.Empty;
            base.Child_Create();
        }
    }
}
