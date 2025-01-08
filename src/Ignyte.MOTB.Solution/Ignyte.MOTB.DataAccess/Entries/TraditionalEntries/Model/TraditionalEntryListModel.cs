using System.ComponentModel.DataAnnotations;
using Ignyte.MOTB.DataAccess.SharedModels;

namespace Ignyte.MOTB.DataAccess.Entries.TraditionalEntries.Model;

public partial class TraditionalEntryListModel : IModel
{
    public int Id { get; set; }

    [MaxLength(64)] public string? Name { get; set; }

    [MaxLength(64)] public string? Value { get; set; }

    [MaxLength(64)] public string? Description { get; set; }
}

