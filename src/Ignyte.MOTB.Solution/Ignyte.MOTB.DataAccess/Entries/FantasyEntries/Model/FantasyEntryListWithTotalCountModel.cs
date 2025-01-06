using Ignyte.MOTB.DataAccess.Entries.FantasyEntries;
using Ignyte.MOTB.DataAccess.SharedModels;

namespace Ignyte.MOTB.DataAccess.FantasyEntries.Model;

public class FantasyEntryListWithTotalCountModel : IModel
{
    public int TotalCount { get; set; } = 0;

    public List<FantasyEntryDTO> FantasyEntryList { get; set; } = [];


}

