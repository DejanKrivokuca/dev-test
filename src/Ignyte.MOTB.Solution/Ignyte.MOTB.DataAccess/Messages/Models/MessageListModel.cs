using System.ComponentModel.DataAnnotations;
using Ignyte.MOTB.DataAccess.SharedModels;

namespace Ignyte.MOTB.DataAccess.Messages.Models;

public partial class MessageListModel : IModel
{
    public int Id { get; set; }

    [MaxLength(64)] public string? GroupName { get; set; }

    [MaxLength(512)] public string? Message { get; set; }

    public DateTime? DateCreated { get; set; }
    
    [MaxLength(64)] public string? UserFullName { get; set; }
}
