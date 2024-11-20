using System.ComponentModel.DataAnnotations;
using Ignyte.MOTB.DataAccess.SharedModels;

namespace Ignyte.MOTB.DataAccess.Groups.Models;

public partial class GroupListModel : IModel
{
    public int Id { get; set; }

    [MaxLength(64)] public string? Name { get; set; }

    [MaxLength(64)] public string? ShortName { get; set; }

    public bool? IsPublic { get; set; }
    public int NumberOfMembers { get; set; }
    public int NumberOfTournaments { get; set; }
    public string TournamentName { get; set; } = "";
}
