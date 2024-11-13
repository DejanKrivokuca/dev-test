using Ignyte.MOTB.DataAccess.Countries.Model;
using Ignyte.MOTB.DataAccess.Countries.Query;

namespace Ignyte.MOTB.DataAccess.Countries
{
    public interface ICountryDal
    {
        Task<List<CountryDTO>> FetchAsync();
        List<CountryDTO> Fetch();

        Task<List<CountryDTO>> FetchAsync(string nameFilter);
        List<CountryDTO> Fetch(string nameFilter);

        Task<CountryListWithTotalCountModel> FetchAsyncPaged(CountryListQueryPageObject countryListQueryPageObject);
        CountryListWithTotalCountModel FetchPaged(CountryListQueryPageObject countryListQueryPageObject);

        Task<int> FetchAsyncPagedTotalCount(CountryListQueryPageObject countryListQueryPageObject);
        int FetchPagedTotalCount(CountryListQueryPageObject countryListQueryPageObject);

        Task<CountryDTO> FetchAsync(Guid key);
        CountryDTO Fetch(Guid key);

        Task<CountryDTO> InsertAsync(CountryDTO country);
        Task<CountryDTO> UpdateAsync(CountryDTO country);
        Task<bool> DeleteAsync(Guid key);
    }
}
