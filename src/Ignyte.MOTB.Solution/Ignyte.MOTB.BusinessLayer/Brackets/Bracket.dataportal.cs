using System.ComponentModel.DataAnnotations;
using Csla;
using Csla.Rules;
using Ignyte.MOTB.BusinessLayer.Service;
using Ignyte.MOTB.DataAccess.Brackets;

namespace Ignyte.MOTB.BusinessLayer.Brackets
{
    public partial class Bracket 
    {
        protected override void AddBusinessRules()
        {
            base.AddBusinessRules();
            //BusinessRules.AddRule(new InfoText(NameProperty, "Bracket name (required)"));
            //BusinessRules.AddRule(new CheckCase(NameProperty));
            //BusinessRules.AddRule(new NoZAllowed(NameProperty));
            //BusinessRules.AddRule(new LetterCount(NameProperty, NameLengthProperty));
        }

        [FetchChild]
        private void FetchChild
            (BracketDTO data)
        {
            Key = data.Key;
            DateTimeCreated = data.DateTimeCreated;
            DateTimeUpdated = data.DateTimeUpdated;
            IsCompleted = data.IsCompleted;
        }

        [Fetch]
        private void Fetch(Guid key, [Inject] IBracketDal dal)
        {
            var data = dal.Fetch(key);
            using (BypassPropertyChecks)
                Csla.Data.DataMapper.Map(data, this);
            BusinessRules.CheckRules();
        }

        [Insert]
        private async Task Insert([Inject] IBracketDal dal)
        {
            using (BypassPropertyChecks)
            {
                var data = new BracketDTO()
                {
                    DateTimeCreated = DateTimeCreated,
                    DateTimeUpdated = DateTimeUpdated,
                    IsCompleted = IsCompleted
                };
                var result = await dal.InsertAsync(data);
                Key = result.Key;
            }
        }

        [Update]
        private void Update([Inject] IBracketDal dal)
        {
            using (BypassPropertyChecks)
            {
                var data = new BracketDTO()
                {
                    Key = Key,
                    DateTimeCreated = DateTimeCreated,
                    DateTimeUpdated = DateTime.Now,
                    IsCompleted = IsCompleted,
                    CreatedBy = CreatedBy,
                    LastUpdatedBy = UserService.CurrentUserId(ApplicationContext).ToString()
                };
                dal.UpdateAsync(data);
            }
        }

        [DeleteSelf]
        private void DeleteSelf([Inject] IBracketDal dal)
        {
            Delete(ReadProperty(KeyProperty), dal);
        }

        [Delete]
        private void Delete(Guid key, [Inject] IBracketDal dal)
        {
            dal.DeleteAsync(key);
        }

        [DeleteSelfChild]
        private async Task DeleteSelfChild([Inject] IBracketDal dal)
        {
            using (BypassPropertyChecks)
            {
                if (Key is not null) await dal.DeleteAsync(Key.Value);
            }
        }
        
        [UpdateChild]
        private async Task UpdateChild([Inject] IBracketDal dal)
        {
            using (BypassPropertyChecks)
            {
                var item = new BracketDTO()
                {
                    Key = this.Key,
                    DateTimeCreated = this.DateTimeCreated,
                    DateTimeUpdated = this.DateTimeUpdated,
                    IsCompleted = this.IsCompleted
                };
                await dal.UpdateAsync(item);
                Key = item.Key;
            }
        }
    }
}

