using System;
using System.ComponentModel.DataAnnotations;
using Csla;
using Ignyte.MOTB.DataAccess.GroupToTournaments;

namespace Ignyte.MOTB.BusinessLayer.GroupToTournament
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

        public static readonly PropertyInfo<Guid> TTournamentKeyProperty = RegisterProperty<Guid>(c => c.TTournamentKey);
        public Guid TTournamentKey
        {
            get => GetProperty(TTournamentKeyProperty);
            set => SetProperty(TTournamentKeyProperty, value);
        }

        public static readonly PropertyInfo<Guid> TGameTypeKeyProperty = RegisterProperty<Guid>(c => c.TGameTypeKey);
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

        public static readonly PropertyInfo<string> NameProperty = RegisterProperty<string>(c => c.Name);
        [Required]
        public string Name
        {
            get => GetProperty(NameProperty);
            set => SetProperty(NameProperty, value);
        }

        public static readonly PropertyInfo<string> TournamentNameProperty = RegisterProperty<string>(c => c.TournamentName);
        [Required]
        public string TournamentName
        {
            get => GetProperty(TournamentNameProperty);
            set => SetProperty(TournamentNameProperty, value);
        }

        public static readonly PropertyInfo<bool> IsPublicProperty = RegisterProperty<bool>(c => c.IsPublic);
        public bool? IsPublic
        {
            get => GetProperty(IsPublicProperty);
            set => SetProperty(IsPublicProperty, value);
        }

        public static readonly PropertyInfo<string?> ShortNameProperty = RegisterProperty<string?>(c => c.ShortName, friendlyName: "Short Name");
        [Required]
        public string? ShortName
        {
            get => GetProperty(ShortNameProperty);
            set => SetProperty(ShortNameProperty, value);
        }

        public static readonly PropertyInfo<int> MaxEntriesPerPlayerProperty = RegisterProperty<int>(c => c.MaxEntriesPerPlayer);
        [Range(1, int.MaxValue, ErrorMessage = "Max entries per player must be at least 1.")]
        public int MaxEntriesPerPlayer
        {
            get => GetProperty(MaxEntriesPerPlayerProperty);
            set => SetProperty(MaxEntriesPerPlayerProperty, value);
        }

        public static readonly PropertyInfo<bool> IncludesPrizePoolProperty = RegisterProperty<bool>(c => c.IncludesPrizePool);
        public bool IncludesPrizePool
        {
            get => GetProperty(IncludesPrizePoolProperty);
            set => SetProperty(IncludesPrizePoolProperty, value);
        }

        public static readonly PropertyInfo<string> EntryPaymentMethodProperty = RegisterProperty<string>(c => c.EntryPaymentMethod);
        [StringLength(50, ErrorMessage = "Entry payment method must not exceed 50 characters.")]
        public string EntryPaymentMethod
        {
            get => GetProperty(EntryPaymentMethodProperty);
            set => SetProperty(EntryPaymentMethodProperty, value);
        }

        public static readonly PropertyInfo<decimal> EntryPriceProperty = RegisterProperty<decimal>(c => c.EntryPrice);
        [Range(0, double.MaxValue, ErrorMessage = "Entry price must be non-negative.")]
        public decimal EntryPrice
        {
            get => GetProperty(EntryPriceProperty);
            set => SetProperty(EntryPriceProperty, value);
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

        public static readonly PropertyInfo<string> CreatedByProperty = RegisterProperty<string>(c => c.CreatedBy);
        [StringLength(50, ErrorMessage = "CreatedBy must not exceed 50 characters.")]
        public string CreatedBy
        {
            get => GetProperty(CreatedByProperty);
            set => SetProperty(CreatedByProperty, value);
        }

        public static readonly PropertyInfo<string?> LastUpdatedByProperty = RegisterProperty<string?>(c => c.LastUpdatedBy);
        [StringLength(50, ErrorMessage = "LastUpdatedBy must not exceed 50 characters.")]
        public string? LastUpdatedBy
        {
            get => GetProperty(LastUpdatedByProperty);
            set => SetProperty(LastUpdatedByProperty, value);
        }

        public static readonly PropertyInfo<string> SourceProperty = RegisterProperty<string>(c => c.Source);
        [StringLength(50, ErrorMessage = "Source must not exceed 50 characters.")]
        public string Source
        {
            get => GetProperty(SourceProperty);
            set => SetProperty(SourceProperty, value);
        }
    }
}
