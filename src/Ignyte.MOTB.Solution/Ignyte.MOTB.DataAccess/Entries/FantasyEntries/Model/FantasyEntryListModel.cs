using System.ComponentModel.DataAnnotations;
using Ignyte.MOTB.DataAccess.SharedModels;

namespace Ignyte.MOTB.DataAccess.FantasyEntries.Model;

public partial class FantasyEntryListModel : IModel
{
    public int Id { get; set; }

    [MaxLength(64)] public string? Name { get; set; }

    [MaxLength(3)] public string? Code { get; set; }

    [MaxLength(3)] public string? PhoneCode { get; set; }
}

