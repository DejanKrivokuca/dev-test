using System.ComponentModel.DataAnnotations;
using Csla;
using Ignyte.MOTB.DataAccess.Brackets;

namespace Ignyte.MOTB.BusinessLayer.Brackets
{
    [Serializable]
    public class BracketEdit : BusinessBase<BracketEdit>
    {
        public static readonly PropertyInfo<Guid> KeyProperty = RegisterProperty<Guid>(c => c.Key);

        public Guid? Key
        {
            get => GetProperty(KeyProperty);
            set => SetProperty(KeyProperty, value);
        }

        public static readonly PropertyInfo<DateTime> DateTimeCreatedProperty = RegisterProperty<DateTime>(c => c.DateTimeCreated);

        [Required]
        public DateTime? DateTimeCreated
        {
            get => GetProperty(DateTimeCreatedProperty);
            set => SetProperty(DateTimeCreatedProperty, value);
        }

        public static readonly PropertyInfo<DateTime>? DateTimeUpdatedProperty = RegisterProperty<DateTime>(c => c.DateTimeUpdated);

        public DateTime? DateTimeUpdated
        {
            get => GetProperty(DateTimeUpdatedProperty);
            set => SetProperty(DateTimeUpdatedProperty, value);
        }

        public static readonly PropertyInfo<bool> IsCompletedProperty = RegisterProperty<bool>(c => c.IsCompleted);

        [Required]
        public bool IsCompleted
        {
            get => GetProperty(IsCompletedProperty);
            set => SetProperty(IsCompletedProperty, value);
        }

        protected override void AddBusinessRules()
        {
            base.AddBusinessRules();
            //BusinessRules.AddRule(new InfoText(NameProperty, "Bracket name (required)"));
            //BusinessRules.AddRule(new CheckCase(NameProperty));
            //BusinessRules.AddRule(new NoZAllowed(NameProperty));
            //BusinessRules.AddRule(new LetterCount(NameProperty, NameLengthProperty));
        }

        [Create, RunLocal]
        private void Create()
        {
            Key = Guid.Empty;
            base.Child_Create();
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
                    DateTimeUpdated = DateTimeUpdated,
                    IsCompleted = IsCompleted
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

