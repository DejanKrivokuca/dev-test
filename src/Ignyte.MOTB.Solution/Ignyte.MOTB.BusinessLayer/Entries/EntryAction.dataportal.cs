using Csla;
using Ignyte.MOTB.BusinessLayer.Service;
using Ignyte.MOTB.DataAccess.Entries.FantasyEntries;
using Ignyte.MOTB.DataAccess.Entries.TraditionalEntries;
using Ignyte.MOTB.DataAccess.RandomPickEntries;
using Ignyte.MOTB.DataAccess.SharedConstants;
using Ignyte.MOTB.DataAccess.Tournaments;

namespace Ignyte.MOTB.BusinessLayer.Entries
{
    public partial class EntryAction
    {
        [Create, RunLocal]
        private void Create()
        {
            this.IsAllowed = false;
            base.Child_Create();
        }

        [Fetch]
        private void FetchActionIsAllowed(EntryAction ea, [Inject] IFantasyEntryDal fantasyEntryDal, [Inject] ITraditionalEntryDal traditionalEntryDal, [Inject] IRandomPickEntryDal randomPickEntryDal)
        {
            using (BypassPropertyChecks)
            {
                Copy(ea);

                switch (ea.ActionName)
                {
                    case ActionService.Customer.FantasyEntry.CreateAction:
                        var entryActionModelFE = fantasyEntryDal.InsertIsAllowed(ea.TIdentityUserId, ea.TGroupToTournamentKey, ea.TOfficialTournamentToGameTypeKey);
                        this.IsAllowed = entryActionModelFE.IsAllowed;
                        this.CreatedEntriesForUser = entryActionModelFE.CreatedEntries;
                        break;
                    case ActionService.Customer.TraditionalEntry.CreateAction:
                        var entryActionModelTE = traditionalEntryDal.InsertIsAllowed(ea.TIdentityUserId, ea.TGroupToTournamentKey, ea.TOfficialTournamentToGameTypeKey);
                        this.IsAllowed = entryActionModelTE.IsAllowed;
                        this.CreatedEntriesForUser = entryActionModelTE.CreatedEntries;
                        break;
                    case ActionService.Customer.RandomPickEntry.CreateAction:
                        var entryActionModelRP = randomPickEntryDal.InsertIsAllowed(ea.TIdentityUserId, ea.TGroupToTournamentKey, ea.TOfficialTournamentToGameTypeKey);
                        this.IsAllowed = entryActionModelRP.IsAllowed;
                        this.CreatedEntriesForUser = entryActionModelRP.CreatedEntries;
                        break;
                    default:
                        break;
                }
            }

            BusinessRules.CheckRules();
        }

        [CreateChild]
        private void CreateChild
           (TournamentForGroupDTO data, [Inject] IChildDataPortalFactory childPortalFactory, [Inject] IFantasyEntryDal fantasyEntryDal, [Inject] ITraditionalEntryDal traditionalEntryDal, [Inject] IRandomPickEntryDal randomPickEntryDal)
        {
            this.TIdentityUserId = data.UserKey;
            this.TGroupToTournamentKey = data.GroupToTournamentKey;
            this.TOfficialTournamentToGameTypeKey = data.OfficialTournamentToGameTypeKey;
            this.ActionName = getActionName(data.GameTypeKey);

            this.FetchActionIsAllowed(this, fantasyEntryDal, traditionalEntryDal, randomPickEntryDal);
        }

        private string getActionName(Guid gameTypeKey)
        {
            var actionName = string.Empty;
            if (gameTypeKey == EntityConstants.GameTypes.Traditional)
            {
                actionName = ActionService.Customer.TraditionalEntry.CreateAction;
            }
            else if (gameTypeKey == EntityConstants.GameTypes.Fantasy)
            {
                actionName = ActionService.Customer.FantasyEntry.CreateAction;
            }
            else if (gameTypeKey == EntityConstants.GameTypes.RandomPick)
            {
                actionName = ActionService.Customer.RandomPickEntry.CreateAction;
            }
            else
            {
                actionName = string.Empty;
            }

            return actionName;
        }

        private void Copy(EntryAction tea)
        {
            this.TIdentityUserId = tea.TIdentityUserId;
            this.TGroupToTournamentKey = tea.TGroupToTournamentKey;
            this.TOfficialTournamentToGameTypeKey = tea.TOfficialTournamentToGameTypeKey;
            this.ActionName = tea.ActionName;
        }
    }
}
