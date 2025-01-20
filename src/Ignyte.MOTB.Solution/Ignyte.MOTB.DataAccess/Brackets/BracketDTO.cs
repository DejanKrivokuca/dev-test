using Ignyte.MOTB.DataAccess.SharedModels;

namespace Ignyte.MOTB.DataAccess.Brackets
{
  public class BracketDTO : BaseDTO
    {
    public Guid? Key { get; set; }
    public DateTime? DateTimeCreated { get; set; }
    public DateTime? DateTimeUpdated { get; set; }
    public bool IsCompleted { get; set; }

    }
}

