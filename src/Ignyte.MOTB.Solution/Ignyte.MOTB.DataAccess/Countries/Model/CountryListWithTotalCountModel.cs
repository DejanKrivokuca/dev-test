using Ignyte.MOTB.DataAccess.SharedModels;

namespace Ignyte.MOTB.DataAccess.Countries.Model;

public class CountryListWithTotalCountModel : IModel
{
    public int TotalCount { get; set; } = 0;

    public List<CountryDTO> CountryList { get; set; } = [];


}
