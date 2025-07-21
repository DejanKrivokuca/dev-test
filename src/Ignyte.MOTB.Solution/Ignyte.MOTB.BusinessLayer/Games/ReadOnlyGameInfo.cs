using System.ComponentModel.DataAnnotations;
using Csla;

namespace Ignyte.MOTB.BusinessLayer.Games
{
    [Serializable]
    public partial class ReadOnlyGameInfo : ReadOnlyBase<ReadOnlyGameInfo>
    {
        public static readonly PropertyInfo<Guid?> KeyProperty = RegisterProperty<Guid?>(c => c.Key);
        public Guid? Key
        {
            get => GetProperty(KeyProperty);
            private set => LoadProperty(KeyProperty, value);
        }

        public static readonly PropertyInfo<Guid> TBracketKeyProperty = RegisterProperty<Guid>(c => c.TBracketKey);
        [Required]
        public Guid TBracketKey
        {
            get => GetProperty(TBracketKeyProperty);
            private set => LoadProperty(TBracketKeyProperty, value);
        }

        public static readonly PropertyInfo<Guid?> Team1TTeamKeyProperty = RegisterProperty<Guid?>(c => c.Team1TTeamKey);
        public Guid? Team1TTeamKey
        {
            get => GetProperty(Team1TTeamKeyProperty);
            private set => LoadProperty(Team1TTeamKeyProperty, value);
        }

        public static readonly PropertyInfo<Guid?> Team1PreviousTGameKeyProperty = RegisterProperty<Guid?>(c => c.Team1PreviousTGameKey);
        public Guid? Team1PreviousTGameKey
        {
            get => GetProperty(Team1PreviousTGameKeyProperty);
            private set => LoadProperty(Team1PreviousTGameKeyProperty, value);
        }

        public static readonly PropertyInfo<Guid?> Team2TTeamKeyProperty = RegisterProperty<Guid?>(c => c.Team2TTeamKey);
        public Guid? Team2TTeamKey
        {
            get => GetProperty(Team2TTeamKeyProperty);
            private set => LoadProperty(Team2TTeamKeyProperty, value);
        }

        public static readonly PropertyInfo<Guid?> Team2PreviousTGameKeyProperty = RegisterProperty<Guid?>(c => c.Team2PreviousTGameKey);
        public Guid? Team2PreviousTGameKey
        {
            get => GetProperty(Team2PreviousTGameKeyProperty);
            private set => LoadProperty(Team2PreviousTGameKeyProperty, value);
        }

        public static readonly PropertyInfo<Guid?> WinnerTTeamKeyProperty = RegisterProperty<Guid?>(c => c.WinnerTTeamKey);
        public Guid? WinnerTTeamKey
        {
            get => GetProperty(WinnerTTeamKeyProperty);
            private set => LoadProperty(WinnerTTeamKeyProperty, value);
        }

        public static readonly PropertyInfo<int> Team1ScoreProperty = RegisterProperty<int>(c => c.Team1Score);
        public int Team1Score
        {
            get => GetProperty(Team1ScoreProperty);
            private set => LoadProperty(Team1ScoreProperty, value);
        }

        public static readonly PropertyInfo<int> Team2ScoreProperty = RegisterProperty<int>(c => c.Team2Score);
        public int Team2Score
        {
            get => GetProperty(Team2ScoreProperty);
            private set => LoadProperty(Team2ScoreProperty, value);
        }

        public static readonly PropertyInfo<DateTime> DateTimeStartProperty = RegisterProperty<DateTime>(c => c.DateTimeStart);
        [Required]
        public DateTime DateTimeStart
        {
            get => GetProperty(DateTimeStartProperty);
            private set => LoadProperty(DateTimeStartProperty, value);
        }

        public static readonly PropertyInfo<int> RoundNumberProperty = RegisterProperty<int>(c => c.RoundNumber);
        [Required]
        public int RoundNumber
        {
            get => GetProperty(RoundNumberProperty);
            private set => LoadProperty(RoundNumberProperty, value);
        }

        public static readonly PropertyInfo<int> GameNumberProperty = RegisterProperty<int>(c => c.GameNumber);
        [Required]
        public int GameNumber
        {
            get => GetProperty(GameNumberProperty);
            private set => LoadProperty(GameNumberProperty, value);
        }

        public static readonly PropertyInfo<string?> Team1NameProperty = RegisterProperty<string?>(c => c.Team1Name);
        public string? Team1Name
        {
            get => GetProperty(Team1NameProperty);
            private set => LoadProperty(Team1NameProperty, value);
        }

        public static readonly PropertyInfo<string?> Team2NameProperty = RegisterProperty<string?>(c => c.Team2Name);
        public string? Team2Name
        {
            get => GetProperty(Team2NameProperty);
            private set => LoadProperty(Team2NameProperty, value);
        }

        public static readonly PropertyInfo<DateTime?> DateLastUpdatedProperty = RegisterProperty<DateTime?>(c => c.DateLastUpdated);
        public DateTime? DateLastUpdated
        {
            get => GetProperty(DateLastUpdatedProperty);
            private set => LoadProperty(DateLastUpdatedProperty, value);
        }
    }
}

