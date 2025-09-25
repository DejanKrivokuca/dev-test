using System.ComponentModel.DataAnnotations;
using Csla;
using Ignyte.MOTB.DataAccess.Groups;

namespace Ignyte.MOTB.BusinessLayer.Groups
{
    [Serializable]
    public partial class GroupPrivateJoinToTournament : BusinessBase<GroupPrivateJoinToTournament>
    {
        public static readonly PropertyInfo<Guid> KeyProperty = RegisterProperty<Guid>(c => c.Key);

        public Guid? Key
        {
            get => GetProperty(KeyProperty);
            set => SetProperty(KeyProperty, value);
        }

        public static readonly PropertyInfo<Guid> MessageBoardKeyProperty = RegisterProperty<Guid>(c => c.MessageBoardKey);

        public Guid? MessageBoardKey
        {
            get => GetProperty(MessageBoardKeyProperty);
            set => SetProperty(MessageBoardKeyProperty, value);
        }

        public static readonly PropertyInfo<Guid> SubscriptionTStripePlanKeyProperty = RegisterProperty<Guid>(c => c.SubscriptionTStripePlanKey);

        public Guid? SubscriptionTStripePlanKey
        {
            get => GetProperty(SubscriptionTStripePlanKeyProperty);
            set => SetProperty(SubscriptionTStripePlanKeyProperty, value);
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
        
        public static readonly PropertyInfo<Guid> LeaderTIdentityUserIdProperty = RegisterProperty<Guid>(c => c.LeaderTIdentityUserId);
        public Guid LeaderTIdentityUserId
        {
            get => GetProperty(LeaderTIdentityUserIdProperty);
            set => SetProperty(LeaderTIdentityUserIdProperty, value);
        }

        public static readonly PropertyInfo<bool> IsSubscriptionActiveProperty = RegisterProperty<bool>(c => c.IsSubscriptionActive);
        public bool IsSubscriptionActive
        {
            get => GetProperty(IsSubscriptionActiveProperty);
            set => SetProperty(IsSubscriptionActiveProperty, value);
        }

        public static readonly PropertyInfo<bool> IsExtendedSubscriptionActiveProperty = RegisterProperty<bool>(c => c.IsExtendedSubscriptionActive);
        public bool IsExtendedSubscriptionActive
        {
            get => GetProperty(IsExtendedSubscriptionActiveProperty);
            set => SetProperty(IsExtendedSubscriptionActiveProperty, value);
        }

        public static readonly PropertyInfo<bool> IsSubscriptionExpireNotificationActiveProperty = RegisterProperty<bool>(c => c.IsSubscriptionExpireNotificationActive);
        public bool IsSubscriptionExpireNotificationActive
        {
            get => GetProperty(IsSubscriptionExpireNotificationActiveProperty);
            set => SetProperty(IsSubscriptionExpireNotificationActiveProperty, value);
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

        public static readonly PropertyInfo<Guid>? TTournamentKeyProperty = RegisterProperty<Guid>(c => c.TTournamentKey, friendlyName: "Tournament");
        public Guid TTournamentKey
        {
            get => GetProperty(TTournamentKeyProperty);
            set => SetProperty(TTournamentKeyProperty, value);
        }

        public static readonly PropertyInfo<Guid>? TGameTypeKeyProperty = RegisterProperty<Guid>(c => c.TGameTypeKey, friendlyName: "Game Type");
        public Guid TGameTypeKey
        {
            get => GetProperty(TGameTypeKeyProperty);
            set => SetProperty(TGameTypeKeyProperty, value);
        }

        public static readonly PropertyInfo<int>? MaxEntriesPerPlayerProperty = RegisterProperty<int>(c => c.MaxEntriesPerPlayer, friendlyName: "Max Entries Per Player");
        public int MaxEntriesPerPlayer
        {
            get => GetProperty(MaxEntriesPerPlayerProperty);
            set => SetProperty(MaxEntriesPerPlayerProperty, value);
        }
    }
}
