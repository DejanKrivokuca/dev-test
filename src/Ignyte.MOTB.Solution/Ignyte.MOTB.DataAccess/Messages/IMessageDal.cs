using Ignyte.MOTB.DataAccess.Messages.Models;
using Ignyte.MOTB.DataAccess.Messages.Query;

namespace Ignyte.MOTB.DataAccess.Messages
{
    public interface IMessageDal
    {
        Task<List<MessageDTO>> FetchAsync();
        List<MessageDTO> Fetch();

        Task<List<MessageDTO>> FetchAsync(string messageFilter);
        List<MessageDTO> Fetch(string messageFilter);

        Task<MessageListWithTotalCountModel> FetchAsyncPaged(MessageListQueryPageObject MessageListQueryPageObject);
        MessageListWithTotalCountModel FetchPaged(MessageListQueryPageObject MessageListQueryPageObject);
        MessageListWithTotalCountModel FetchOnePageWithOffset(MessageListQueryPageObject MessageListQueryPageObject);

        Task<MessageDTO> FetchAsync(Guid key);
        MessageDTO Fetch(Guid key);

        Task<MessageDTO> InsertAsync(MessageDTO Message);
        Task<MessageDTO> UpdateAsync(MessageDTO Message);
        Task<bool> DeleteAsync(Guid key);

        Task<int> FetchAsyncPagedTotalCount(MessageListQueryPageObject messageListQueryPageObject);
        int FetchPagedTotalCount(MessageListQueryPageObject messageListQueryPageObject);
    }
}
