using Csla;
using Csla.Data;
using Csla.Rules.CommonRules;
using Ignyte.MOTB.BusinessLayer.Rules;
using Ignyte.MOTB.BusinessLayer.Service;
using Ignyte.MOTB.BusinessLayer.TournamentToTeams;
using Ignyte.MOTB.DataAccess.OfficialTournamentToGameTypes;
using Ignyte.MOTB.DataAccess.Tournaments;
using Ignyte.MOTB.DataAccess.SharedConstants;

namespace Ignyte.MOTB.BusinessLayer.Tournaments
{
    public partial class TournamentForGroup
    {
        protected override void AddBusinessRules()
        {
            base.AddBusinessRules();
        }

        [FetchChild]
        private void FetchChild
            (TournamentForGroupDTO data, [Inject] IChildDataPortalFactory childPortalFactory)
        {
            var childDataPortal = childPortalFactory.GetPortal<TournamentToTeamList>();

            Key = data.Key;
            Name = data.Name;
            DateTimeStart = data.DateTimeStart;
            DateTimeEnd = data.DateTimeEnd;
            Year = data.Year;
            TSportKey = data.TSportKey;
            SportName = data.SportName;
            MasterTBracketKey = data.MasterTBracketKey;
            TBracketSizeKey = data.TBracketSizeKey;
            BracketSize = data.BracketSize;
            MaxEntriesPerPlayer = data.MaxEntriesPerPlayer;
            LoadProperty(TournamentToTeamItemsProperty, childDataPortal.FetchChild(data.Key));
            GameType = data.GameType;
            TotalEntryCount = data.TotalEntryCount;
            DistinctUserCount = data.DistinctUserCount;
            IsStarted = data.IsStarted;
            IsFinished = data.IsFinished;
            IsPublished = data.IsPublished;
            IsCreateEntryActionAllowed = data.IsCreateEntryActionAllowed;
        }
    }
}
