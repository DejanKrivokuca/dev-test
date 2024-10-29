using Csla;
using Ignyte.MOTB.DataAccess.Messages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ignyte.MOTB.BusinessLayer.Messages
{
    public partial class ReadOnlyMessageInfo
    {
        [FetchChild]
        private void Fetch(MessageDTO data)
        {
            Key = data.Key;
            GroupName = data.GroupName;
            MessageText = data.MessageText;
            DateCreated = data.DateTimeSent;
        }
    }
}
