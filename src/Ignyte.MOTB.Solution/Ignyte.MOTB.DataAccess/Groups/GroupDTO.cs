using Ignyte.MOTB.DataAccess.GroupToTournaments;
using Ignyte.MOTB.DataAccess.SharedModels;

using System.ComponentModel.DataAnnotations;

namespace Ignyte.MOTB.DataAccess.Groups
{
    public class GroupDTO : BaseDTO
    {
        public Guid? Key { get; set; }
        public Guid LeaderTIdentityUserId { get; set; }
        public Guid? SubscriptionTStripePlanKey { get; set; }
        public Guid MessageBoardKey { get; set; }
        public string Name { get; set; } = "";
        public bool? IsPublic { get; set; }
        public string ShortName { get; set; } = "";
        public int NumberOfMembers { get; set; }
        public int NumberOfTournaments { get; set; }
        public string TournamentName { get; set; } = "";
        public decimal TournamentEntryPrice { get; set; } = 0;
        public bool IsOfficial { get; set; } = false;
        public bool IsSystem { get; set; } = false;
        public bool AllActiveTournamentsPaid { get; set; } = false;
        public bool AllActiveTournamentsPerGameTypePaid { get; set; } = false;
        public int NumberOfActiveTournaments { get; set; } = 0;
        public bool IsSubscriptionActive { get; set; } = false;
        public bool IsSubscriptionExpired { get; set; } = false;
        public DateTime DateCreated { get; set; }
        public int Place { get; set; } = 0;
        public Guid? TTournamentKey { get; set; }
        public Guid? TGameTypeKey { get; set; }
        public int MaxEntriesPerPlayer { get; set; } = 1;
        /// <summary>
        /// Key of the GroupToTournament record created during InsertPrivateGroupJoinToTournamentAsync.
        /// Used to track the specific tournament+gameType association for payment records.
        /// </summary>
        public Guid? TGroupToTournamentKey { get; set; }
    }
}
