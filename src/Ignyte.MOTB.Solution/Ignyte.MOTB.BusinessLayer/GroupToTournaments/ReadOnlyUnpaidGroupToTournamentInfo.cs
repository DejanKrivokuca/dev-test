using Csla;

namespace Ignyte.MOTB.BusinessLayer.GroupToTournaments
{
    /// <summary>
    /// Lightweight read-only CSLA object for unpaid GroupToTournament entries.
    /// Used when switching from Free to PerTournamentPerGameTypeFee payment.
    /// </summary>
    [Serializable]
    public partial class ReadOnlyUnpaidGroupToTournamentInfo : ReadOnlyBase<ReadOnlyUnpaidGroupToTournamentInfo>
    {
        public static readonly PropertyInfo<Guid?> ExistingGTTKeyProperty = RegisterProperty<Guid?>(c => c.ExistingGTTKey);
        public Guid? ExistingGTTKey
        {
            get => GetProperty(ExistingGTTKeyProperty);
            private set => LoadProperty(ExistingGTTKeyProperty, value);
        }

        public static readonly PropertyInfo<Guid> TournamentKeyProperty = RegisterProperty<Guid>(c => c.TournamentKey);
        public Guid TournamentKey
        {
            get => GetProperty(TournamentKeyProperty);
            private set => LoadProperty(TournamentKeyProperty, value);
        }

        public static readonly PropertyInfo<Guid> GameTypeKeyProperty = RegisterProperty<Guid>(c => c.GameTypeKey);
        public Guid GameTypeKey
        {
            get => GetProperty(GameTypeKeyProperty);
            private set => LoadProperty(GameTypeKeyProperty, value);
        }

        public static readonly PropertyInfo<int> MaxEntriesPerPlayerProperty = RegisterProperty<int>(c => c.MaxEntriesPerPlayer);
        public int MaxEntriesPerPlayer
        {
            get => GetProperty(MaxEntriesPerPlayerProperty);
            private set => LoadProperty(MaxEntriesPerPlayerProperty, value);
        }
    }
}
