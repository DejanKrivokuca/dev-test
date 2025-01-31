using Csla;
using System.ComponentModel.DataAnnotations;

namespace Ignyte.MOTB.BusinessLayer.Games
{
    [Serializable]
    public partial class Game : BusinessBase<Game>
    {
        public static readonly PropertyInfo<Guid?> KeyProperty = RegisterProperty<Guid?>(c => c.Key);
        public Guid? Key
        {
            get => GetProperty(KeyProperty);
            set => SetProperty(KeyProperty, value);
        }

        public static readonly PropertyInfo<Guid> TBracketKeyProperty = RegisterProperty<Guid>(c => c.TBracketKey);
        public Guid TBracketKey
        {
            get => GetProperty(TBracketKeyProperty);
            set => SetProperty(TBracketKeyProperty, value);
        }

        public static readonly PropertyInfo<Guid?> Team1TTeamKeyProperty = RegisterProperty<Guid?>(c => c.Team1TTeamKey);
        public Guid? Team1TTeamKey
        {
            get => GetProperty(Team1TTeamKeyProperty);
            set => SetProperty(Team1TTeamKeyProperty, value);
        }

        public static readonly PropertyInfo<Guid?> Team1PreviousTGameKeyProperty = RegisterProperty<Guid?>(c => c.Team1PreviousTGameKey);
        public Guid? Team1PreviousTGameKey
        {
            get => GetProperty(Team1PreviousTGameKeyProperty);
            set => SetProperty(Team1PreviousTGameKeyProperty, value);
        }

        public static readonly PropertyInfo<Guid?> Team2TTeamKeyProperty = RegisterProperty<Guid?>(c => c.Team2TTeamKey);
        public Guid? Team2TTeamKey
        {
            get => GetProperty(Team2TTeamKeyProperty);
            set => SetProperty(Team2TTeamKeyProperty, value);
        }

        public static readonly PropertyInfo<Guid?> Team2PreviousTGameKeyProperty = RegisterProperty<Guid?>(c => c.Team2PreviousTGameKey);
        public Guid? Team2PreviousTGameKey
        {
            get => GetProperty(Team2PreviousTGameKeyProperty);
            set => SetProperty(Team2PreviousTGameKeyProperty, value);
        }

        public static readonly PropertyInfo<Guid?> WinnerTTeamKeyProperty = RegisterProperty<Guid?>(c => c.WinnerTTeamKey);
        public Guid? WinnerTTeamKey
        {
            get => GetProperty(WinnerTTeamKeyProperty);
            set => SetProperty(WinnerTTeamKeyProperty, value);
        }        
        
        public static readonly PropertyInfo<int?> Team1ScoreProperty = RegisterProperty<int?>(c => c.Team1Score);
        public int? Team1Score
        {
            get => GetProperty(Team1ScoreProperty);
            set => SetProperty(Team1ScoreProperty, value);
        }        
        
        public static readonly PropertyInfo<int?> Team2ScoreProperty = RegisterProperty<int?>(c => c.Team2Score);
        public int? Team2Score
        {
            get => GetProperty(Team2ScoreProperty);
            set => SetProperty(Team2ScoreProperty, value);
        }        
        
        public static readonly PropertyInfo<DateTime> DateTimeStartProperty = RegisterProperty<DateTime>(c => c.DateTimeStart);
        public DateTime DateTimeStart
        {
            get => GetProperty(DateTimeStartProperty);
            set => SetProperty(DateTimeStartProperty, value);
        }        
        
        public static readonly PropertyInfo<int> RoundNumberProperty = RegisterProperty<int>(c => c.RoundNumber);
        public int RoundNumber
        {
            get => GetProperty(RoundNumberProperty);
            set => SetProperty(RoundNumberProperty, value);
        }        
        
        public static readonly PropertyInfo<int> GameNumberProperty = RegisterProperty<int>(c => c.GameNumber);
        public int GameNumber
        {
            get => GetProperty(GameNumberProperty);
            set => SetProperty(GameNumberProperty, value);
        }

        public static readonly PropertyInfo<string?> Team1NameProperty = RegisterProperty<string?>(c => c.Team1Name);
        public string? Team1Name
        {
            get => GetProperty(Team1NameProperty);
            set => SetProperty(Team1NameProperty, value);
        }

        public static readonly PropertyInfo<string?> Team2NameProperty = RegisterProperty<string?>(c => c.Team2Name);
        public string? Team2Name
        {
            get => GetProperty(Team2NameProperty);
            set => SetProperty(Team2NameProperty, value);
        }

        public static readonly PropertyInfo<DateTime> DateLastUpdatedProperty = RegisterProperty<DateTime>(c => c.DateLastUpdated);
        public DateTime DateLastUpdated
        {
            get => GetProperty(DateLastUpdatedProperty);
            set => SetProperty(DateLastUpdatedProperty, value);
        }

        public static readonly PropertyInfo<string> CreatedByProperty = RegisterProperty<string>(c => c.CreatedBy);
        public string CreatedBy
        {
            get => GetProperty(CreatedByProperty);
            set => SetProperty(CreatedByProperty, value);
        }

        public static readonly PropertyInfo<string?> LastUpdatedByProperty = RegisterProperty<string?>(c => c.LastUpdatedBy);
        
        public string? LastUpdatedBy
        {
            get => GetProperty(LastUpdatedByProperty);
            set => SetProperty(LastUpdatedByProperty, value);
        }

    }
}
