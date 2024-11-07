using Ignyte.MOTB.DataAccess.SharedModels;

namespace Ignyte.MOTB.DataAccess.Messages.Models;

public class MessageListWithTotalCountModel : IModel
{
    public int TotalCount { get; set; } = 0;

    public List<MessageDTO> MessageList { get; set; } = [];
}
