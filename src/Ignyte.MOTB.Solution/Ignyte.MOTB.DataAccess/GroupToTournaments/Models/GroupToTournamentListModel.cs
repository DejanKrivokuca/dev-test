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

    // Dodavanje nedostajućih property-ja iz GroupToTournamentDTO
    [Range(1, int.MaxValue, ErrorMessage = "Max entries per player must be at least 1.")]
    public int MaxEntriesPerPlayer { get; set; } = 1;

    public bool IncludesPrizePool { get; set; } = false;

    [StringLength(50, ErrorMessage = "Entry payment method must not exceed 50 characters.")]
    public string EntryPaymentMethod { get; set; } = string.Empty;

    [Range(0, double.MaxValue, ErrorMessage = "Entry price must be non-negative.")]
    public decimal EntryPrice { get; set; }

    public DateTime TStamp { get; set; } = DateTime.UtcNow;

    public DateTime DateCreated { get; set; } = DateTime.UtcNow;

    [StringLength(50, ErrorMessage = "CreatedBy must not exceed 50 characters.")]
    public string CreatedBy { get; set; } = Environment.UserName;

    [StringLength(50, ErrorMessage = "LastUpdatedBy must not exceed 50 characters.")]
    public string? LastUpdatedBy { get; set; }

    [StringLength(50, ErrorMessage = "Source must not exceed 50 characters.")]
    public string Source { get; set; } = AppDomain.CurrentDomain.FriendlyName;
}
