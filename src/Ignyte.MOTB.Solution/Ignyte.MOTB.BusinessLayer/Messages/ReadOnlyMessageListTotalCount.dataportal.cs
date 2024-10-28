using Csla;
using Ignyte.MOTB.DataAccess;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Ignyte.MOTB.DataAccess.Messages;
using Ignyte.MOTB.DataAccess.Messages.Query;

namespace Ignyte.MOTB.BusinessLayer.Messages
{
    public partial class ReadOnlyMessageListTotalCount
    {
        [Fetch]
        private void Fetch(MessageListQueryPageObjectCriteria criteria, [Inject] IMessageDal dal)
        {
            if (criteria.MessageListQueryPageObject == null) return;
            TotalCount = dal.FetchPagedTotalCount(criteria.MessageListQueryPageObject);
        }

        [Fetch]
        private void Fetch(string jsonData, [Inject] IMessageDal dal)
        {
            var myData = JsonSerializer.Deserialize<MessageListQueryPageObject>(jsonData);
            if (myData == null) return;
            TotalCount = dal.FetchPagedTotalCount(myData);

        }
    }
}
