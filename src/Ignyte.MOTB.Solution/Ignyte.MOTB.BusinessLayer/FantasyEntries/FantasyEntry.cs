using Csla;
using Ignyte.MOTB.BusinessLayer.FantasyDraftedTeams;
using Ignyte.MOTB.BusinessLayer.Games;
using System.ComponentModel.DataAnnotations;

namespace Ignyte.MOTB.BusinessLayer.FantasyEntries
{
    [Serializable]
    public partial class FantasyEntry : BusinessBase<FantasyEntry>
    {
        public static readonly PropertyInfo<Guid> KeyProperty = RegisterProperty<Guid>(c => c.Key);

        public Guid? Key
        {
            get => GetProperty(KeyProperty);
            set => SetProperty(KeyProperty, value);
        }

        public static readonly PropertyInfo<Guid> TIdentityUserIdProperty = RegisterProperty<Guid>(c => c.TIdentityUserId);

        [Required]
        public Guid TIdentityUserId
        {
            get => GetProperty(TIdentityUserIdProperty);
            set => SetProperty(TIdentityUserIdProperty, value);
        }

        public static readonly PropertyInfo<Guid?> TOfficialTournamentToGameTypeKeyProperty = RegisterProperty<Guid?>(c => c.TOfficialTournamentToGameTypeKey);

        public Guid? TOfficialTournamentToGameTypeKey
        {
            get => GetProperty(TOfficialTournamentToGameTypeKeyProperty);
            set => SetProperty(TOfficialTournamentToGameTypeKeyProperty, value);
        }

        public static readonly PropertyInfo<Guid?> TGroupToTournamentKeyProperty = RegisterProperty<Guid?>(c => c.TGroupToTournamentKey);

        public Guid? TGroupToTournamentKey
        {
            get => GetProperty(TGroupToTournamentKeyProperty);
            set => SetProperty(TGroupToTournamentKeyProperty, value);
        }


        public static readonly PropertyInfo<string> NameProperty = RegisterProperty<string>(c => c.Name);

        [Required]
        public string Name
        {
            get => GetProperty(NameProperty);
            set => SetProperty(NameProperty, value);
        }

        public static readonly PropertyInfo<DateTime> DateTimeEnteredProperty = RegisterProperty<DateTime>(c => c.DateTimeEntered);

        public DateTime DateTimeEntered
        {
            get => GetProperty(DateTimeEnteredProperty);
            set => SetProperty(DateTimeEnteredProperty, value);
        }

        public static readonly PropertyInfo<DateTime> DateTimeUpdatedProperty = RegisterProperty<DateTime>(c => c.DateTimeUpdated);

        public DateTime DateTimeUpdated
        {
            get => GetProperty(DateTimeUpdatedProperty);
            set => SetProperty(DateTimeUpdatedProperty, value);
        }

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

        public static readonly PropertyInfo<FantasyDraftedTeamList> FantasyDraftedTeamListProperty = RegisterProperty<FantasyDraftedTeamList>(c => c.FantasyDraftedTeamList, RelationshipTypes.LazyLoad);

        public FantasyDraftedTeamList FantasyDraftedTeamList
        {
            get =>
                LazyGetProperty(FantasyDraftedTeamListProperty,
                    () => ApplicationContext.GetRequiredService<IChildDataPortal<FantasyDraftedTeamList>>().CreateChild());
        }

        public static readonly PropertyInfo<bool> AllowAdminOverrideProperty = RegisterProperty<bool>(c => c.AllowAdminOverride);

        /// <summary>
        /// Signals to the DAL that an administrator is intentionally bypassing the usual entry ownership restriction.
        /// </summary>
        public bool AllowAdminOverride
        {
            get => GetProperty(AllowAdminOverrideProperty);
            set => SetProperty(AllowAdminOverrideProperty, value);
        }
    }
}
