using System.ComponentModel.DataAnnotations;
using Csla;

namespace Ignyte.MOTB.BusinessLayer.RandomPickEntries
{
    [Serializable]
    public partial class ReadOnlyRandomPickEntryInfo : ReadOnlyBase<ReadOnlyRandomPickEntryInfo>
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

        public static readonly PropertyInfo<Guid> TOfficialTournamentToGameTypeKeyProperty = RegisterProperty<Guid>(c => c.TOfficialTournamentToGameTypeKey);
        [Required]
        public Guid TOfficialTournamentToGameTypeKey
        {
            get => GetProperty(TOfficialTournamentToGameTypeKeyProperty);
            private set => LoadProperty(TOfficialTournamentToGameTypeKeyProperty, value);
        }

        public static readonly PropertyInfo<Guid> TTeamKeyProperty = RegisterProperty<Guid>(c => c.TTeamKey);
        [Required]
        public Guid TTeamKey
        {
            get => GetProperty(TTeamKeyProperty);
            private set => LoadProperty(TTeamKeyProperty, value);
        }

        public static readonly PropertyInfo<DateTime> DateTimeEnteredProperty = RegisterProperty<DateTime>(c => c.DateTimeEntered);
        [Required]
        public DateTime DateTimeEntered
        {
            get => GetProperty(DateTimeEnteredProperty);
            private set => LoadProperty(DateTimeEnteredProperty, value);
        }

        public static readonly PropertyInfo<string> NameProperty = RegisterProperty<string>(c => c.Name);

        [Required]
        public string Name
        {
            get => GetProperty(NameProperty);
            set => LoadProperty(NameProperty, value);
        }

        public static readonly PropertyInfo<Guid?> TGroupToTournamentKeyProperty = RegisterProperty<Guid?>(c => c.TGroupToTournamentKey);

        public Guid? TGroupToTournamentKey
        {
            get => GetProperty(TGroupToTournamentKeyProperty);
            set => LoadProperty(TGroupToTournamentKeyProperty, value);
        }

        public static readonly PropertyInfo<string> TeamNameProperty = RegisterProperty<string>(c => c.TeamName);


        public string TeamName
        {
            get => GetProperty(TeamNameProperty);
            set => LoadProperty(TeamNameProperty, value);
        }
    }
}

