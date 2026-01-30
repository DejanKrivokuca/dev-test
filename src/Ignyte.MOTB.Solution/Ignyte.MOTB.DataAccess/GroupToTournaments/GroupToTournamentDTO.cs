using Ignyte.MOTB.DataAccess.SharedModels;
using System;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace Ignyte.MOTB.DataAccess.GroupToTournaments
{
    public class GroupToTournamentDTO : BaseDTO
    {
        public Guid? Key { get; set; }

        public Guid TGroupKey { get; set; }

        public Guid TTournamentKey { get; set; }

        public Guid TGameTypeKey { get; set; }

        public string GameTypeName { get; set; } = "";

        public int Players { get; set; } = 0;

        public Guid TMessageBoard { get; set; }
        public int MaxEntriesPerPlayer { get; set; } = 1;
        public int CreatedEntriesPerPlayer { get; set; } = 0;

        public bool IncludesPrizePool { get; set; } = false;

        public string EntryPaymentMethod { get; set; } = string.Empty;

        public decimal EntryPrice { get; set; } = 0.00m;

        public decimal OfficialTournamentPrizePool { get; set; } = 0.00m;

        public DateTime TStamp { get; set; } = DateTime.UtcNow;
        public DateTime DateCreated { get; set; } = DateTime.UtcNow;

        public string Source { get; set; } = AppDomain.CurrentDomain.FriendlyName;

        public string Name { get; set; } = "";
        public bool? IsPublic { get; set; }
        public bool? IsSystem { get; set; }
        public string ShortName { get; set; } = "";
        public string TournamentName { get; set; } = "";
        public DateTime TournamentDateTimeStart { get; set; } = DateTime.UtcNow;
        public Guid GroupLeaderId { get; set; }

        public static string[] PropertyIgnoreList = new[] { "GroupLeaderId" };

        public bool IsOfficial { get; set; } = false;
        public Guid LeaderTIdentityUserId { get; set; }
        public bool IsTournamentStarted { get; set; }
        public bool IsEntryInputActive { get; set; }
        public DateTime EntryDateTimeStart { get; set; } = DateTime.UtcNow;
        public DateTime EntryDateTimeEnd { get; set; } = DateTime.UtcNow;
    }
}
