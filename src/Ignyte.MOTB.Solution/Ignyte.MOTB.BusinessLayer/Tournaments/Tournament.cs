using System.ComponentModel.DataAnnotations;
using Csla;
using Ignyte.MOTB.BusinessLayer.TournamentToTeams;

namespace Ignyte.MOTB.BusinessLayer.Tournaments
{
    [Serializable]
    public partial class Tournament : BusinessBase<Tournament>
    {
        public static readonly PropertyInfo<Guid> KeyProperty = RegisterProperty<Guid>(c => c.Key);

        public Guid? Key
        {
            get => GetProperty(KeyProperty);
            set => SetProperty(KeyProperty, value);
        }        
        
        public static readonly PropertyInfo<int> NameLengthProperty = RegisterProperty<int>(nameof(NameLength), friendlyName:"Name length");
        public int NameLength
        {
            get => GetProperty(NameLengthProperty);
            set => SetProperty(NameLengthProperty, value);
        }


        public static readonly PropertyInfo<Guid> TSportKeyProperty = RegisterProperty<Guid>(c => c.TSportKey, friendlyName: "Sport");
        [Required]
        public Guid TSportKey
        {
            get => GetProperty(TSportKeyProperty);
            set => SetProperty(TSportKeyProperty, value);
        }

        public static readonly PropertyInfo<string> SportNameProperty = RegisterProperty<string>(c => c.SportName, friendlyName: "Sport");
        public string SportName
        {
            get => GetProperty(SportNameProperty);
            set => SetProperty(SportNameProperty, value);
        }

        public static readonly PropertyInfo<Guid> MasterTBracketKeyProperty = RegisterProperty<Guid>(c => c.MasterTBracketKey);
        [Required]
        public Guid MasterTBracketKey
        {
            get => GetProperty(MasterTBracketKeyProperty);
            set => SetProperty(MasterTBracketKeyProperty, value);
        }

        public static readonly PropertyInfo<Guid> TBracketSizeKeyProperty = RegisterProperty<Guid>(c => c.TBracketSizeKey, friendlyName: "Bracket size");
        [Required]
        public Guid TBracketSizeKey
        {
            get => GetProperty(TBracketSizeKeyProperty);
            set => SetProperty(TBracketSizeKeyProperty, value);
        }

        public static readonly PropertyInfo<int> BracketSizeProperty = RegisterProperty<int>(c => c.BracketSize, friendlyName: "Bracket size");
        public int BracketSize
        {
            get => GetProperty(BracketSizeProperty);
            set => SetProperty(BracketSizeProperty, value);
        }

        public static readonly PropertyInfo<string> NameProperty = RegisterProperty<string>(c => c.Name);

        public string Name
        {
            get => GetProperty(NameProperty);
            set => SetProperty(NameProperty, value);
        }

        public static readonly PropertyInfo<int> YearProperty = RegisterProperty<int>(c => c.Year);
        [Required]
        public int Year
        {
            get => GetProperty(YearProperty);
            set => SetProperty(YearProperty, value);
        }

        public static readonly PropertyInfo<DateTime> DateTimeStartProperty = RegisterProperty<DateTime>(c => c.DateTimeStart, friendlyName:"Start date and time");
        [Required]
        public DateTime DateTimeStart
        {
            get => GetProperty(DateTimeStartProperty);
            set => SetProperty(DateTimeStartProperty, value);
        }

        public static readonly PropertyInfo<DateTime?> DateTimeEndProperty = RegisterProperty<DateTime?>(c => c.DateTimeEnd, friendlyName: "End date and time");
        public DateTime? DateTimeEnd
        {
            get => GetProperty(DateTimeEndProperty);
            set => SetProperty(DateTimeEndProperty, value);
        }

        public static readonly PropertyInfo<bool> IsStartedProperty = RegisterProperty<bool>(c => c.IsStarted);
        public bool IsStarted
        {
            get => GetProperty(IsStartedProperty);
            set => LoadProperty(IsStartedProperty, value);
        }

        public static readonly PropertyInfo<bool> IsFinishedProperty = RegisterProperty<bool>(c => c.IsFinished);
        public bool IsFinished
        {
            get => GetProperty(IsFinishedProperty);
            set => LoadProperty(IsFinishedProperty, value);
        }

        public static readonly PropertyInfo<int> MaxEntriesPerPlayerProperty = RegisterProperty<int>(c => c.MaxEntriesPerPlayer, friendlyName:"Max entries per player");
        public int MaxEntriesPerPlayer
        {
            get => GetProperty(MaxEntriesPerPlayerProperty);
            set => SetProperty(MaxEntriesPerPlayerProperty, value);
        }

