using System.ComponentModel.DataAnnotations;
using Ignyte.MOTB.DataAccess.SharedModels;

namespace Ignyte.MOTB.DataAccess.FakeUsers.Model;

public partial class FakeUserListModel : IModel
{
    public int Id { get; set; }

    [MaxLength(64)] public string? Name { get; set; }

    [MaxLength(64)] public string? Value { get; set; }

    [MaxLength(64)] public string? Description { get; set; }
}

