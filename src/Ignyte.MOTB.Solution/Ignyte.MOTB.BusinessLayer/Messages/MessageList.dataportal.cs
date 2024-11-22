using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml.Linq;
using Csla;
using Ignyte.MOTB.DataAccess;
using Ignyte.MOTB.DataAccess.Messages;
using Ignyte.MOTB.DataAccess.Messages.Models;
using Ignyte.MOTB.DataAccess.Messages.Query;

namespace Ignyte.MOTB.BusinessLayer.Messages
{
    [Serializable]
    public class MessageList() : BusinessListBase<MessageList, Message>
    {

        // Example of an additional property
        public int TotalCount { get; set; }

        [Fetch]
        private void Fetch([Inject] IMessageDal dal, [Inject] IChildDataPortal<Message> portal)
        {
            Fetch(name: null, dal, portal);
        }

        [Fetch]
        private void Fetch(string? name, [Inject] IMessageDal dal, [Inject] IChildDataPortal<Message> portal)
        {
            using (LoadListMode)
            {
                List<MessageDTO> list = name == null ? dal.Fetch() : dal.Fetch(name);
                foreach (var item in list)
                    Add(portal.FetchChild(item));
            }
        }

        [Fetch]
        private void Fetch(MessageListQueryPageObjectCriteria criteria, [Inject] IMessageDal dal, [Inject] IChildDataPortal<Message> portal)
        {
            AddRange(new List<Message>());

            using (LoadListMode)
            {
                if (criteria.MessageListQueryPageObject == null) return;
                switch (criteria.MessageListQueryPageObject.OnePageOnlyWithOffset)
                {
                    case true:
                        {
                            var messageListWithTotalCountModel = dal.FetchOnePageWithOffset(criteria.MessageListQueryPageObject);
                            TotalCount = messageListWithTotalCountModel.TotalCount;

                            foreach (var item in messageListWithTotalCountModel.MessageList)
                                Add(portal.FetchChild(item));
                        }
                        break
                ;
                    case false:
                    default:
                        {
                            var messageListWithTotalCountModel = dal.FetchPaged(criteria.MessageListQueryPageObject);
                            TotalCount = messageListWithTotalCountModel.TotalCount;
                            foreach (var item in messageListWithTotalCountModel.MessageList)
                                Add(portal.FetchChild(item));
                        }
                        break;
                }

                
            }
        }

        [Fetch]
        private void Fetch(string jsonData, string emptyElement, [Inject] IMessageDal dal, [Inject] IChildDataPortalFactory childPortalFactory)
        {

            using (LoadListMode)
            {
                var portal = childPortalFactory.GetPortal<Message>();
                // Deserialize the JSON data
                var myData = JsonSerializer.Deserialize<MessageListQueryPageObject>(jsonData);
                if (myData == null) return;

                switch (myData.OnePageOnlyWithOffset)
                {
                    case true:
                        {
                            var messageListWithTotalCountModel = dal.FetchOnePageWithOffset(myData);
                            foreach (var item in messageListWithTotalCountModel.MessageList)
                                Add(portal.FetchChild(item));
                        }
                        break;
                    case false:
                    default:
                        {
                            var messageListWithTotalCountModel = dal.FetchPaged(myData);
                            foreach (var item in messageListWithTotalCountModel.MessageList)
                                Add(portal.FetchChild(item));
                        }
                        break;
                }
            }
        }

        [Update]
        private void Update()
        {
            using (LoadListMode)
            {
                Child_Update();
            }
        }

    }

    [Serializable]
    public class MessageListQueryPageObjectCriteria : CriteriaBase<MessageListQueryPageObjectCriteria>
    {
        public MessageListQueryPageObject? MessageListQueryPageObject { get; private set; }

        // Parameterless constructor for serialization
        public MessageListQueryPageObjectCriteria()
        { }

        public MessageListQueryPageObjectCriteria(MessageListQueryPageObject messageListQueryPageObject)
        {
            MessageListQueryPageObject = messageListQueryPageObject ?? throw new ArgumentNullException(nameof(messageListQueryPageObject)); ;
        }
    }
}
