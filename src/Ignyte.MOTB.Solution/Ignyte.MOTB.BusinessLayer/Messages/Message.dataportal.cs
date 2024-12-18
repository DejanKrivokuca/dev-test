using Csla;
using Ignyte.MOTB.BusinessLayer.Rules;
using Ignyte.MOTB.DataAccess;
using Ignyte.MOTB.DataAccess.Messages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ignyte.MOTB.BusinessLayer.Messages
{
    public partial class Message
    {
        protected override void AddBusinessRules()
        {
            base.AddBusinessRules();
            //BusinessRules.AddRule(new InfoText(NameProperty, "Message name (required)"));
            //BusinessRules.AddRule(new CheckCase(NameProperty));
            //BusinessRules.AddRule(new NoZAllowed(NameProperty));

            //BusinessRules.AddRule(new LetterCount(NameProperty, NameLengthProperty));
        }

        [Create]
        private void Create()
        {
            Key = Guid.Empty;
            base.Child_Create();
        }

        [FetchChild]
        private void Fetch(MessageDTO data)
        {
            Key = data.Key;
            MessageText = data.MessageText;
            GroupName = data.GroupName;
            DateTimeSent = data.DateTimeSent;
            TIdentityUserId = data.TIdentityUserId;
            UserFullName = data.UserFullName;
        }

        [Fetch]
        private void Fetch(Guid key, [Inject] IMessageDal dal)
        {
            var data = dal.Fetch(key);
            using (BypassPropertyChecks)
            {
                Csla.Data.DataMapper.Map(data, this);
                GroupName = data.GroupName;
                DateTimeSent = data.DateTimeSent;
            }
            BusinessRules.CheckRules();
        }

        [Insert]
        private async Task Insert([Inject] IMessageDal dal)
        {
            using (BypassPropertyChecks)
            {
                var data = new MessageDTO()
                {
                    MessageText = MessageText ?? string.Empty,
                    MessageBoardKey = MessageBoardKey,
                    TIdentityUserId = TIdentityUserId,
                    CreatedBy = CreatedBy
                };
                var result = await dal.InsertAsync(data);
                Key = result.Key;
            }
        }

        [Update]
        private void Update([Inject] IMessageDal dal)
        {
            using (BypassPropertyChecks)
            {
                var data = new MessageDTO()
                {
                    Key = Key,
                    DateTimeSent = DateTimeSent,
                    MessageText = MessageText ?? string.Empty,
                    LastUpdatedBy = LastUpdatedBy
                };
                dal.UpdateAsync(data);
            }
        }

        [DeleteSelf]
        private void DeleteSelf([Inject] IMessageDal dal)
        {
            Delete(ReadProperty(KeyProperty), dal);
        }

        [Delete]
        private void Delete(Guid key, [Inject] IMessageDal dal)
        {
            dal.DeleteAsync(key);
        }

        [DeleteSelfChild]
        private async Task DeleteSelfChild([Inject] IMessageDal dal)
        {
            using (BypassPropertyChecks)
            {
                if (Key is not null) await dal.DeleteAsync(Key.Value);
            }
        }

        [UpdateChild]
        private async Task UpdateChild([Inject] IMessageDal dal)
        {
            using (BypassPropertyChecks)
            {
                var item = new MessageDTO()
                {
                    Key = Key,
                    DateTimeSent = DateTimeSent,
                    MessageBoardKey = MessageBoardKey,
                    MessageText = MessageText ?? string.Empty,
                    TIdentityUserId = TIdentityUserId,
                    LastUpdatedBy = LastUpdatedBy
                };
                await dal.UpdateAsync(item);
                Key = item.Key;
            }
        }
    }
}
