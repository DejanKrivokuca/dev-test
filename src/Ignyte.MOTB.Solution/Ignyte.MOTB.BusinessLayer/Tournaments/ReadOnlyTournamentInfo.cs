using System.ComponentModel.DataAnnotations;
using Csla;

namespace Ignyte.MOTB.BusinessLayer.Tournaments
{
    [Serializable]
    public partial class ReadOnlyTournamentInfo : ReadOnlyBase<ReadOnlyTournamentInfo>
    {
        public static readonly PropertyInfo<Guid> KeyProperty = RegisterProperty<Guid>(c => c.Key);

        public Guid? Key
        {
            get => GetProperty(KeyProperty);
            private set => LoadProperty(KeyProperty, value);
        }

        public static readonly PropertyInfo<string> NameProperty = RegisterProperty<string>(c => c.Name);

        [Required]
        public string Name
        {
            get => GetProperty(NameProperty);
            private set => LoadProperty(NameProperty, value);
        }

        public static readonly PropertyInfo<int> NameLengthProperty = RegisterProperty<int>(nameof(NameLength));
        public int NameLength
        {
            get => GetProperty(NameLengthProperty);
            private set => LoadProperty(NameLengthProperty, value);
        }

        public static readonly PropertyInfo<Guid> TSportKeyProperty = RegisterProperty<Guid>(c => c.TSportKey);
        [Required]
        public Guid TSportKey
        {
            get => GetProperty(TSportKeyProperty);
            private set => LoadProperty(TSportKeyProperty, value);
        }

        public static readonly PropertyInfo<Guid> MasterTBracketKeyProperty = RegisterProperty<Guid>(c => c.MasterTBracketKey);
        [Required]
        public Guid MasterTBracketKey
        {
            get => GetProperty(MasterTBracketKeyProperty);
            private set => LoadProperty(MasterTBracketKeyProperty, value);
        }

        public static readonly PropertyInfo<Guid> TBracketSizeKeyProperty = RegisterProperty<Guid>(c => c.TBracketSizeKey);
        [Required]
        public Guid TBracketSizeKey
        {
            get => GetProperty(TBracketSizeKeyProperty);
            private set => LoadProperty(TBracketSizeKeyProperty, value);
        }

        public static readonly PropertyInfo<int> YearProperty = RegisterProperty<int>(c => c.Year);
        [Required]
        public int Year
        {
            get => GetProperty(YearProperty);
            private set => LoadProperty(YearProperty, value);
        }

        public static readonly PropertyInfo<DateTime> DateTimeStartProperty = RegisterProperty<DateTime>(c => c.DateTimeStart);
        [Required]
        public DateTime DateTimeStart
        {
            get => GetProperty(DateTimeStartProperty);
            private set => LoadProperty(DateTimeStartProperty, value);
        }

        public static readonly PropertyInfo<DateTime?> DateTimeEndProperty = RegisterProperty<DateTime?>(c => c.DateTimeEnd);
        public DateTime? DateTimeEnd
        {
            get => GetProperty(DateTimeEndProperty);
            private set => LoadProperty(DateTimeEndProperty, value);
        }

        public static readonly PropertyInfo<bool> IsStartedProperty = RegisterProperty<bool>(c => c.IsStarted);
        public bool IsStarted
        {
            get => GetProperty(IsStartedProperty);
            private set => LoadProperty(IsStartedProperty, value);
        }

        public static readonly PropertyInfo<bool> IsFinishedProperty = RegisterProperty<bool>(c => c.IsFinished);
        public bool IsFinished
        {
            get => GetProperty(IsFinishedProperty);
            private set => LoadProperty(IsFinishedProperty, value);
        }

        public static readonly PropertyInfo<int> MaxEntriesPerPlayerProperty = RegisterProperty<int>(c => c.MaxEntriesPerPlayer);
        public int MaxEntriesPerPlayer
        {
            get => GetProperty(MaxEntriesPerPlayerProperty);
            private set => LoadProperty(MaxEntriesPerPlayerProperty, value);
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

        public static readonly PropertyInfo<DateTime> EntryStartDateTimeProperty = RegisterProperty<DateTime>(c => c.EntryStartDateTime);
        public DateTime? EntryStartDateTime
        {
            get => GetProperty(EntryStartDateTimeProperty);
            private set => LoadProperty(EntryStartDateTimeProperty, value);
        }

        public static readonly PropertyInfo<DateTime> EntryEndDateTimeProperty = RegisterProperty<DateTime>(c => c.EntryEndDateTime);
        public DateTime? EntryEndDateTime
        {
            get => GetProperty(EntryEndDateTimeProperty);
            private set => LoadProperty(EntryEndDateTimeProperty, value);
        }


        public static readonly PropertyInfo<bool> IsPublishedProperty = RegisterProperty<bool>(c => c.IsPublished);
        public bool IsPublished
        {
            get => GetProperty(IsPublishedProperty);
            private set => LoadProperty(IsPublishedProperty, value);
        }
    }
}