        public static readonly PropertyInfo<string> GameTypeProperty = RegisterProperty<string>(c => c.GameType);

        public string GameType
        {
            get => GetProperty(GameTypeProperty);
            set => SetProperty(GameTypeProperty, value);
        }

        public static readonly PropertyInfo<int> TotalEntryCountProperty = RegisterProperty<int>(c => c.TotalEntryCount);

        public int TotalEntryCount
        {
            get => GetProperty(TotalEntryCountProperty);
            set => SetProperty(TotalEntryCountProperty, value);
        }

        public static readonly PropertyInfo<int> DistinctUserCountProperty = RegisterProperty<int>(c => c.DistinctUserCount);

        public int DistinctUserCount
        {
            get => GetProperty(DistinctUserCountProperty);
            set => SetProperty(DistinctUserCountProperty, value);
        }

        public static readonly PropertyInfo<TournamentToTeamList> TournamentToTeamItemsProperty = RegisterProperty<TournamentToTeamList>(c => c.TournamentToTeamItems, RelationshipTypes.LazyLoad);
        
        public TournamentToTeamList TournamentToTeamItems
        {
            get =>
                LazyGetProperty(TournamentToTeamItemsProperty, 
                    () => ApplicationContext.GetRequiredService<IChildDataPortal<TournamentToTeamList>>().CreateChild());
        }


        // Game Type Section Parameters - start
        public static readonly PropertyInfo<bool> OfficialTraditionalTournamentProperty = RegisterProperty<bool>(c => c.OfficialTraditionalTournament);

        public bool OfficialTraditionalTournament
        {
            get => GetProperty(OfficialTraditionalTournamentProperty);
            set => SetProperty(OfficialTraditionalTournamentProperty, value);
        }

        public static readonly PropertyInfo<bool> OfficialFantasyTournamentProperty = RegisterProperty<bool>(c => c.OfficialFantasyTournament);

        public bool OfficialFantasyTournament
        {
            get => GetProperty(OfficialFantasyTournamentProperty);
            set => SetProperty(OfficialFantasyTournamentProperty, value);
        }

        public static readonly PropertyInfo<bool> OfficialRandomPickTournamentProperty = RegisterProperty<bool>(c => c.OfficialRandomPickTournament);

        public bool OfficialRandomPickTournament
        {
            get => GetProperty(OfficialRandomPickTournamentProperty);
            set => SetProperty(OfficialRandomPickTournamentProperty, value);
        }

        public static readonly PropertyInfo<decimal> OfficialTraditionalTournamentPrizepoolProperty = RegisterProperty<decimal>(c => c.OfficialTraditionalTournamentPrizepool, friendlyName: "Traditional Prizepool");

        public decimal OfficialTraditionalTournamentPrizepool
        {
            get => GetProperty(OfficialTraditionalTournamentPrizepoolProperty);
            set => SetProperty(OfficialTraditionalTournamentPrizepoolProperty, value);
        }

        public static readonly PropertyInfo<bool> OfficialTraditionalTournamentShowTeamRecordsProperty = RegisterProperty<bool>(c => c.OfficialTraditionalTournamentShowTeamRecords, friendlyName: "Show Team Records");

        public bool OfficialTraditionalTournamentShowTeamRecords
        {
            get => GetProperty(OfficialTraditionalTournamentShowTeamRecordsProperty);
            set => SetProperty(OfficialTraditionalTournamentShowTeamRecordsProperty, value);
        }

        public static readonly PropertyInfo<decimal> OfficialFantasyTournamentPrizepoolProperty = RegisterProperty<decimal>(c => c.OfficialFantasyTournamentPrizepool, friendlyName: "Fantasy Prizepool");

        public decimal OfficialFantasyTournamentPrizepool
        {
            get => GetProperty(OfficialFantasyTournamentPrizepoolProperty);
            set => SetProperty(OfficialFantasyTournamentPrizepoolProperty, value);
        }

        public static readonly PropertyInfo<decimal> OfficialFantasyTournamentSalaryCapProperty = RegisterProperty<decimal>(c => c.OfficialFantasyTournamentSalaryCap, friendlyName: "Fantasy Salary Cap");

        public decimal OfficialFantasyTournamentSalaryCap
        {
            get => GetProperty(OfficialFantasyTournamentSalaryCapProperty);
            set => SetProperty(OfficialFantasyTournamentSalaryCapProperty, value);
        }

        public static readonly PropertyInfo<decimal> OfficialRandomPickTournamentPrizepoolProperty = RegisterProperty<decimal>(c => c.OfficialRandomPickTournamentPrizepool, friendlyName: "Randompick Prizepool");

