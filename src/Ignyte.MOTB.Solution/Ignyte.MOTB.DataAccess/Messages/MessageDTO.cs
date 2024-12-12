using Ignyte.MOTB.DataAccess.SharedModels;

namespace Ignyte.MOTB.DataAccess.Messages
{
    public class MessageDTO : BaseDTO
    {
        public Guid? Key { get; set; }
        public Guid MessageBoardKey { get; set; }
        public string GroupName { get; set; } = "";
        public string MessageText { get; set; } = "";
        public DateTime DateTimeSent { get; set; }
        public Guid TIdentityUserId { get; set; }
        public string UserFullName { get; set; } = "";
    }
}
