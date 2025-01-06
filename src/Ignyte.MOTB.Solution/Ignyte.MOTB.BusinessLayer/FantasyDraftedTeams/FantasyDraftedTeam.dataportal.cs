using Csla;
using Ignyte.MOTB.DataAccess.FantasyDraftedTeams;
using Ignyte.MOTB.DataAccess.TournamentToTeams;

namespace Ignyte.MOTB.BusinessLayer.FantasyDraftedTeams
{
    public partial class FantasyDraftedTeam
    {
        [Create, RunLocal]
        private void Create()
        {
            Key = Guid.Empty;
            base.Child_Create();
        }

        [FetchChild]
        private void Fetch(FantasyDraftedTeamDTO data)
        {
            Key = data.Key;
            FantasyEntryKey = data.FantasyEntryKey;
            TeamKey = data.TeamKey;
            CreatedBy = data.CreatedBy ?? "";
            LastUpdatedBy = data.LastUpdatedBy;
        }

        //[Fetch]
        //private void Fetch(Guid key, [Inject] IFantasyDraftedTeamDal dal)
        //{
        //    var data = dal.Fetch(key);
        //    using (BypassPropertyChecks)
        //        Csla.Data.DataMapper.Map(data, this);
        //    BusinessRules.CheckRules();
        //}

        [Insert]
        private async Task Insert([Inject] IFantasyDraftedTeamDal dal)
        {
            using (BypassPropertyChecks)
            {
                var data = new FantasyDraftedTeamDTO()
                {
                    FantasyEntryKey = FantasyEntryKey,
                    TeamKey = TeamKey,
                    CreatedBy = CreatedBy
                };
                var result = await dal.InsertAsync(data);
                Key = result.Key;
            }
        }

        [Update]
        private void Update([Inject] IFantasyDraftedTeamDal dal)
        {
            using (BypassPropertyChecks)
            {
                var data = new FantasyDraftedTeamDTO()
                {
                    Key = Key,
                    FantasyEntryKey = FantasyEntryKey,
                    TeamKey = TeamKey,
                    LastUpdatedBy = LastUpdatedBy
                };
                dal.UpdateAsync(data);
            }
        }

        //[DeleteSelf]
        //private void DeleteSelf([Inject] IFantasyDraftedTeamDal dal)
        //{
        //    Delete(ReadProperty(KeyProperty), dal);
        //}

        [Delete]
        private void Delete(Guid key, [Inject] IFantasyDraftedTeamDal dal)
        {
            dal.DeleteAsync(key);
        }

        //[DeleteSelfChild]
        //private async Task DeleteSelfChild([Inject] IFantasyDraftedTeamDal dal)
        //{
        //    using (BypassPropertyChecks)
        //    {
        //        if (Key is not null) await dal.DeleteAsync(Key.Value);
        //    }
        //}

        [CreateChild]
        private void CreateChildWithValues(FantasyDraftedTeamDTO data)
        {
            Key = data.Key;
            FantasyEntryKey = data.FantasyEntryKey;
            TeamKey = data.TeamKey;
            CreatedBy = data.CreatedBy ?? "";
        }

        [UpdateChild]
        private async Task UpdateChild([Inject] IFantasyDraftedTeamDal dal)
        {
            using (BypassPropertyChecks)
            {
                var item = new FantasyDraftedTeamDTO()
                {
                    Key = Key,
                    FantasyEntryKey = FantasyEntryKey,
                    TeamKey = TeamKey,
                    LastUpdatedBy = LastUpdatedBy
                };
                await dal.UpdateAsync(item);
                Key = item.Key;
            }
        }
    }
}
