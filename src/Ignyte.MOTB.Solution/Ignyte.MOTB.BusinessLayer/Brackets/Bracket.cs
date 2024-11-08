using System.ComponentModel.DataAnnotations;
using Csla;
using Ignyte.MOTB.DataAccess.Brackets;

namespace Ignyte.MOTB.BusinessLayer.Brackets
{
    [Serializable]
    public partial class Bracket : BusinessBase<Bracket>
    {
        public static readonly PropertyInfo<Guid> KeyProperty = RegisterProperty<Guid>(c => c.Key);

        public Guid? Key
        {
            get => GetProperty(KeyProperty);
            set => SetProperty(KeyProperty, value);
        }

        public static readonly PropertyInfo<DateTime> DateTimeCreatedProperty = RegisterProperty<DateTime>(c => c.DateTimeCreated);

        [Required]
        public DateTime? DateTimeCreated
        {
            get => GetProperty(DateTimeCreatedProperty);
            set => SetProperty(DateTimeCreatedProperty, value);
        }

        public static readonly PropertyInfo<DateTime>? DateTimeUpdatedProperty = RegisterProperty<DateTime>(c => c.DateTimeUpdated);

        public DateTime? DateTimeUpdated
        {
            get => GetProperty(DateTimeUpdatedProperty);
            set => SetProperty(DateTimeUpdatedProperty, value);
        }

        public static readonly PropertyInfo<bool> IsCompletedProperty = RegisterProperty<bool>(c => c.IsCompleted);

        [Required]
        public bool IsCompleted
        {
            get => GetProperty(IsCompletedProperty);
            set => SetProperty(IsCompletedProperty, value);
        }

        [Create, RunLocal]
        private void Create()
        {
            Key = Guid.Empty;
            base.Child_Create();
        }
    }
}

