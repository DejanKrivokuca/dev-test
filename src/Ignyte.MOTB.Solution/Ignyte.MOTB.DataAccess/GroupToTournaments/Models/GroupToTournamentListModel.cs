using System.ComponentModel.DataAnnotations;
using Ignyte.MOTB.DataAccess.SharedModels;

namespace Ignyte.MOTB.DataAccess.GroupToTournaments.Models;

public partial class GroupToTournamentListModel : IModel
{
    public int Id { get; set; }
    public Guid TGroupKey { get; set; }
    public Guid TTournamentKey { get; set; }
    public Guid TGameTypeKey { get; set; }
    public string? GameTypeName { get; set; }
    public int Players { get; set; }
    public Guid TMessageBoard { get; set; }

    [MaxLength(64)]
    public string? Name { get; set; }

    [MaxLength(64)]
    public string? TournamentName { get; set; }

    [MaxLength(64)]
    public string? ShortName { get; set; }

    public bool? IsPublic { get; set; }

    public int MaxEntriesPerPlayer { get; set; } = 1;

    public bool IncludesPrizePool { get; set; } = false;

    public string EntryPaymentMethod { get; set; } = string.Empty;

    public decimal EntryPrice { get; set; }

    public DateTime TStamp { get; set; } = DateTime.UtcNow;

    public DateTime DateCreated { get; set; } = DateTime.UtcNow;

    public string CreatedBy { get; set; } = Environment.UserName;

    public string? LastUpdatedBy { get; set; }

    public string Source { get; set; } = AppDomain.CurrentDomain.FriendlyName;

    public bool IsOfficial { get; set; } = false;
}
