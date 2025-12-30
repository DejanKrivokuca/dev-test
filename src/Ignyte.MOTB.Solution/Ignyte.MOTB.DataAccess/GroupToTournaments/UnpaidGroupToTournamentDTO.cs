using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ignyte.MOTB.DataAccess.GroupToTournaments
{
    /// <summary>
    /// DTO for unpaid GroupToTournament entries.
    /// Used when switching from Free to PerTournamentPerGameTypeFee payment.
    /// </summary>
    public class UnpaidGroupToTournamentDTO
    {
        public Guid TournamentKey { get; set; }
        public Guid GameTypeKey { get; set; }
        public int? MaxEntriesPerPlayer { get; set; }
        public Guid ExistingGTTKey { get; set; }
    }
}
