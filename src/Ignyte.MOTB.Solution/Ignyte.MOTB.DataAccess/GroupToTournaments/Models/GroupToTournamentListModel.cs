using System.ComponentModel.DataAnnotations;
using Ignyte.MOTB.DataAccess.SharedModels;

namespace Ignyte.MOTB.DataAccess.GroupToTournaments.Models;

public partial class GroupToTournamentListModel : IModel
{
    public int Id { get; set; }
    public Guid TGroupKey { get; set; }
    public Guid TTournamentKey { get; set; }
    public Guid TGameTypeKey { get; set; }
    public Guid TMessageBoard { get; set; }
    [MaxLength(64)] public string? Name { get; set; }

    [MaxLength(64)] public string? ShortName { get; set; }

    public bool? IsPublic { get; set; }
}
