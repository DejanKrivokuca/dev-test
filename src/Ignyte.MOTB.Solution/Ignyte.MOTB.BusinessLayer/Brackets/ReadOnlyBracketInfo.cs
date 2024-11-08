using Csla;
using Ignyte.MOTB.DataAccess.Brackets;

namespace Ignyte.MOTB.BusinessLayer.Brackets
{
    [Serializable]
    public partial class ReadOnlyBracketInfo : ReadOnlyBase<ReadOnlyBracketInfo>
    {
        public static readonly PropertyInfo<Guid> KeyProperty = RegisterProperty<Guid>(c => c.Key);

        public Guid? Key
        {
            get => GetProperty(KeyProperty);
            private set => LoadProperty(KeyProperty, value);
        }

        public static readonly PropertyInfo<DateTime> DateTimeCreatedProperty = RegisterProperty<DateTime>(c => c.DateTimeCreated);

        public DateTime? DateTimeCreated
        {
            get => GetProperty(DateTimeCreatedProperty);
            private set => LoadProperty(DateTimeCreatedProperty, value);
        }

        public static readonly PropertyInfo<DateTime>? DateTimeUpdatedProperty = RegisterProperty<DateTime>(c => c.DateTimeUpdated);

        public DateTime? DateTimeUpdated
        {
            get => GetProperty(DateTimeUpdatedProperty);
            private set => LoadProperty(DateTimeUpdatedProperty, value);
        }

        public static readonly PropertyInfo<bool> IsCompletedProperty = RegisterProperty<bool>(c => c.IsCompleted);

        public bool IsCompleted
        {
            get => GetProperty(IsCompletedProperty);
            private set => LoadProperty(IsCompletedProperty, value);
        }
    }
}

