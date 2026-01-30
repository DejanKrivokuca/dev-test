using Csla;
using System.ComponentModel.DataAnnotations;

namespace Ignyte.MOTB.BusinessLayer.GroupToTournaments
{
    [Serializable]
    public partial class GroupToTournament : BusinessBase<GroupToTournament>
    {
        public static readonly PropertyInfo<Guid> KeyProperty = RegisterProperty<Guid>(c => c.Key);
        public Guid? Key
        {
            get => GetProperty(KeyProperty);
            set => SetProperty(KeyProperty, value);
        }

        public static readonly PropertyInfo<Guid> TGroupKeyProperty = RegisterProperty<Guid>(c => c.TGroupKey);
        public Guid TGroupKey
        {
            get => GetProperty(TGroupKeyProperty);
            set => SetProperty(TGroupKeyProperty, value);
        }

        public static readonly PropertyInfo<Guid> TTournamentKeyProperty = RegisterProperty<Guid>(c => c.TTournamentKey, friendlyName: "Tournament");
        [Required]
        public Guid TTournamentKey
        {
            get => GetProperty(TTournamentKeyProperty);
            set => SetProperty(TTournamentKeyProperty, value);
        }

        public static readonly PropertyInfo<Guid> TGameTypeKeyProperty = RegisterProperty<Guid>(c => c.TGameTypeKey, friendlyName: "Game Type");
        [Required]
        public Guid TGameTypeKey
        {
            get => GetProperty(TGameTypeKeyProperty);
            set => SetProperty(TGameTypeKeyProperty, value);
        }

        public static readonly PropertyInfo<string> GameTypeNameProperty = RegisterProperty<string>(c => c.GameTypeName);
        public string GameTypeName
        {
            get => GetProperty(GameTypeNameProperty);
            set => SetProperty(GameTypeNameProperty, value);
        }

        public static readonly PropertyInfo<int> PlayersProperty = RegisterProperty<int>(c => c.Players);
        public int Players
        {
            get => GetProperty(PlayersProperty);
            set => SetProperty(PlayersProperty, value);
        }

        public static readonly PropertyInfo<Guid> TMessageBoardProperty = RegisterProperty<Guid>(c => c.TMessageBoard);
        public Guid TMessageBoard
        {
            get => GetProperty(TMessageBoardProperty);
            set => SetProperty(TMessageBoardProperty, value);
        }

        public static readonly PropertyInfo<string> NameProperty = RegisterProperty<string>(c => c.Name, friendlyName: "Group name");
        [Required]
        public string Name
        {
            get => GetProperty(NameProperty);
            set => SetProperty(NameProperty, value);
        }

        public static readonly PropertyInfo<string> TournamentNameProperty = RegisterProperty<string>(c => c.TournamentName);
        public string TournamentName
        {
            get => GetProperty(TournamentNameProperty);
            set => SetProperty(TournamentNameProperty, value);
        }

        public static readonly PropertyInfo<DateTime> TournamentDateTimeStartProperty = RegisterProperty<DateTime>(c => c.TournamentDateTimeStart);
        public DateTime TournamentDateTimeStart
        {
            get => GetProperty(TournamentDateTimeStartProperty);
            set => SetProperty(TournamentDateTimeStartProperty, value);
        }

        public static readonly PropertyInfo<bool> IsTournamentStartedProperty = RegisterProperty<bool>(c => c.IsTournamentStarted);
        public bool IsTournamentStarted
        {
            get => GetProperty(IsTournamentStartedProperty);
            set => SetProperty(IsTournamentStartedProperty, value);
        }

        public static readonly PropertyInfo<bool> IsEntryInputActiveProperty = RegisterProperty<bool>(c => c.IsEntryInputActive);
        public bool IsEntryInputActive
        {
            get => GetProperty(IsEntryInputActiveProperty);
            set => SetProperty(IsEntryInputActiveProperty, value);
        }

        public static readonly PropertyInfo<DateTime> EntryDateTimeStartProperty = RegisterProperty<DateTime>(c => c.EntryDateTimeStart);
        public DateTime EntryDateTimeStart
        {
            get => GetProperty(EntryDateTimeStartProperty);
            set => SetProperty(EntryDateTimeStartProperty, value);
        }

        public static readonly PropertyInfo<DateTime> EntryDateTimeEndProperty = RegisterProperty<DateTime>(c => c.EntryDateTimeEnd);
        public DateTime EntryDateTimeEnd
        {
            get => GetProperty(EntryDateTimeEndProperty);
            set => SetProperty(EntryDateTimeEndProperty, value);
        }

