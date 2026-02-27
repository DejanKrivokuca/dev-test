using Ignyte.MOTB.DataAccess.SharedModels;

namespace Ignyte.MOTB.DataAccess.Conferences.Models;

public class ConferenceListWithTotalCountModel : IModel
{
    public int TotalCount { get; set; } = 0;
    public List<ConferenceDTO> ConferenceList { get; set; } = [];
}
