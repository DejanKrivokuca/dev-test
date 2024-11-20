using Csla;
using Ignyte.MOTB.DataAccess.Groups;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ignyte.MOTB.BusinessLayer.Rules;

namespace Ignyte.MOTB.BusinessLayer.Groups
{
    public partial class Group
    {
        protected override void AddBusinessRules()
        {
            base.AddBusinessRules();
            //BusinessRules.AddRule(new InfoText(NameProperty, "Group name (required)"));
            //BusinessRules.AddRule(new CheckCase(NameProperty));
            //BusinessRules.AddRule(new NoZAllowed(NameProperty));
            BusinessRules.AddRule(new LetterCountRule(NameProperty, NameLengthProperty));
        }

        [Create]
        private void Create()
        {
            Key = Guid.Empty;
            base.Child_Create();
        }

        [FetchChild]
        private void Fetch(GroupDTO data)
        {
            Key = data.Key;
            MessageBoardKey = data.MessageBoardKey;
            Name = data.Name;
            IsPublic = data.IsPublic;
            ShortName = data.ShortName;
            NumberOfMembers = data.NumberOfMembers;
            NumberOfTournaments = data.NumberOfTournaments;
            TournamentName = data.TournamentName;
        }

        [Fetch]
        private void Fetch(Guid key, [Inject] IGroupDal dal)
        {
            var data = dal.Fetch(key);
            using (BypassPropertyChecks)
                Csla.Data.DataMapper.Map(data, this);
            BusinessRules.CheckRules();
        }

        [Insert]
        private async Task Insert([Inject] IGroupDal dal)
        {
            using (BypassPropertyChecks)
            {
                var data = new GroupDTO()
                {
                    Name = Name,
                    IsPublic = IsPublic,
                    ShortName = ShortName ?? string.Empty
                };
                var result = await dal.InsertAsync(data);
                Key = result.Key;
            }
        }

        [Update]
        private void Update([Inject] IGroupDal dal)
        {
            using (BypassPropertyChecks)
            {
                var data = new GroupDTO()
                {
                    Key = Key,
                    Name = Name,
                    IsPublic = IsPublic,
                    ShortName = ShortName ?? string.Empty
                };
                dal.UpdateAsync(data);
            }
        }

        [DeleteSelf]
        private void DeleteSelf([Inject] IGroupDal dal)
        {
            Delete(ReadProperty(KeyProperty), dal);
        }

        [Delete]
        private void Delete(Guid key, [Inject] IGroupDal dal)
        {
            dal.DeleteAsync(key);
        }

        [DeleteSelfChild]
        private async Task DeleteSelfChild([Inject] IGroupDal dal)
        {
            using (BypassPropertyChecks)
            {
                if (Key is not null) await dal.DeleteAsync(Key.Value);
            }
        }

        [UpdateChild]
        private async Task UpdateChild([Inject] IGroupDal dal)
        {
            using (BypassPropertyChecks)
            {
                var item = new GroupDTO()
                {
                    Key = Key,
                    Name = Name,
                    IsPublic = IsPublic,
                    ShortName = ShortName ?? string.Empty
                    //GroupPricing = this.GroupPricing
                };
                await dal.UpdateAsync(item);
                Key = item.Key;
            }
        }
    }
}
