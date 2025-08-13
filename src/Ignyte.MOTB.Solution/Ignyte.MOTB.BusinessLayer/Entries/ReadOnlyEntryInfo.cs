using System.ComponentModel.DataAnnotations;
using Csla;

namespace Ignyte.MOTB.BusinessLayer.Entries
{
    [Serializable]
    public partial class ReadOnlyEntryInfo : ReadOnlyBase<ReadOnlyEntryInfo>
    {
        public static readonly PropertyInfo<Guid> KeyProperty = RegisterProperty<Guid>(c => c.Key);
        [Required]
        public Guid Key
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

        public static readonly PropertyInfo<string?> UsernameProperty = RegisterProperty<string?>(c => c.Username);
        public string? Username
        {
            get => GetProperty(UsernameProperty);
            private set => LoadProperty(UsernameProperty, value);
        }

        public static readonly PropertyInfo<string?> NameProperty = RegisterProperty<string?>(c => c.Name);
        public string? Name
        {
            get => GetProperty(NameProperty);
            private set => LoadProperty(NameProperty, value);
        }

        public static readonly PropertyInfo<string> TypeProperty = RegisterProperty<string>(c => c.Type);
        [Required]
        public string Type
        {
            get => GetProperty(TypeProperty);
            private set => LoadProperty(TypeProperty, value);
        }

        public static readonly PropertyInfo<Guid?> TOfficialTournamentToGameTypeKeyProperty = RegisterProperty<Guid?>(c => c.TOfficialTournamentToGameTypeKey);
        public Guid? TOfficialTournamentToGameTypeKey
        {
            get => GetProperty(TOfficialTournamentToGameTypeKeyProperty);
            private set => LoadProperty(TOfficialTournamentToGameTypeKeyProperty, value);
        }

        public static readonly PropertyInfo<string?> TournamentNameProperty = RegisterProperty<string?>(c => c.TournamentName);
        public string? TournamentName
        {
            get => GetProperty(TournamentNameProperty);
            private set => LoadProperty(TournamentNameProperty, value);
        }

        public static readonly PropertyInfo<Guid?> TGroupToTournamentKeyProperty = RegisterProperty<Guid?>(c => c.TGroupToTournamentKey);
        public Guid? TGroupToTournamentKey
        {
            get => GetProperty(TGroupToTournamentKeyProperty);
            private set => LoadProperty(TGroupToTournamentKeyProperty, value);
        }

        public static readonly PropertyInfo<string?> GroupNameProperty = RegisterProperty<string?>(c => c.GroupName, friendlyName:"Group name");
        public string? GroupName
        {
            get => GetProperty(GroupNameProperty);
            private set => LoadProperty(GroupNameProperty, value);
        }

        public static readonly PropertyInfo<int> GroupMembersCountProperty = RegisterProperty<int>(c => c.GroupMembersCount, friendlyName: "Group members count");
        public int GroupMembersCount
        {
            get => GetProperty(GroupMembersCountProperty);
            private set => LoadProperty(GroupMembersCountProperty, value);
        }

        public static readonly PropertyInfo<bool> IsGroupPublicProperty = RegisterProperty<bool>(c => c.IsGroupPublic);

        public bool? IsGroupPublic
        {
            get => GetProperty(IsGroupPublicProperty);
            private set => LoadProperty(IsGroupPublicProperty, value);
        }

        public static readonly PropertyInfo<Guid?> TBracketKeyProperty = RegisterProperty<Guid?>(c => c.TBracketKey);
        public Guid? TBracketKey
        {
            get => GetProperty(TBracketKeyProperty);
            private set => LoadProperty(TBracketKeyProperty, value);
        }
        
        public static readonly PropertyInfo<Guid?> TTeamKeyProperty = RegisterProperty<Guid?>(c => c.TTeamKey);
        public Guid? TTeamKey
        {
            get => GetProperty(TTeamKeyProperty);
            private set => LoadProperty(TTeamKeyProperty, value);
        }

        public static readonly PropertyInfo<string?> TeamNameProperty = RegisterProperty<string?>(c => c.TeamName);
        public string? TeamName
        {
            get => GetProperty(TeamNameProperty);
            private set => LoadProperty(TeamNameProperty, value);
        }

        public static readonly PropertyInfo<DateTime> DateTimeEnteredProperty = RegisterProperty<DateTime>(c => c.DateTimeEntered);
        [Required]
        public DateTime DateTimeEntered
        {
            get => GetProperty(DateTimeEnteredProperty);
            private set => LoadProperty(DateTimeEnteredProperty, value);
        }

        public static readonly PropertyInfo<DateTime?> DateTimeUpdatedProperty = RegisterProperty<DateTime?>(c => c.DateTimeUpdated);
        public DateTime? DateTimeUpdated
        {
            get => GetProperty(DateTimeUpdatedProperty);
            private set => LoadProperty(DateTimeUpdatedProperty, value);
        }

        public static readonly PropertyInfo<int> RankProperty = RegisterProperty<int>(c => c.Rank);
        public int Rank
        {
            get => GetProperty(RankProperty);
            private set => LoadProperty(RankProperty, value);
        }

        public static readonly PropertyInfo<int> PointsProperty = RegisterProperty<int>(c => c.Points);
        public int Points
        {
            get => GetProperty(PointsProperty);
            private set => LoadProperty(PointsProperty, value);
        }

        public static readonly PropertyInfo<int> PossiblePointsProperty = RegisterProperty<int>(c => c.PossiblePoints);
        public int PossiblePoints
        {
            get => GetProperty(PossiblePointsProperty);
            private set => LoadProperty(PossiblePointsProperty, value);
        }

        public static readonly PropertyInfo<bool> IsCompletedProperty = RegisterProperty<bool>(c => c.IsCompleted);
        public bool IsCompleted
        {
            get => GetProperty(IsCompletedProperty);
            private set => LoadProperty(IsCompletedProperty, value);
        }


        public static readonly PropertyInfo<bool> IsEntryValidForEditProperty = RegisterProperty<bool>(c => c.IsEntryValidForEdit);
        public bool? IsEntryValidForEdit
        {
            get => GetProperty(IsEntryValidForEditProperty);
            private set => LoadProperty(IsEntryValidForEditProperty, value);
        }


        public static readonly PropertyInfo<string?> PackedWinnerListProperty = RegisterProperty<string?>(c => c.PackedWinnerList);
        public string? PackedWinnerList
        {
            get => GetProperty(PackedWinnerListProperty);
            private set => LoadProperty(PackedWinnerListProperty, value);
        }
    }
}

