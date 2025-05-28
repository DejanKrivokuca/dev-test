using System.ComponentModel.DataAnnotations;
using Csla;

namespace Ignyte.MOTB.BusinessLayer.TraditionalEntries
{
    [Serializable]
    public partial class ReadOnlyTraditionalEntryInfo : ReadOnlyBase<ReadOnlyTraditionalEntryInfo>
    {
        public static readonly PropertyInfo<Guid> KeyProperty = RegisterProperty<Guid>(c => c.Key);
        public Guid? Key
        {
            get => GetProperty(KeyProperty);
            private set => LoadProperty(KeyProperty, value);
        }

        public static readonly PropertyInfo<Guid> TIdentityUserIdProperty = RegisterProperty<Guid>(c => c.TIdentityUserId);
        [Required]
        public Guid TIdentityUserId
        {
            get => GetProperty(TIdentityUserIdProperty);
            private set => LoadProperty(TIdentityUserIdProperty, value);
        }

        public static readonly PropertyInfo<Guid> TBracketKeyProperty = RegisterProperty<Guid>(c => c.TBracketKey);
        [Required]
        public Guid TBracketKey
        {
            get => GetProperty(TBracketKeyProperty);
            private set => LoadProperty(TBracketKeyProperty, value);
        }

        public static readonly PropertyInfo<Guid?> TOfficialTournamentToGameTypeKeyProperty = RegisterProperty<Guid?>(c => c.TOfficialTournamentToGameTypeKey);
        public Guid? TOfficialTournamentToGameTypeKey
        {
            get => GetProperty(TOfficialTournamentToGameTypeKeyProperty);
            private set => LoadProperty(TOfficialTournamentToGameTypeKeyProperty, value);
        }

        public static readonly PropertyInfo<Guid?> TGroupToTournamentKeyProperty = RegisterProperty<Guid?>(c => c.TGroupToTournamentKey);
        public Guid? TGroupToTournamentKey
        {
            get => GetProperty(TGroupToTournamentKeyProperty);
            private set => LoadProperty(TGroupToTournamentKeyProperty, value);
        }

        public static readonly PropertyInfo<string> NameProperty = RegisterProperty<string>(c => c.Name);
        [Required]
        public string Name
        {
            get => GetProperty(NameProperty);
            private set => LoadProperty(NameProperty, value);
        }

        public static readonly PropertyInfo<DateTime> DateTimeEnteredProperty = RegisterProperty<DateTime>(c => c.DateTimeEntered);
        [Required]
        public DateTime DateTimeEntered
        {
            get => GetProperty(DateTimeEnteredProperty);
            private set => LoadProperty(DateTimeEnteredProperty, value);
        }

        public static readonly PropertyInfo<DateTime?> DateTimeUpdatedProperty = RegisterProperty<DateTime?>(c => c.DateTimeUpdated);
        [Required]
        public DateTime? DateTimeUpdated
        {
            get => GetProperty(DateTimeUpdatedProperty);
            private set => LoadProperty(DateTimeUpdatedProperty, value);
        }
    }
}

