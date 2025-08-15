using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ignyte.MOTB.DataAccess.Entries.Entries.Model
{
    public class EntryActionCheck
    {
        public EntryActionType ActionType { get; set; }
        public Guid UserId { get; set; }
        public Guid GroupToTournamentKey { get; set; }
        public Guid OfficialTournamentToGameTypeKey { get; set; }
    }
}
