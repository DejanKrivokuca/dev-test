using Ignyte.MOTB.DataAccess;
using Ignyte.MOTB.DataAccess.Messages;
using Ignyte.MOTB.DataAccess.Messages.Models;
using Ignyte.MOTB.DataAccess.Messages.Query;
using Microsoft.AspNetCore.Components.QuickGrid;
using Microsoft.Extensions.Logging;

namespace Ignyte.MOTB.DataLayer.Entities
{
    public class MessageDLGDal : IMessageDal
    {
        private ILogger<MessageDLGDal> _logger;

        public MessageDLGDal(ILogger<MessageDLGDal> logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public async Task<List<MessageDTO>> FetchAsync()
        {

            var dbMessages = await TMessageBoardItem.SelectAllAsync();
            var result = from r in dbMessages
                         select new MessageDTO()
                         {
                             Key = r.Key,
                             MessageText = r.Message
                         };
            return result.ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public List<MessageDTO> Fetch()
        {
            var dbMessages = TMessageBoardItem.SelectAll();
            var result = from r in dbMessages
                         select new MessageDTO()
                         {
                             Key = r.Key,
                             MessageText = r.Message
                         };
            return result.ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="messageFilter"></param>
        /// <returns></returns>
        public async Task<List<MessageDTO>> FetchAsync(string messageFilter)
        {
            var dbMessages = await TMessageBoardItem.SelectAllAsync();

            // Join with TMessageBoard and TGroup to fetch GroupName
            var result = from message in dbMessages
                         join b in TMessageBoard.SelectAll() on message.TMessageBoardKey equals b.Key
                         join g in TGroup.SelectAll() on b.Key equals g.TMessageBoardKey
                         join u in TIdentityUser.SelectAll() on message.TIdentityUserId equals u.Id
                         select new MessageDTO
                         {
                             Key = message.Key,
                             MessageText = message.Message,
                             GroupName = g.Name,
                             DateTimeSent = message.DateTimeSent,
                             UserFullName = $"{u.FirstName} {u.LastName}",
                             TIdentityUserId = message.TIdentityUserId
                         };

            return result.ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="messageFilter"></param>
        /// <returns></returns>
        public List<MessageDTO> Fetch(string messageFilter)
        {
            var dbMessages = TMessageBoardItem.SelectByField("Message", messageFilter);
            var result = from message in dbMessages
                         join b in TMessageBoard.SelectAll() on message.TMessageBoardKey equals b.Key
                         join g in TGroup.SelectAll() on b.Key equals g.TMessageBoardKey
                         join u in TIdentityUser.SelectAll() on message.TIdentityUserId equals u.Id
                         select new MessageDTO
                         {
                             Key = message.Key,
                             MessageText = message.Message,
                             GroupName = g.Name,
                             DateTimeSent = message.DateTimeSent,
                             UserFullName = $"{u.FirstName} {u.LastName}",
                             TIdentityUserId = message.TIdentityUserId
                         };
            return result.ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="MessageListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<MessageListWithTotalCountModel> FetchAsyncPaged(MessageListQueryPageObject messageListQueryPageObject)
        {
            if (messageListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (messageListQueryPageObject.Take <= 0) return new MessageListWithTotalCountModel();

                var predict = CreatePredict(messageListQueryPageObject);

                var dbMessageTotalCount =
                    await TMessageBoardItem.SelectAllCountByPredictAsync(predict);

                // SortBy can be null and SortDirection has 1 for Ascending and 2 for Descending
                var sortByWithDirection = "";
                if (!string.IsNullOrEmpty(messageListQueryPageObject.SortBy))
                {
                    sortByWithDirection = $"[{messageListQueryPageObject.SortBy}]";
                    switch (messageListQueryPageObject.SortDirection)
                    {
                        case SortDirection.Descending:
                            sortByWithDirection += " DESC";
                            break;
                        case SortDirection.Ascending:
                            sortByWithDirection += " ASC";
                            break;
                        case SortDirection.Auto:
                            break;
                        default:
                            throw new ArgumentOutOfRangeException();
                    }
                }

                // Calculate total pages
                var totalPages =
                    (int)Math.Ceiling((double)dbMessageTotalCount / (int)messageListQueryPageObject.Take);

                var pageSize = messageListQueryPageObject.Take;
                var goToPage = (messageListQueryPageObject.Take + messageListQueryPageObject.Skip) /
                               messageListQueryPageObject.Take;

                if (goToPage > totalPages || goToPage <= 0)
                {
                    goToPage = 1;
                }

                var dbMessageDTOList = (await TMessageBoardItem.SelectByPredictPagedAsync(predict,
                        (int)goToPage, (int)pageSize, sortByWithDirection))
                    .Select(element => new MessageDTO()
                    {
                        Key = element.Key,
                        MessageText = element.Message
                    }).ToList();
                return new MessageListWithTotalCountModel()
                { TotalCount = dbMessageTotalCount, MessageList = dbMessageDTOList };
            }

            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {messageListQueryPageObject.Take}, pageCountParameter: {messageListQueryPageObject.Skip}");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="MessageListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public MessageListWithTotalCountModel FetchPaged(MessageListQueryPageObject messageListQueryPageObject)
        {
            if (messageListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (messageListQueryPageObject.Take <= 0) return new MessageListWithTotalCountModel();

                var predict = CreatePredict(messageListQueryPageObject);

                var dbMessageTotalCount =
                    TMessageBoardItem.SelectAllCountByPredict(predict);

                // SortBy can be null and SortDirection has 1 for Ascending and 2 for Descending
                var sortByWithDirection = "";
                if (!string.IsNullOrEmpty(messageListQueryPageObject.SortBy))
                {
                    sortByWithDirection = $"[{messageListQueryPageObject.SortBy}]";
                    switch (messageListQueryPageObject.SortDirection)
                    {
                        case SortDirection.Descending:
                            sortByWithDirection += " DESC";
                            break;
                        case SortDirection.Ascending:
                            sortByWithDirection += " ASC";
                            break;
                        case SortDirection.Auto:
                            break;
                        default:
                            throw new ArgumentOutOfRangeException();
                    }
                }

                // Calculate total pages
                var totalPages =
                    (int)Math.Ceiling((double)dbMessageTotalCount / (int)messageListQueryPageObject.Take);

                var pageSize = messageListQueryPageObject.Take;
                var goToPage = (messageListQueryPageObject.Take + messageListQueryPageObject.Skip) /
                               messageListQueryPageObject.Take;

                if (goToPage > totalPages || goToPage <= 0)
                {
                    goToPage = 1;
                }

                var dbMessageDTOList = TMessageBoardItem.SelectByPredictPaged(predict,
                (int)goToPage, (int)pageSize, sortByWithDirection)
            .Select(element =>
            {
                var messageBoard = TMessageBoard.SelectAll().FirstOrDefault(b => b.Key == element.TMessageBoardKey);
                var group = TGroup.SelectAll().FirstOrDefault(g => g.TMessageBoardKey == messageBoard.Key);
                var user = TIdentityUser.SelectAll().FirstOrDefault(u => u.Id == element.TIdentityUserId);
                var userFullName = $"{user.FirstName} {user.LastName}";

                return new MessageDTO()
                {
                    Key = element.Key,
                    MessageText = element.Message,
                    GroupName = group?.Name,
                    DateTimeSent = element.DateTimeSent,
                    UserFullName = userFullName,
                    TIdentityUserId = element.TIdentityUserId
                };
            })
            .ToList();
                return new MessageListWithTotalCountModel()
                { TotalCount = dbMessageTotalCount, MessageList = dbMessageDTOList };
            }

            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {messageListQueryPageObject.Take}, pageCountParameter: {messageListQueryPageObject.Skip}");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        /// <exception cref="DataNotFoundException"></exception>
        public async Task<MessageDTO> FetchAsync(Guid key)
        {
            var dbMessage = await TMessageBoardItem.SelectOneAsync(new TMessageBoardItemPrimaryKey(key));
            if (dbMessage == null)
                throw new DataNotFoundException("Project");
            var result = (from b in TMessageBoard.SelectAll()
                          join g in TGroup.SelectAll() on b.Key equals g.TMessageBoardKey
                          where dbMessage.TMessageBoardKey == b.Key
                          select new MessageDTO
                          {
                              Key = dbMessage.Key,
                              MessageText = dbMessage.Message,
                              GroupName = g.Name,
                              DateTimeSent = dbMessage.DateTimeSent
                          }).FirstOrDefault();

            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        /// <exception cref="DataNotFoundException"></exception>
        public MessageDTO Fetch(Guid key)
        {
            var dbMessage = TMessageBoardItem.SelectOne(new TMessageBoardItemPrimaryKey(key));
            if (dbMessage == null)
                throw new DataNotFoundException("Project");
            var result = (from b in TMessageBoard.SelectAll()
                          join g in TGroup.SelectAll() on b.Key equals g.TMessageBoardKey
                          where dbMessage.TMessageBoardKey == b.Key
                          select new MessageDTO
                          {
                              Key = dbMessage.Key,
                              MessageText = dbMessage.Message,
                              GroupName = g.Name,
                              DateTimeSent = dbMessage.DateTimeSent
                          }).FirstOrDefault();

            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="Message"></param>
        /// <returns></returns>
        public async Task<MessageDTO> InsertAsync(MessageDTO message)
        {
            TransactionHelper.BeginTransaction();

            try
            {
                var dbMessage = new TMessageBoardItem()
                {
                    Message = message.MessageText,
                    TMessageBoardKey = message.MessageBoardKey,
                    TIdentityUserId = EntityConstants.TIdentityUserId,
                    DateTimeSent = DateTime.Now,
                    CreatedBy = message.CreatedBy,
                };

                await dbMessage.InsertAsync(true);
                message.Key = dbMessage.Key;

                TransactionHelper.CommitTransaction();
            }
            catch (Exception ex)
            {
                // Rollback is automatic if scope.Complete() is not called
                TransactionHelper.RollbackTransaction();
                _logger.LogError($"Update Message failed with {ex}");
                throw;
            }

            return await Task.FromResult(message);
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="Message"></param>
        /// <returns></returns>
        public async Task<MessageDTO> UpdateAsync(MessageDTO Message)
        {
            // Begin the transaction context
            TransactionHelper.BeginTransaction();
            try
            {

                if (await TMessageBoardItem.ExistsAsync(new TMessageBoardItemPrimaryKey(Message.Key)))
                {
                    var dbMessage = await TMessageBoardItem.SelectOneAsync(new TMessageBoardItemPrimaryKey(Message.Key));
                    if (dbMessage != null)
                    {
                        dbMessage.Message = Message.MessageText;
                        dbMessage.DateTimeSent = Message.DateTimeSent;
                        dbMessage.LastUpdatedBy = Message.LastUpdatedBy;
                        await dbMessage.UpdateAsync();
                    }
                }

                TransactionHelper.CommitTransaction();
            }
            catch (Exception ex)
            {
                // Rollback is automatic if scope.Complete() is not called
                TransactionHelper.RollbackTransaction();
                _logger.LogError($"Update Message failed with {ex}");
                throw;
            }

            return await Task.FromResult(Message);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public async Task<bool> DeleteAsync(Guid key)
        {
            if (await TMessageBoardItem.ExistsAsync(new TMessageBoardItemPrimaryKey(key)))
            {
                return await TMessageBoardItem.DeleteAsync(new TMessageBoardItemPrimaryKey(key));
            }

            return await Task.FromResult(false);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="messageListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<int> FetchAsyncPagedTotalCount(MessageListQueryPageObject messageListQueryPageObject)
        {
            if (messageListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (messageListQueryPageObject.Take <= 0) return 0;

                var predict = CreatePredict(messageListQueryPageObject);
                return await TMessageBoardItem.SelectAllCountByPredictAsync(predict);

            }

            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {messageListQueryPageObject.Take}, pageCountParameter: {messageListQueryPageObject.Skip}");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="messageListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public int FetchPagedTotalCount(MessageListQueryPageObject messageListQueryPageObject)
        {
            if (messageListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (messageListQueryPageObject.Take <= 0) return 0;

                var predict = CreatePredict(messageListQueryPageObject);
                return TMessageBoardItem.SelectAllCountByPredict(predict);

            }

            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {messageListQueryPageObject.Take}, pageCountParameter: {messageListQueryPageObject.Skip}");
        }

        public string CreatePredict(MessageListQueryPageObject messageListQueryPageObject)
        {
            var predict = $"[Message] LIKE '%{messageListQueryPageObject.MessageSearchTerm}%'";

            if (messageListQueryPageObject.MessageBoardKey != Guid.Empty)
            {
                predict += $" AND [TMessageBoardKey] = '{messageListQueryPageObject.MessageBoardKey}'";
            }

            return predict;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="messageListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        /// <exception cref="Exception"></exception>
        public MessageListWithTotalCountModel FetchOnePageWithOffset(MessageListQueryPageObject messageListQueryPageObject)
        {
            if (messageListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (messageListQueryPageObject.Take <= 0) return new MessageListWithTotalCountModel();

                var predict = CreatePredict(messageListQueryPageObject);

                // int dbMessageTotalCount = (int)messageListQueryPageObject.Take; // TODOI
                int dbMessageTotalCount = TMessageBoardItem.SelectAllCountByPredict(predict);

                // SortBy can be null and SortDirection has 1 for Ascending and 2 for Descending
                var sortByWithDirection = "";
                if (!string.IsNullOrEmpty(messageListQueryPageObject.SortBy))
                {
                    sortByWithDirection = $"[{messageListQueryPageObject.SortBy}]";
                    switch (messageListQueryPageObject.SortDirection)
                    {
                        case SortDirection.Descending:
                            sortByWithDirection += " DESC";
                            break;
                        case SortDirection.Ascending:
                            sortByWithDirection += " ASC";
                            break;
                        case SortDirection.Auto:
                            break;
                        default:
                            throw new ArgumentOutOfRangeException();
                    }
                }

                // Offset and size of one message page
                var offset = messageListQueryPageObject.Skip;
                var size = messageListQueryPageObject.Take;

                var dbMessageDTOList = TMessageBoardItem.SelectByOffset(predict, offset, (int)size, sortByWithDirection)
            .Select(element =>
            {
                var messageBoard = TMessageBoard.SelectAll().FirstOrDefault(b => b.Key == element.TMessageBoardKey);
                var group = TGroup.SelectAll().FirstOrDefault(g => g.TMessageBoardKey == messageBoard.Key);
                var user = TIdentityUser.SelectAll().FirstOrDefault(u => u.Id == element.TIdentityUserId);
                var userFullName = $"{user.FirstName} {user.LastName}";

                return new MessageDTO()
                {
                    Key = element.Key,
                    MessageText = element.Message,
                    GroupName = group?.Name,
                    DateTimeSent = element.DateTimeSent,
                    UserFullName = userFullName,
                    TIdentityUserId = element.TIdentityUserId
                };
            })
            .ToList();
                return new MessageListWithTotalCountModel()
                { TotalCount = dbMessageTotalCount, MessageList = dbMessageDTOList };
            }

            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {messageListQueryPageObject.Take}, pageCountParameter: {messageListQueryPageObject.Skip}");
        }
    }
}
