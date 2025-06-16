using Ignyte.MOTB.DataAccess.SharedModels;

namespace Ignyte.MOTB.DataAccess.RandomPickEntries.Model;

public class RandomPickEntryListWithTotalCountModel : IModel
{
    public int TotalCount { get; set; } = 0;

    public List<RandomPickEntryDTO> RandomPickEntryList { get; set; } = [];


}