        public static readonly PropertyInfo<bool> IsPublicProperty = RegisterProperty<bool>(c => c.IsPublic);
        public bool? IsPublic
        {
            get => GetProperty(IsPublicProperty);
            set => SetProperty(IsPublicProperty, value);
        }

        public static readonly PropertyInfo<bool> IsSystemProperty = RegisterProperty<bool>(c => c.IsSystem);
        public bool? IsSystem
        {
            get => GetProperty(IsSystemProperty);
            set => SetProperty(IsSystemProperty, value);
        }

        public static readonly PropertyInfo<string?> ShortNameProperty = RegisterProperty<string?>(c => c.ShortName, friendlyName: "Short Name");
        public string? ShortName
        {
            get => GetProperty(ShortNameProperty);
            set => SetProperty(ShortNameProperty, value);
        }

        public static readonly PropertyInfo<int> MaxEntriesPerPlayerProperty = RegisterProperty<int>(c => c.MaxEntriesPerPlayer);
        public int MaxEntriesPerPlayer
        {
            get => GetProperty(MaxEntriesPerPlayerProperty);
            set => SetProperty(MaxEntriesPerPlayerProperty, value);
        }

        public static readonly PropertyInfo<int> CreatedEntriesPerPlayerProperty = RegisterProperty<int>(c => c.CreatedEntriesPerPlayer);
        public int CreatedEntriesPerPlayer
        {
            get => GetProperty(CreatedEntriesPerPlayerProperty);
            set => SetProperty(CreatedEntriesPerPlayerProperty, value);
        }

        public static readonly PropertyInfo<bool> IncludesPrizePoolProperty = RegisterProperty<bool>(c => c.IncludesPrizePool);
        public bool IncludesPrizePool
        {
            get => GetProperty(IncludesPrizePoolProperty);
            set => SetProperty(IncludesPrizePoolProperty, value);
        }

        public static readonly PropertyInfo<string> EntryPaymentMethodProperty = RegisterProperty<string>(c => c.EntryPaymentMethod);
        public string EntryPaymentMethod
        {
            get => GetProperty(EntryPaymentMethodProperty);
            set => SetProperty(EntryPaymentMethodProperty, value);
        }

        public static readonly PropertyInfo<decimal> EntryPriceProperty = RegisterProperty<decimal>(c => c.EntryPrice);
        public decimal EntryPrice
        {
            get => GetProperty(EntryPriceProperty);
            set => SetProperty(EntryPriceProperty, value);
        }

        public static readonly PropertyInfo<Guid> GroupLeaderIdProperty = RegisterProperty<Guid>(c => c.GroupLeaderId);
        public Guid GroupLeaderId
        {
            get => GetProperty(GroupLeaderIdProperty);
            set => SetProperty(GroupLeaderIdProperty, value);
        }

        public static readonly PropertyInfo<decimal> OfficialTournamentPrizePoolProperty = RegisterProperty<decimal>(c => c.OfficialTournamentPrizePool);
        public decimal OfficialTournamentPrizePool
        {
            get => GetProperty(OfficialTournamentPrizePoolProperty);
            set => SetProperty(OfficialTournamentPrizePoolProperty, value);
        }

        public static readonly PropertyInfo<DateTime> TStampProperty = RegisterProperty<DateTime>(c => c.TStamp);
        public DateTime TStamp
        {
            get => GetProperty(TStampProperty);
            set => SetProperty(TStampProperty, value);
        }

        public static readonly PropertyInfo<DateTime> DateCreatedProperty = RegisterProperty<DateTime>(c => c.DateCreated);
        public DateTime DateCreated
        {
            get => GetProperty(DateCreatedProperty);
            set => SetProperty(DateCreatedProperty, value);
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

        public static readonly PropertyInfo<string> SourceProperty = RegisterProperty<string>(c => c.Source);
        public string Source
        {
            get => GetProperty(SourceProperty);
            set => SetProperty(SourceProperty, value);
        }

        public static readonly PropertyInfo<bool> IsOfficialProperty = RegisterProperty<bool>(c => c.IsOfficial);
        public bool? IsOfficial
        {
            get => GetProperty(IsOfficialProperty);
            set => SetProperty(IsOfficialProperty, value);
        }

        public static readonly PropertyInfo<Guid> LeaderTIdentityUserIdProperty = RegisterProperty<Guid>(c => c.LeaderTIdentityUserId);

        public Guid? LeaderTIdentityUserId
        {
            get => GetProperty(LeaderTIdentityUserIdProperty);
            set => SetProperty(LeaderTIdentityUserIdProperty, value);
        }
    }
}
