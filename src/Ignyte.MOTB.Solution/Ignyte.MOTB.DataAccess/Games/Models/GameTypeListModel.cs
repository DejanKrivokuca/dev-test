using System.ComponentModel.DataAnnotations;
using Ignyte.MOTB.DataAccess.SharedModels;

namespace Ignyte.MOTB.DataAccess.Games.Models;

public partial class GameTypeListModel : IModel
{
    public int Id { get; set; }

    [MaxLength(64)] public string? Name { get; set; }
}
