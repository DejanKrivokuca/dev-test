using Ignyte.MOTB.DataAccess.SharedModels;

namespace Ignyte.MOTB.DataAccess.Entries.TraditionalEntries.Model;

public class TraditionalEntryListWithTotalCountModel : IModel
{
    public int TotalCount { get; set; } = 0;

    public List<TraditionalEntryDTO> TraditionalEntryList { get; set; } = [];


}

