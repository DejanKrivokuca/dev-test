using Csla;

using Ignyte.MOTB.BusinessLayer.TournamentToTeams;
using Ignyte.MOTB.DataAccess.Groups;
using Ignyte.MOTB.DataAccess.GroupToTournaments;

using System.ComponentModel.DataAnnotations;
using Ignyte.MOTB.BusinessLayer.GroupToTournaments;

namespace Ignyte.MOTB.BusinessLayer.Groups
{
    [Serializable]
    public partial class Group : BusinessBase<Group>
    {
        public static readonly PropertyInfo<Guid> KeyProperty = RegisterProperty<Guid>(c => c.Key);

        public Guid? Key
        {
            get => GetProperty(KeyProperty);
            set => SetProperty(KeyProperty, value);
        }

        public static readonly PropertyInfo<Guid> LeaderTIdentityUserIdProperty = RegisterProperty<Guid>(c => c.LeaderTIdentityUserId);

        public Guid? LeaderTIdentityUserId
        {
            get => GetProperty(LeaderTIdentityUserIdProperty);
            set => SetProperty(LeaderTIdentityUserIdProperty, value);
        }


        public static readonly PropertyInfo<Guid?> SubscriptionTStripePlanKeyProperty = RegisterProperty<Guid?>(c => c.SubscriptionTStripePlanKey);

        public Guid? SubscriptionTStripePlanKey
        {
            get => GetProperty(SubscriptionTStripePlanKeyProperty);
            set => SetProperty(SubscriptionTStripePlanKeyProperty, value);
        }

        public static readonly PropertyInfo<Guid> MessageBoardKeyProperty = RegisterProperty<Guid>(c => c.MessageBoardKey);

        public Guid? MessageBoardKey
        {
            get => GetProperty(MessageBoardKeyProperty);
            set => SetProperty(MessageBoardKeyProperty, value);
        }

        public static readonly PropertyInfo<string> NameProperty = RegisterProperty<string>(c => c.Name);

        [Required]
        public string Name
        {
            get => GetProperty(NameProperty);
            set => SetProperty(NameProperty, value);
        }

        public static readonly PropertyInfo<int> NameLengthProperty = RegisterProperty<int>(nameof(NameLength));
        public int NameLength
        {
            get => GetProperty(NameLengthProperty);
            set => SetProperty(NameLengthProperty, value);
        }

        public static readonly PropertyInfo<bool> IsPublicProperty = RegisterProperty<bool>(c => c.IsPublic);

        public bool? IsPublic
        {
            get => GetProperty(IsPublicProperty);
            set => SetProperty(IsPublicProperty, value);
        }

        public static readonly PropertyInfo<string?> ShortNameProperty = RegisterProperty<string?>(c => c.ShortName, friendlyName: "Short Name");

        [Required]
        public string? ShortName
        {
            get => GetProperty(ShortNameProperty);
            set => SetProperty(ShortNameProperty, value);
        }

        public static readonly PropertyInfo<int> NumberOfMembersProperty = RegisterProperty<int>(c => c.NumberOfMembers);

        public int NumberOfMembers
        {
            get => GetProperty(NumberOfMembersProperty);
            set => SetProperty(NumberOfMembersProperty, value);
        }

        public static readonly PropertyInfo<int> NumberOfTournamentsProperty = RegisterProperty<int>(c => c.NumberOfTournaments);

        public int NumberOfTournaments
        {
            get => GetProperty(NumberOfTournamentsProperty);
            set => SetProperty(NumberOfTournamentsProperty, value);
        }

        public static readonly PropertyInfo<string> TournamentNameProperty = RegisterProperty<string>(c => c.TournamentName);

        public string TournamentName
        {
            get => GetProperty(TournamentNameProperty);
            set => SetProperty(TournamentNameProperty, value);
        }

        public static readonly PropertyInfo<decimal> TournamentEntryPriceProperty = RegisterProperty<decimal>(c => c.TournamentEntryPrice);
        public decimal TournamentEntryPrice
        {
            get => GetProperty(TournamentEntryPriceProperty);
            set => SetProperty(TournamentEntryPriceProperty, value);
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

        public static readonly PropertyInfo<bool> IsOfficialProperty = RegisterProperty<bool>(c => c.IsOfficial);
        public bool IsOfficial
        {
            get => GetProperty(IsOfficialProperty);
            set => SetProperty(IsOfficialProperty, value);
        }

        public static readonly PropertyInfo<bool> IsSystemProperty = RegisterProperty<bool>(c => c.IsSystem);
        public bool IsSystem
        {
            get => GetProperty(IsSystemProperty);
            set => SetProperty(IsSystemProperty, value);
        }

        public static readonly PropertyInfo<bool> IsSubscriptionActiveProperty = RegisterProperty<bool>(c => c.IsSubscriptionActive);
        public bool IsSubscriptionActive
        {
            get => GetProperty(IsSubscriptionActiveProperty);
            set => SetProperty(IsSubscriptionActiveProperty, value);
        }

        public static readonly PropertyInfo<bool> IsSubscriptionExpiredProperty = RegisterProperty<bool>(c => c.IsSubscriptionExpired);
        public bool IsSubscriptionExpired
        {
            get => GetProperty(IsSubscriptionExpiredProperty);
            set => SetProperty(IsSubscriptionExpiredProperty, value);
        }

        public static readonly PropertyInfo<bool> AllActiveTournamentsPaidProperty = RegisterProperty<bool>(c => c.AllActiveTournamentsPaid);
        public bool AllActiveTournamentsPaid
        {
            get => GetProperty(AllActiveTournamentsPaidProperty);
            set => SetProperty(AllActiveTournamentsPaidProperty, value);
        }

        public static readonly PropertyInfo<int> NumberOfActiveTournamentsProperty = RegisterProperty<int>(c => c.NumberOfActiveTournaments);

        public int NumberOfActiveTournaments
        {
            get => GetProperty(NumberOfActiveTournamentsProperty);
            set => SetProperty(NumberOfActiveTournamentsProperty, value);
        }

        public static readonly PropertyInfo<bool> AllActiveTournamentsPerGameTypePaidProperty = RegisterProperty<bool>(c => c.AllActiveTournamentsPerGameTypePaid);
        public bool AllActiveTournamentsPerGameTypePaid
        {
            get => GetProperty(AllActiveTournamentsPerGameTypePaidProperty);
            set => SetProperty(AllActiveTournamentsPerGameTypePaidProperty, value);
        }

        public static readonly PropertyInfo<DateTime> DateCreatedProperty = RegisterProperty<DateTime>(c => c.DateCreated);
        public DateTime DateCreated
        {
            get => GetProperty(DateCreatedProperty);
            set => SetProperty(DateCreatedProperty, value);
        }

        public static readonly PropertyInfo<int> PlaceProperty = RegisterProperty<int>(c => c.Place);

        public int Place
        {
            get => GetProperty(PlaceProperty);
            set => SetProperty(PlaceProperty, value);
        }

        // Add property for unpaid GTT list
        public static readonly PropertyInfo<UnpaidGroupToTournamentList> UnpaidGroupToTournamentsProperty = RegisterProperty<UnpaidGroupToTournamentList>(c => c.UnpaidGroupToTournaments, RelationshipTypes.LazyLoad);

        public UnpaidGroupToTournamentList UnpaidGroupToTournaments
        {
            get =>
                LazyGetProperty(UnpaidGroupToTournamentsProperty,
                    () => ApplicationContext.GetRequiredService<IChildDataPortal<UnpaidGroupToTournamentList>>().CreateChild());
        }
    }
}
