using System.ComponentModel.DataAnnotations;
using Ignyte.MOTB.DataAccess.SharedModels;

namespace Ignyte.MOTB.DataAccess.Leaderboards.Model;

public partial class LeaderboardListModel : IModel
{
    public int Id { get; set; }

    [MaxLength(64)] public string? EntryName { get; set; }
    [MaxLength(64)] public string? TournamentName { get; set; }
    [MaxLength(64)] public string? Year { get; set; }
    [MaxLength(64)] public string? Player { get; set; }
    public int Points { get; set; }
    public int PossiblePoints { get; set; }
    [MaxLength(64)] public string? GameType { get; set; }
    [MaxLength(64)] public string? Sport { get; set; }
}