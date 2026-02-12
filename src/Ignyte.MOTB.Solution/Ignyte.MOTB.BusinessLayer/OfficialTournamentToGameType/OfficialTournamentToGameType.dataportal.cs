using Csla;
using Ignyte.MOTB.DataAccess.GroupToTournaments;
using Ignyte.MOTB.DataAccess.OfficialTournamentToGameTypes;
using Ignyte.MOTB.DataAccess.Settings;


namespace Ignyte.MOTB.BusinessLayer.OfficialTournamentToGameType
{
    public partial class OfficialTournamentToGameType
    {
        [Create]
        private void Create()
        {
            Key = Guid.Empty;
            base.Child_Create();
        }

        [FetchChild]
        private void Fetch(OfficialTournamentToGameTypeDTO data)
        {
            Key = data.Key;
            TTournamentKey = data.TTournamentKey;
            TGameTypeKey = data.TGameTypeKey;
            TMessageBoard = data.TMessageBoard;
            Prizepool = data.Prizepool;
            FantasySalaryCup = data.FantasySalaryCup;
            IsPlayableOfficially = data.IsPlayableOfficially;
            IsPlayableByGroup = data.IsPlayableByGroup;
            CreatedBy = data.CreatedBy;
            LastUpdatedBy = data.LastUpdatedBy;
            ShowTeamRecords = data.ShowTeamRecords;
            MaxSpinCount = data.MaxSpinCount;
        }

        [Fetch]
        private void Fetch(Guid key, [Inject] IOfficialTournamentToGameTypeDal dal)
        {
            var data = dal.Fetch(key);
            using (BypassPropertyChecks)
                Csla.Data.DataMapper.Map(data, this);
            BusinessRules.CheckRules();
        }

        [Fetch]
        private void Fetch(Guid gameTypeKey, Guid tournamentKey, [Inject] IOfficialTournamentToGameTypeDal dal)
        {
            var data = dal.Fetch(gameTypeKey, tournamentKey);
            using (BypassPropertyChecks)
                Csla.Data.DataMapper.Map(data, this);
            BusinessRules.CheckRules();
        }

    }
}
