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

        public static readonly PropertyInfo<string> CreatedByProperty = RegisterProperty<string>(c => c.CreatedBy, friendlyName: "Created by");
        [StringLength(50, ErrorMessage = "CreatedBy must not exceed 50 characters.")]
        public string CreatedBy
        {
            get => GetProperty(CreatedByProperty);
            set => SetProperty(CreatedByProperty, value);
        }

        public static readonly PropertyInfo<string?> LastUpdatedByProperty =
            RegisterProperty<string?>(c => c.LastUpdatedBy, friendlyName: "Last updated by");
        [StringLength(50, ErrorMessage = "LastUpdatedBy must not exceed 50 characters.")]
        public string? LastUpdatedBy
        {
            get => GetProperty(LastUpdatedByProperty);
            set => SetProperty(LastUpdatedByProperty, value);
        }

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

