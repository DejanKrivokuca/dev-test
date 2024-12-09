using System;
using System.ComponentModel.DataAnnotations;

namespace Ignyte.MOTB.DataAccess.GroupToTournaments
{
    public class GroupToTournamentDTO
    {
        public Guid? Key { get; set; }

        public Guid TGroupKey { get; set; }

        public Guid TTournamentKey { get; set; }

        public Guid TGameTypeKey { get; set; }

        public string GameTypeName { get; set; } = "";

        public int Players { get; set; } = 0;

        public Guid TMessageBoard { get; set; }
        public int MaxEntriesPerPlayer { get; set; } = 1;

        public bool IncludesPrizePool { get; set; } = false; 

        public string EntryPaymentMethod { get; set; } = string.Empty;

        public decimal EntryPrice { get; set; }

        public DateTime TStamp { get; set; } = DateTime.UtcNow;
        public DateTime DateCreated { get; set; } = DateTime.UtcNow;

        public string CreatedBy { get; set; } = Environment.UserName; 

        public string? LastUpdatedBy { get; set; }

        public string Source { get; set; } = AppDomain.CurrentDomain.FriendlyName;

        public string Name { get; set; } = "";
        public bool? IsPublic { get; set; }
        public string ShortName { get; set; } = "";
        public string TournamentName { get; set; } = "";
    }
}
