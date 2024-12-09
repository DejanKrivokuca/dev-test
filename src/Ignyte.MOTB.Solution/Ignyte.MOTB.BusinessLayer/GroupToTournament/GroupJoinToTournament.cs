using System;
using System.ComponentModel.DataAnnotations;
using Csla;
using Ignyte.MOTB.DataAccess.GroupToTournaments;

namespace Ignyte.MOTB.BusinessLayer.GroupToTournament
{
    [Serializable]
    public partial class GroupJoinToTournament : BusinessBase<GroupJoinToTournament>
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

        public static readonly PropertyInfo<Guid> TTournamentKeyProperty = RegisterProperty<Guid>(c => c.TTournamentKey, friendlyName:"Tournament");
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


        public static readonly PropertyInfo<Guid> TMessageBoardProperty = RegisterProperty<Guid>(c => c.TMessageBoard);
        public Guid TMessageBoard
        {
            get => GetProperty(TMessageBoardProperty);
            set => SetProperty(TMessageBoardProperty, value);
        }

        public static readonly PropertyInfo<string> NameProperty = RegisterProperty<string>(c => c.Name);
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

        
        public static readonly PropertyInfo<int> MaxEntriesPerPlayerProperty = RegisterProperty<int>(c => c.MaxEntriesPerPlayer, friendlyName: "Max Entries Per Player");
        [Required]
        public int MaxEntriesPerPlayer
        {
            get => GetProperty(MaxEntriesPerPlayerProperty);
            set => SetProperty(MaxEntriesPerPlayerProperty, value);
        }

        public static readonly PropertyInfo<bool> IncludesPrizePoolProperty = RegisterProperty<bool>(c => c.IncludesPrizePool, friendlyName: "Prize Pool");
        public bool IncludesPrizePool
        {
            get => GetProperty(IncludesPrizePoolProperty);
            set => SetProperty(IncludesPrizePoolProperty, value);
        }

        
        public static readonly PropertyInfo<string> EntryPaymentMethodProperty = RegisterProperty<string>(c => c.EntryPaymentMethod, friendlyName: "Entry Payment Method");
        [Required]
        public string EntryPaymentMethod
        {
            get => GetProperty(EntryPaymentMethodProperty);
            set => SetProperty(EntryPaymentMethodProperty, value);
        }

        
        public static readonly PropertyInfo<decimal> EntryPriceProperty = RegisterProperty<decimal>(c => c.EntryPrice);
        [Required]
        public decimal EntryPrice
        {
            get => GetProperty(EntryPriceProperty);
            set => SetProperty(EntryPriceProperty, value);
        }
    }
}
