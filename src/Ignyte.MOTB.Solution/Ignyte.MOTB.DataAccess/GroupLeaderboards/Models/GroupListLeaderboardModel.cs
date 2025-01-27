using System.ComponentModel.DataAnnotations;
using Ignyte.MOTB.DataAccess.SharedModels;

namespace Ignyte.MOTB.DataAccess.GroupLeaderboards.Models;

public partial class GroupListLeaderboardModel : IModel
{
    public int Id { get; set; }

    [MaxLength(64)] public string? Name { get; set; }

    public bool? IsPublic { get; set; }
    public int Players { get; set; }
    public int AvgPoints { get; set; }
}
