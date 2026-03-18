using Csla;

namespace Ignyte.MOTB.BusinessLayer.GroupToUsers
{
    [Serializable]
    public partial class GroupMemberRemovalInfo : ReadOnlyBase<GroupMemberRemovalInfo>
    {
        public static readonly PropertyInfo<int> TraditionalEntryCountProperty = RegisterProperty<int>(c => c.TraditionalEntryCount);
        public int TraditionalEntryCount
        {
            get => GetProperty(TraditionalEntryCountProperty);
            private set => LoadProperty(TraditionalEntryCountProperty, value);
        }

        public static readonly PropertyInfo<int> FantasyEntryCountProperty = RegisterProperty<int>(c => c.FantasyEntryCount);
        public int FantasyEntryCount
        {
            get => GetProperty(FantasyEntryCountProperty);
            private set => LoadProperty(FantasyEntryCountProperty, value);
        }

        public static readonly PropertyInfo<int> RandomPickEntryCountProperty = RegisterProperty<int>(c => c.RandomPickEntryCount);
        public int RandomPickEntryCount
        {
            get => GetProperty(RandomPickEntryCountProperty);
            private set => LoadProperty(RandomPickEntryCountProperty, value);
        }

        public static readonly PropertyInfo<int> TotalEntryCountProperty = RegisterProperty<int>(c => c.TotalEntryCount);
        public int TotalEntryCount
        {
            get => TraditionalEntryCount + FantasyEntryCount + RandomPickEntryCount;
        }

        public static readonly PropertyInfo<int> LeaderboardRecordCountProperty = RegisterProperty<int>(c => c.LeaderboardRecordCount);
        public int LeaderboardRecordCount
        {
            get => GetProperty(LeaderboardRecordCountProperty);
            private set => LoadProperty(LeaderboardRecordCountProperty, value);
        }

        public static readonly PropertyInfo<int> InviteCountProperty = RegisterProperty<int>(c => c.InviteCount);
        public int InviteCount
        {
            get => GetProperty(InviteCountProperty);
            private set => LoadProperty(InviteCountProperty, value);
        }

        public bool HasData => TotalEntryCount > 0;
    }
}
