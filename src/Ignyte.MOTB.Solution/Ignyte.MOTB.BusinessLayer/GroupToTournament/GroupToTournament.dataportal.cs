using Csla;
using Ignyte.MOTB.DataAccess.GroupToTournaments;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ignyte.MOTB.BusinessLayer.Rules;
using System.Security.Cryptography.X509Certificates;
using System.Xml.Linq;

namespace Ignyte.MOTB.BusinessLayer.GroupToTournament
{
    public partial class GroupToTournament
    {

        [Create]
        private void Create()
        {
            Key = Guid.Empty;
            base.Child_Create();
        }

        [FetchChild]
        private void Fetch(GroupToTournamentDTO data)
        {
            Key = data.Key;
            TGroupKey = data.TGroupKey;
            TTournamentKey = data.TTournamentKey;
            TGameTypeKey = data.TGameTypeKey;
            MaxEntriesPerPlayer = data.MaxEntriesPerPlayer;
            IncludesPrizePool = data.IncludesPrizePool;
            EntryPaymentMethod = data.EntryPaymentMethod;
            EntryPrice = data.EntryPrice;
            TStamp = data.TStamp;
            DateCreated = data.DateCreated;
            CreatedBy = data.CreatedBy;
            LastUpdatedBy = data.LastUpdatedBy;
            Source = data.Source;
            Name = data.Name;
            TournamentName = data.TournamentName;
            GameTypeName = data.GameTypeName;
            Players = data.Players;
        }

        [Fetch]
        private void Fetch(Guid key, [Inject] IGroupToTournamentDal dal)
        {
            var data = dal.Fetch(key);
            using (BypassPropertyChecks)
                Csla.Data.DataMapper.Map(data, this);
            BusinessRules.CheckRules();
        }
    }
}
