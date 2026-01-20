using System.ComponentModel.DataAnnotations;
using Ignyte.MOTB.DataAccess.SharedModels;

namespace Ignyte.MOTB.DataAccess.GroupToTournamentViews;

public class GroupToTournamentViewDTO : BaseDTO
{
    [Required] public Guid Key { get; set; }

    [Required] public Guid TGroupKey { get; set; }

    [Required] public Guid TTournamentKey { get; set; }

    [Required] public Guid TGameTypeKey { get; set; }

    [Required] public Guid TMessageBoard { get; set; }

    [Required] public Guid LeaderTIdentityUserId { get; set; }

    [Required] public int MaxEntriesPerPlayer { get; set; }

    [Required] public int TotalEntries { get; set; }

    [Required] public bool IncludesPrizePool { get; set; }

    [Required] [StringLength(50)] public string EntryPaymentMethod { get; set; } = string.Empty;

    // Precision: 9, Scale: 2
    [Required] public decimal EntryPrice { get; set; }

    [Required] [StringLength(50)] public string GroupName { get; set; } = string.Empty;

    [Required] [StringLength(100)] public string TournamentName { get; set; } = string.Empty;

    [Required] public int Players { get; set; }

    [StringLength(50)] public string GameTypeName { get; set; } = string.Empty;

    [Required] public bool IsOfficial { get; set; }
    [Required] public bool IsSystem { get; set; } = false;

    [Required] public bool IsPublic { get; set; }

    [Required] public DateTime TournamentDateTimeStart { get; set; }

    public bool? IsTournamentStarted { get; set; }
}