namespace Ignyte.MOTB.DataAccess.GroupToUsers
{
    public class GroupMemberRemovalInfoDTO
    {
        public int TraditionalEntryCount { get; set; }
        public int FantasyEntryCount { get; set; }
        public int RandomPickEntryCount { get; set; }
        public int TotalEntryCount => TraditionalEntryCount + FantasyEntryCount + RandomPickEntryCount;
        public int LeaderboardRecordCount { get; set; }
        public int InviteCount { get; set; }
    }
}