        public decimal OfficialRandomPickTournamentPrizepool
        {
            get => GetProperty(OfficialRandomPickTournamentPrizepoolProperty);
            set => SetProperty(OfficialRandomPickTournamentPrizepoolProperty, value);
        }

        public static readonly PropertyInfo<int> OfficialRandomPickTournamentMaxSpinCountProperty = RegisterProperty<int>(c => c.OfficialRandomPickTournamentMaxSpinCount, friendlyName: "Max Spin Count");

        public int OfficialRandomPickTournamentMaxSpinCount
        {
            get => GetProperty(OfficialRandomPickTournamentMaxSpinCountProperty);
            set => SetProperty(OfficialRandomPickTournamentMaxSpinCountProperty, value);
        }

        public static readonly PropertyInfo<bool> GroupTraditionalTournamentProperty = RegisterProperty<bool>(c => c.GroupTraditionalTournament);

        public bool GroupTraditionalTournament
        {
            get => GetProperty(GroupTraditionalTournamentProperty);
            set => SetProperty(GroupTraditionalTournamentProperty, value);
        }

        public static readonly PropertyInfo<bool> GroupFantasyTournamentProperty = RegisterProperty<bool>(c => c.GroupFantasyTournament);

        public bool GroupFantasyTournament
        {
            get => GetProperty(GroupFantasyTournamentProperty);
            set => SetProperty(GroupFantasyTournamentProperty, value);
        }

        public static readonly PropertyInfo<bool> GroupRandomPickTournamentProperty = RegisterProperty<bool>(c => c.GroupRandomPickTournament);

        public bool GroupRandomPickTournament
        {
            get => GetProperty(GroupRandomPickTournamentProperty);
            set => SetProperty(GroupRandomPickTournamentProperty, value);
        }

        public static readonly PropertyInfo<Guid> TraditionalGameTypeKeyProperty = RegisterProperty<Guid>(c => c.TraditionalGameTypeKey);
        public Guid TraditionalGameTypeKey
        {
            get => GetProperty(TraditionalGameTypeKeyProperty);
            set => SetProperty(TraditionalGameTypeKeyProperty, value);
        }

        public static readonly PropertyInfo<Guid> FantasyGameTypeKeyProperty = RegisterProperty<Guid>(c => c.FantasyGameTypeKey);
        public Guid FantasyGameTypeKey
        {
            get => GetProperty(FantasyGameTypeKeyProperty);
            set => SetProperty(FantasyGameTypeKeyProperty, value);
        }

        public static readonly PropertyInfo<Guid> RandomPickGameTypeKeyProperty = RegisterProperty<Guid>(c => c.RandomPickGameTypeKey);
        public Guid RandomPickGameTypeKey
        {
            get => GetProperty(RandomPickGameTypeKeyProperty);
            set => SetProperty(RandomPickGameTypeKeyProperty, value);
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

        public static readonly PropertyInfo<int> GamesTotalCountProperty = RegisterProperty<int>(c => c.GamesTotalCount);
        public int GamesTotalCount
        {
            get => GetProperty(GamesTotalCountProperty);
            private set => LoadProperty(GamesTotalCountProperty, value);
        }

        public static readonly PropertyInfo<int> GamesFinishedCountProperty = RegisterProperty<int>(c => c.GamesFinishedCount);
        public int GamesFinishedCount
        {
            get => GetProperty(GamesFinishedCountProperty);
            private set => LoadProperty(GamesFinishedCountProperty, value);
        }

        public static readonly PropertyInfo<DateTime?> EntryStartDateTimeProperty = RegisterProperty<DateTime?>(c => c.EntryStartDateTime, friendlyName: "Entry start date and time");
        public DateTime? EntryStartDateTime
        {
            get => GetProperty(EntryStartDateTimeProperty);
            set => SetProperty(EntryStartDateTimeProperty, value);
        }

        public static readonly PropertyInfo<DateTime?> EntryEndDateTimeProperty = RegisterProperty<DateTime?>(c => c.EntryEndDateTime, friendlyName: "Entry end date and time");
        public DateTime? EntryEndDateTime
        {
            get => GetProperty(EntryEndDateTimeProperty);
            set => SetProperty(EntryEndDateTimeProperty, value);
        }

        public static readonly PropertyInfo<bool> IsPublishedProperty = RegisterProperty<bool>(c => c.IsPublished);
        public bool IsPublished
        {
            get => GetProperty(IsPublishedProperty);
            set => SetProperty(IsPublishedProperty, value);
        }


        [Create, RunLocal]
        private void Create()
        {
            BusinessRules.CheckRules();
            Key = Guid.Empty;
            base.Child_Create();
        }
    }
}
