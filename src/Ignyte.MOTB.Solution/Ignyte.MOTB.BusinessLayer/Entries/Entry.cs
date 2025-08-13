using System.ComponentModel.DataAnnotations;
using Csla;

namespace Ignyte.MOTB.BusinessLayer.Entries
{
    [Serializable]
    public partial class Entry : BusinessBase<Entry>
    {
        public static readonly PropertyInfo<Guid> KeyProperty = RegisterProperty<Guid>(c => c.Key);
        [Required]
        public Guid Key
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

        public static readonly PropertyInfo<string?> UsernameProperty = RegisterProperty<string?>(c => c.Username);
        public string? Username
        {
            get => GetProperty(UsernameProperty);
            set => SetProperty(UsernameProperty, value);
        }

        public static readonly PropertyInfo<string?> NameProperty = RegisterProperty<string?>(c => c.Name);
        public string? Name
        {
            get => GetProperty(NameProperty);
            set => SetProperty(NameProperty, value);
        }

        public static readonly PropertyInfo<string> TypeProperty = RegisterProperty<string>(c => c.Type);
        [Required]
        public string Type
        {
            get => GetProperty(TypeProperty);
            set => SetProperty(TypeProperty, value);
        }

        public static readonly PropertyInfo<Guid?> TOfficialTournamentToGameTypeKeyProperty = RegisterProperty<Guid?>(c => c.TOfficialTournamentToGameTypeKey);
        public Guid? TOfficialTournamentToGameTypeKey
        {
            get => GetProperty(TOfficialTournamentToGameTypeKeyProperty);
            set => SetProperty(TOfficialTournamentToGameTypeKeyProperty, value);
        }

        public static readonly PropertyInfo<string?> TournamentNameProperty = RegisterProperty<string?>(c => c.TournamentName);
        public string? TournamentName
        {
            get => GetProperty(TournamentNameProperty);
            set => SetProperty(TournamentNameProperty, value);
        }

        public static readonly PropertyInfo<Guid?> TGroupToTournamentKeyProperty = RegisterProperty<Guid?>(c => c.TGroupToTournamentKey);
        public Guid? TGroupToTournamentKey
        {
            get => GetProperty(TGroupToTournamentKeyProperty);
            set => SetProperty(TGroupToTournamentKeyProperty, value);
        }

        public static readonly PropertyInfo<string?> GroupNameProperty = RegisterProperty<string?>(c => c.GroupName, friendlyName:"Group name");
        public string? GroupName
        {
            get => GetProperty(GroupNameProperty);
            set => SetProperty(GroupNameProperty, value);
        }

        public static readonly PropertyInfo<int> GroupMembersCountProperty = RegisterProperty<int>(c => c.GroupMembersCount, friendlyName:"Group members count");
        public int GroupMembersCount
        {
            get => GetProperty(GroupMembersCountProperty);
            set => SetProperty(GroupMembersCountProperty, value);
        }

        public static readonly PropertyInfo<bool> IsGroupPublicProperty = RegisterProperty<bool>(c => c.IsGroupPublic);

        public bool? IsGroupPublic
        {
            get => GetProperty(IsGroupPublicProperty);
            set => SetProperty(IsGroupPublicProperty, value);
        }

        public static readonly PropertyInfo<Guid?> TBracketKeyProperty = RegisterProperty<Guid?>(c => c.TBracketKey);
        public Guid? TBracketKey
        {
            get => GetProperty(TBracketKeyProperty);
            set => SetProperty(TBracketKeyProperty, value);
        }

        public static readonly PropertyInfo<Guid?> TTeamKeyProperty = RegisterProperty<Guid?>(c => c.TTeamKey);
        public Guid? TTeamKey
        {
            get => GetProperty(TTeamKeyProperty);
            set => SetProperty(TTeamKeyProperty, value);
        }

        public static readonly PropertyInfo<string?> TeamNameProperty = RegisterProperty<string?>(c => c.TeamName);
        public string? TeamName
        {
            get => GetProperty(TeamNameProperty);
            set => SetProperty(TeamNameProperty, value);
        }

        public static readonly PropertyInfo<DateTime> DateTimeEnteredProperty = RegisterProperty<DateTime>(c => c.DateTimeEntered);
        [Required]
        public DateTime DateTimeEntered
        {
            get => GetProperty(DateTimeEnteredProperty);
            set => SetProperty(DateTimeEnteredProperty, value);
        }

        public static readonly PropertyInfo<DateTime?> DateTimeUpdatedProperty = RegisterProperty<DateTime?>(c => c.DateTimeUpdated);
        public DateTime? DateTimeUpdated
        {
            get => GetProperty(DateTimeUpdatedProperty);
            set => SetProperty(DateTimeUpdatedProperty, value);
        }

        public static readonly PropertyInfo<int> RankProperty = RegisterProperty<int>(c => c.Rank);
        public int Rank
        {
            get => GetProperty(RankProperty);
            set => SetProperty(RankProperty, value);
        }

        public static readonly PropertyInfo<int> PointsProperty = RegisterProperty<int>(c => c.Points);
        public int Points
        {
            get => GetProperty(PointsProperty);
            set => SetProperty(PointsProperty, value);
        }

        public static readonly PropertyInfo<int> PossiblePointsProperty = RegisterProperty<int>(c => c.PossiblePoints);
        public int PossiblePoints
        {
            get => GetProperty(PossiblePointsProperty);
            set => SetProperty(PossiblePointsProperty, value);
        }


        public static readonly PropertyInfo<bool> IsCompletedProperty = RegisterProperty<bool>(c => c.IsCompleted);
        public bool IsCompleted
        {
            get => GetProperty(IsCompletedProperty);
            set => SetProperty(IsCompletedProperty, value);
        }

        public static readonly PropertyInfo<bool> IsEntryValidForEditProperty = RegisterProperty<bool>(c => c.IsEntryValidForEdit);
        public bool? IsEntryValidForEdit
        {
            get => GetProperty(IsEntryValidForEditProperty);
            set => SetProperty(IsEntryValidForEditProperty, value);
        }

        public static readonly PropertyInfo<string?> PackedWinnerListProperty = RegisterProperty<string?>(c => c.PackedWinnerList);
        public string? PackedWinnerList
        {
            get => GetProperty(PackedWinnerListProperty);
            set => SetProperty(PackedWinnerListProperty, value);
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
    }
}

