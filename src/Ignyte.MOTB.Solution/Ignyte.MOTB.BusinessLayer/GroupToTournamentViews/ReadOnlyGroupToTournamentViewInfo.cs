using System.ComponentModel.DataAnnotations;
using Csla;

namespace Ignyte.MOTB.BusinessLayer.GroupToTournamentViews
{
    [Serializable]
    public partial class ReadOnlyGroupToTournamentViewInfo : ReadOnlyBase<ReadOnlyGroupToTournamentViewInfo>
    {
        public static readonly PropertyInfo<Guid> KeyProperty = RegisterProperty<Guid>(c => c.Key);
        [Required]
        public Guid Key
        {
            get => GetProperty(KeyProperty);
            private set => LoadProperty(KeyProperty, value);
        }

        public static readonly PropertyInfo<Guid> TGroupKeyProperty = RegisterProperty<Guid>(c => c.TGroupKey);
        [Required]
        public Guid TGroupKey
        {
            get => GetProperty(TGroupKeyProperty);
            private set => LoadProperty(TGroupKeyProperty, value);
        }

        public static readonly PropertyInfo<Guid> TTournamentKeyProperty = RegisterProperty<Guid>(c => c.TTournamentKey);
        [Required]
        public Guid TTournamentKey
        {
            get => GetProperty(TTournamentKeyProperty);
            private set => LoadProperty(TTournamentKeyProperty, value);
        }

        public static readonly PropertyInfo<Guid> TGameTypeKeyProperty = RegisterProperty<Guid>(c => c.TGameTypeKey);
        [Required]
        public Guid TGameTypeKey
        {
            get => GetProperty(TGameTypeKeyProperty);
            private set => LoadProperty(TGameTypeKeyProperty, value);
        }

        public static readonly PropertyInfo<Guid> TMessageBoardProperty = RegisterProperty<Guid>(c => c.TMessageBoard);
        [Required]
        public Guid TMessageBoard
        {
            get => GetProperty(TMessageBoardProperty);
            private set => LoadProperty(TMessageBoardProperty, value);
        }

        public static readonly PropertyInfo<Guid> LeaderTIdentityUserIdProperty = RegisterProperty<Guid>(c => c.LeaderTIdentityUserId);
        [Required]
        public Guid LeaderTIdentityUserId
        {
            get => GetProperty(LeaderTIdentityUserIdProperty);
            private set => LoadProperty(LeaderTIdentityUserIdProperty, value);
        }

        public static readonly PropertyInfo<int> MaxEntriesPerPlayerProperty = RegisterProperty<int>(c => c.MaxEntriesPerPlayer);
        [Required]
        public int MaxEntriesPerPlayer
        {
            get => GetProperty(MaxEntriesPerPlayerProperty);
            private set => LoadProperty(MaxEntriesPerPlayerProperty, value);
        }

        public static readonly PropertyInfo<bool> IncludesPrizePoolProperty = RegisterProperty<bool>(c => c.IncludesPrizePool);
        [Required]
        public bool IncludesPrizePool
        {
            get => GetProperty(IncludesPrizePoolProperty);
            private set => LoadProperty(IncludesPrizePoolProperty, value);
        }

        public static readonly PropertyInfo<string> EntryPaymentMethodProperty = RegisterProperty<string>(c => c.EntryPaymentMethod);
        [Required]
        public string EntryPaymentMethod
        {
            get => GetProperty(EntryPaymentMethodProperty);
            private set => LoadProperty(EntryPaymentMethodProperty, value);
        }

        public static readonly PropertyInfo<decimal> EntryPriceProperty = RegisterProperty<decimal>(c => c.EntryPrice);
        [Required]
        public decimal EntryPrice
        {
            get => GetProperty(EntryPriceProperty);
            private set => LoadProperty(EntryPriceProperty, value);
        }

        public static readonly PropertyInfo<string> GroupNameProperty = RegisterProperty<string>(c => c.GroupName);
        [Required]
        public string GroupName
        {
            get => GetProperty(GroupNameProperty);
            private set => LoadProperty(GroupNameProperty, value);
        }

        public static readonly PropertyInfo<string> TournamentNameProperty = RegisterProperty<string>(c => c.TournamentName);
        [Required]
        public string TournamentName
        {
            get => GetProperty(TournamentNameProperty);
            private set => LoadProperty(TournamentNameProperty, value);
        }

        public static readonly PropertyInfo<int> PlayersProperty = RegisterProperty<int>(c => c.Players);
        [Required]
        public int Players
        {
            get => GetProperty(PlayersProperty);
            private set => LoadProperty(PlayersProperty, value);
        }

        public static readonly PropertyInfo<int> TotalEntriesProperty = RegisterProperty<int>(nameof(TotalEntries));
        [Required]
        public int TotalEntries
        {
            get => GetProperty(TotalEntriesProperty);
            private set => LoadProperty(TotalEntriesProperty, value);
        }

        public static readonly PropertyInfo<string> GameTypeNameProperty = RegisterProperty<string>(c => c.GameTypeName);
        public string GameTypeName
        {
            get => GetProperty(GameTypeNameProperty);
            private set => LoadProperty(GameTypeNameProperty, value);
        }

        public static readonly PropertyInfo<bool> IsOfficialProperty = RegisterProperty<bool>(c => c.IsOfficial);
        [Required]
        public bool IsOfficial
        {
            get => GetProperty(IsOfficialProperty);
            private set => LoadProperty(IsOfficialProperty, value);
        }

        public static readonly PropertyInfo<bool> IsSystemProperty = RegisterProperty<bool>(c => c.IsSystem);
        [Required]
        public bool IsSystem
        {
            get => GetProperty(IsSystemProperty);
            private set => LoadProperty(IsSystemProperty, value);
        }

        public static readonly PropertyInfo<bool> IsPublicProperty = RegisterProperty<bool>(c => c.IsPublic);
        [Required]
        public bool IsPublic
        {
            get => GetProperty(IsPublicProperty);
            private set => LoadProperty(IsPublicProperty, value);
        }

        public static readonly PropertyInfo<DateTime> TournamentDateTimeStartProperty = RegisterProperty<DateTime>(c => c.TournamentDateTimeStart);
        [Required]
        public DateTime TournamentDateTimeStart
        {
            get => GetProperty(TournamentDateTimeStartProperty);
            private set => LoadProperty(TournamentDateTimeStartProperty, value);
        }

        public static readonly PropertyInfo<bool?> IsTournamentStartedProperty = RegisterProperty<bool?>(c => c.IsTournamentStarted);
        public bool? IsTournamentStarted
        {
            get => GetProperty(IsTournamentStartedProperty);
            private set => LoadProperty(IsTournamentStartedProperty, value);
        }



    }
}

