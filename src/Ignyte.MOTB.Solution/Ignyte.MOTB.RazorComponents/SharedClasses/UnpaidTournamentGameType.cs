using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ignyte.MOTB.RazorComponents.SharedClasses
{
    /// <summary>
    /// Data for a single unpaid tournament-gametype pair
    /// </summary>
    public class UnpaidTournamentGameType
    {
        public Guid TournamentKey { get; set; }
        public Guid GameTypeKey { get; set; }
        public int MaxEntriesPerPlayer { get; set; }
        public Guid? ExistingGTTKey { get; set; }  // If GTT already exists (free join)
    }
}
