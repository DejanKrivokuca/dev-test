using Ignyte.MOTB.DataAccess.SharedModels;

namespace Ignyte.MOTB.DataAccess.Entries.Model;

public class EntryListWithTotalCountModel : IModel
{
    public int TotalCount { get; set; } = 0;

    public List<EntryDTO> EntryList { get; set; } = [];


}

