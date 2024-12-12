using Ignyte.MOTB.DataAccess;
using System.Data.Odbc;
using Ignyte.MOTB.DataAccess.Countries;
using Ignyte.MOTB.DataAccess.Countries.Model;
using Ignyte.MOTB.DataAccess.Countries.Query;
using Microsoft.AspNetCore.Components.QuickGrid;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Extensions.Logging;

namespace Ignyte.MOTB.DataLayer.Entities
{
    public class CountryDLGDal : ICountryDal
    {
        private ILogger<CountryDLGDal> _logger;
        
        public CountryDLGDal(ILogger<CountryDLGDal> logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public async Task<List<CountryDTO>> FetchAsync()
        {

            var dbCountries = await TCountry.SelectAllAsync();
            var result = from r in dbCountries
                         select new CountryDTO()
                         {
                             Key = r.Key,
                             Name = r.Name,
                             Code = r.Code,
                             PhoneCode = r.PhoneCode
                         };
            return result.ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public List<CountryDTO> Fetch()
        {
            var dbCountries = TCountry.SelectAll();
            var result = from r in dbCountries
                         select new CountryDTO()
                         {
                             Key = r.Key,
                             Name = r.Name,
                             Code = r.Code,
                             PhoneCode = r.PhoneCode
                         };
            return result.ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="nameFilter"></param>
        /// <returns></returns>
        public async Task<List<CountryDTO>> FetchAsync(string nameFilter)
        {
            var dbCountries = await TCountry.SelectByFieldAsync("Name", nameFilter);
            var result = from r in dbCountries
                         select new CountryDTO
                         {
                             Key = r.Key,
                             Name = r.Name,
                             Code = r.Code,
                             PhoneCode = r.PhoneCode
                         };
            return result.ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="nameFilter"></param>
        /// <returns></returns>
        public List<CountryDTO> Fetch(string nameFilter)
        {
            var dbCountries = TCountry.SelectByField("Name", nameFilter);
            var result = from r in dbCountries
                         select new CountryDTO
                         {
                             Key = r.Key,
                             Name = r.Name,
                             Code = r.Code,
                             PhoneCode = r.PhoneCode
                         };
            return result.ToList();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="countryListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<CountryListWithTotalCountModel> FetchAsyncPaged(CountryListQueryPageObject countryListQueryPageObject)
        {
            if (countryListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (countryListQueryPageObject.Take <= 0) return new CountryListWithTotalCountModel();

                var predict = CreatePredict(countryListQueryPageObject);

                var dbCountryTotalCount =
                    await TCountry.SelectAllCountByPredictAsync(predict);

                // Assuming SortDirection is an enum with Ascending = 1, Descending = 2, Auto = 3
                var sortByWithDirection = string.IsNullOrWhiteSpace(countryListQueryPageObject.SortBy)
                    ? string.Empty
                    : $"[{countryListQueryPageObject.SortBy}]{GetSortDirection(countryListQueryPageObject.SortDirection)}";

                // Calculate total pages
                var totalPages =
                    (int)Math.Ceiling((double)dbCountryTotalCount / (int)countryListQueryPageObject.Take);

                var pageSize = countryListQueryPageObject.Take;
                var goToPage = (countryListQueryPageObject.Take + countryListQueryPageObject.Skip) /
                               countryListQueryPageObject.Take;

                if (goToPage > totalPages || goToPage <= 0)
                {
                    goToPage = 1;
                }

                var dbCountryDTOList = (await TCountry.SelectByPredictPagedAsync(predict,
                        (int)goToPage, (int)pageSize, sortByWithDirection))
                    .Select(element => new CountryDTO()
                    {
                        Name = element.Name,
                        PhoneCode = element.PhoneCode,
                        Code = element.Code,
                        Key = element.Key
                    }).ToList();
                return new CountryListWithTotalCountModel()
                { TotalCount = dbCountryTotalCount, CountryList = dbCountryDTOList };
            }

            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {countryListQueryPageObject.Take}, pageCountParameter: {countryListQueryPageObject.Skip}");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="countryListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public CountryListWithTotalCountModel FetchPaged(CountryListQueryPageObject countryListQueryPageObject)
        {
            if (countryListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (countryListQueryPageObject.Take <= 0) return new CountryListWithTotalCountModel();

                var predict = CreatePredict(countryListQueryPageObject);
                var dbCountryTotalCount =
                    TCountry.SelectAllCountByPredict(predict);

                // Assuming SortDirection is an enum with Ascending = 1, Descending = 2, Auto = 3
                var sortByWithDirection = string.IsNullOrWhiteSpace(countryListQueryPageObject.SortBy)
                    ? string.Empty
                    : $"[{countryListQueryPageObject.SortBy}]{GetSortDirection(countryListQueryPageObject.SortDirection)}";

                // Calculate total pages
                var totalPages =
                    (int)Math.Ceiling((double)dbCountryTotalCount / (int)countryListQueryPageObject.Take);

                var pageSize = countryListQueryPageObject.Take;
                var goToPage = (countryListQueryPageObject.Take + countryListQueryPageObject.Skip) /
                               countryListQueryPageObject.Take;

                if (goToPage > totalPages || goToPage <= 0)
                {
                    goToPage = 1;
                }

                var dbCountryDTOList = TCountry.SelectByPredictPaged(predict,
                        (int)goToPage, (int)pageSize, sortByWithDirection)
                    .Select(element => new CountryDTO()
                    {
                        Name = element.Name,
                        PhoneCode = element.PhoneCode,
                        Code = element.Code,
                        Key = element.Key
                    }).ToList();
                return new CountryListWithTotalCountModel()
                { TotalCount = dbCountryTotalCount, CountryList = dbCountryDTOList };
            }

            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {countryListQueryPageObject.Take}, pageCountParameter: {countryListQueryPageObject.Skip}");
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="countryListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<int> FetchAsyncPagedTotalCount(CountryListQueryPageObject countryListQueryPageObject)
        {
            if (countryListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (countryListQueryPageObject.Take <= 0) return 0;

                var predict = CreatePredict(countryListQueryPageObject);

                return await TCountry.SelectAllCountByPredictAsync(predict);

            }

            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {countryListQueryPageObject.Take}, pageCountParameter: {countryListQueryPageObject.Skip}");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="countryListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public int FetchPagedTotalCount(CountryListQueryPageObject countryListQueryPageObject)
        {
            if (countryListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (countryListQueryPageObject.Take <= 0) return 0;

                var predict = CreatePredict(countryListQueryPageObject);
                return TCountry.SelectAllCountByPredict(predict);
            }

            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {countryListQueryPageObject.Take}, pageCountParameter: {countryListQueryPageObject.Skip}");
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        /// <exception cref="DataNotFoundException"></exception>
        public async Task<CountryDTO> FetchAsync(Guid key)
        {
            var dbCountry = await TCountry.SelectOneAsync(new TCountryPrimaryKey(key));
            if (dbCountry == null)
                throw new DataNotFoundException("Project");
            var result =
                new CountryDTO
                {
                    Key = dbCountry.Key,
                    Name = dbCountry.Name,
                    Code = dbCountry.Code,
                    PhoneCode = dbCountry.PhoneCode
                };

            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        /// <exception cref="DataNotFoundException"></exception>
        public CountryDTO Fetch(Guid key)
        {
            var dbCountry = TCountry.SelectOne(new TCountryPrimaryKey(key));
            if (dbCountry == null)
                throw new DataNotFoundException("Project");
            var result =
                new CountryDTO
                {
                    Key = dbCountry.Key,
                    Name = dbCountry.Name,
                    Code = dbCountry.Code,
                    PhoneCode = dbCountry.PhoneCode
                };

            return result;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="country"></param>
        /// <returns></returns>
        public async Task<CountryDTO> InsertAsync(CountryDTO country)
        {
            // Begin the transaction context
            TransactionHelper.BeginTransaction();
            try
            {
                var dbCountry =
                new TCountry()
                {
                    Name = country.Name,
                    Code = country.Code,
                    PhoneCode = country.PhoneCode,
                    CreatedBy = country.CreatedBy
                };

                await dbCountry.InsertAsync(true);
                country.Key = dbCountry.Key;
                TransactionHelper.CommitTransaction();
            }
            catch (Exception ex)
            {
                // Rollback is automatic if scope.Complete() is not called
                TransactionHelper.RollbackTransaction();
                _logger.LogError($"Insert Country failed with {ex}");
                throw;
            }

            return await Task.FromResult(country);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="country"></param>
        /// <returns></returns>
        public async Task<CountryDTO> UpdateAsync(CountryDTO country)
        {
            // Begin the transaction context
            TransactionHelper.BeginTransaction();
            try
            {
                if (await TCountry.ExistsAsync(new TCountryPrimaryKey(country.Key)))
                {
                    var dbCountry = await TCountry.SelectOneAsync(new TCountryPrimaryKey(country.Key));
                    if (dbCountry != null)
                    {
                        dbCountry.PhoneCode = country.PhoneCode;
                        dbCountry.Name = country.Name;
                        dbCountry.Code = country.Code;
                        dbCountry.LastUpdatedBy = country.LastUpdatedBy;
                        await dbCountry.UpdateAsync();
                    }
                }

                TransactionHelper.CommitTransaction();
            }
            catch (Exception ex)
            {
                // Rollback is automatic if scope.Complete() is not called
                TransactionHelper.RollbackTransaction();
                _logger.LogError($"Update Country failed with {ex}");
                throw;
            }

            return await Task.FromResult(country);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public async Task<bool> DeleteAsync(Guid key)
        {

            // Begin the transaction context
            TransactionHelper.BeginTransaction();
            try
            {
                if (await TCountry.ExistsAsync(new TCountryPrimaryKey(key)))
                {
                    return await TCountry.DeleteAsync(new TCountryPrimaryKey(key));
                }


                TransactionHelper.CommitTransaction();
            }
            catch (Exception ex)
            {
                // Rollback is automatic if scope.Complete() is not called
                TransactionHelper.RollbackTransaction();
                _logger.LogError($"Delete Country failed with {ex}");
                throw;
            }

            return await Task.FromResult(false);
        }

        // Helper method to map SortDirection enum to SQL direction string
        private string GetSortDirection(SortDirection sortDirection) => sortDirection switch
        {
            SortDirection.Ascending => " ASC",
            SortDirection.Descending => " DESC",
            SortDirection.Auto => string.Empty,
            _ => throw new ArgumentOutOfRangeException(nameof(sortDirection), sortDirection, null)
        };

        /// <summary>
        /// 
        /// </summary>
        /// <param name="countryListQueryPageObject"></param>
        /// <returns></returns>
        private static string CreatePredict(CountryListQueryPageObject countryListQueryPageObject)
        {
            return
                $"[Name] LIKE '%{countryListQueryPageObject.NameSearchTerm}%' AND [PhoneCode] LIKE '%{countryListQueryPageObject.PhoneCodeSearchTerm}%' AND [Code] LIKE '%{countryListQueryPageObject.CodeSearchTerm}%'";
        }
    }
}
