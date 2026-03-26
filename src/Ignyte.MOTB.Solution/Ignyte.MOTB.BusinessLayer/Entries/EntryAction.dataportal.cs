using Csla;
using Ignyte.MOTB.BusinessLayer.Service;
using Ignyte.MOTB.BusinessLayer.Users;
using Ignyte.MOTB.DataAccess.Entries.Entries.Model;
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
                var entryActionCheck = new EntryActionCheck()
                {
                    UserId = ea.TIdentityUserId,
                    GroupToTournamentKey = ea.TGroupToTournamentKey,
                    OfficialTournamentToGameTypeKey = ea.TOfficialTournamentToGameTypeKey
                };

                switch (ea.ActionName)
                {
                    case ActionService.Customer.FantasyEntry.CreateAction:
                        entryActionCheck.ActionType = EntryActionType.Create;   
                        var fantasyEntryCreate = fantasyEntryDal.InsertIsAllowed(entryActionCheck);
                        this.IsAllowed = fantasyEntryCreate.IsAllowed;
                        this.CreatedEntriesForUser = fantasyEntryCreate.CreatedEntries;
                        this.TotalCreatedEntriesForUser = fantasyEntryCreate.TotalCreatedEntries;
                        break;
                    case ActionService.Customer.FantasyEntry.UpdateAction:
                        entryActionCheck.ActionType = EntryActionType.Update;
                        var fantasyEntryUpdate = fantasyEntryDal.UpdateIsAllowed(entryActionCheck);
                        this.IsAllowed = fantasyEntryUpdate.IsAllowed;
                        break;
                    case ActionService.Customer.TraditionalEntry.CreateAction:
                        entryActionCheck.ActionType = EntryActionType.Create;
                        var traditionalEntryCreate = traditionalEntryDal.InsertIsAllowed(entryActionCheck);
                        this.IsAllowed = traditionalEntryCreate.IsAllowed;
                        this.CreatedEntriesForUser = traditionalEntryCreate.CreatedEntries;
                        this.TotalCreatedEntriesForUser = traditionalEntryCreate.TotalCreatedEntries;
                        break;
                    case ActionService.Customer.TraditionalEntry.UpdateAction:
                        entryActionCheck.ActionType = EntryActionType.Update;
                        var traditionalEntryUpdate = traditionalEntryDal.UpdateIsAllowed(entryActionCheck);
                        this.IsAllowed = traditionalEntryUpdate.IsAllowed;
                        break;
                    case ActionService.Customer.RandomPickEntry.CreateAction:
                        entryActionCheck.ActionType = EntryActionType.Create;
                        var randomPickEntryCreate = randomPickEntryDal.InsertIsAllowed(entryActionCheck);
                        this.IsAllowed = randomPickEntryCreate.IsAllowed;
                        this.CreatedEntriesForUser = randomPickEntryCreate.CreatedEntries;
                        this.TotalCreatedEntriesForUser = randomPickEntryCreate.TotalCreatedEntries;
                        break;
                    case ActionService.Customer.RandomPickEntry.UpdateAction:
                        entryActionCheck.ActionType = EntryActionType.Update;
                        var randomPickEntryUpdate = randomPickEntryDal.UpdateIsAllowed(entryActionCheck);
                        this.IsAllowed = randomPickEntryUpdate.IsAllowed;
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
