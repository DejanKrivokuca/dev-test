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

        [Create, RunLocal]
        private void Create()
        {
            BusinessRules.CheckRules();
            Key = Guid.Empty;
            base.Child_Create();
        }
    }
}
