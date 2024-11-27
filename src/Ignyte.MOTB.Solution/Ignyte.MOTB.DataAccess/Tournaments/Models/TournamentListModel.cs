using System.ComponentModel.DataAnnotations;
using Ignyte.MOTB.DataAccess.SharedModels;

namespace Ignyte.MOTB.DataAccess.Tournaments.Models;

public partial class TournamentListModel: IModel
{
    public Guid? Key { get; set; }

    [MaxLength(64)] public string? Name { get; set; }

    public int Year { get; set; }

    public DateTime DateTimeStart { get; set; }
    public DateTime? DateTimeEnd { get; set; }

    public int MaxEntriesPerPlayer { get; set; }

    public int BracketSize { get; set; }

    [MaxLength(64)] public string? Description { get; set; }

    public Guid TSportKey { get; set; }

    public Guid? MasterTBracketKey { get; set; }
    public string? GameType { get; set; }

    public int TotalEntryCount { get; set; } = 0;
    public int DistinctUserCount { get; set; } = 0;
    
}
