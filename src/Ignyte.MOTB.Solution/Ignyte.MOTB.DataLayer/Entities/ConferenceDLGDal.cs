using Ignyte.MOTB.DataAccess;
using Ignyte.MOTB.DataAccess.Conferences;
using Ignyte.MOTB.DataAccess.Conferences.Query;
using Microsoft.AspNetCore.Components.QuickGrid;
using Microsoft.IdentityModel.Tokens;
using System.Diagnostics.CodeAnalysis;
using Ignyte.MOTB.DataAccess.Conferences.Models;
using Microsoft.Extensions.Logging;

namespace Ignyte.MOTB.DataLayer.Entities
{
    public class ConferenceDLGDal : IConferenceDal
    {
        private ILogger<ConferenceDLGDal> _logger;

        public ConferenceDLGDal(ILogger<ConferenceDLGDal> logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// Async fetch of all elements
        /// </summary>
        /// <returns></returns>
        public async Task<List<ConferenceDTO>> FetchAsync()
        {
            var dbConferences = await TConference.SelectAllAsync();
            var result = from dbConference in dbConferences
                         select CreateDTOForFetch(dbConference);
            return result.ToList();
        }

        /// <summary>
        /// Fetch of all elements
        /// </summary>
        /// <returns></returns>
        public List<ConferenceDTO> Fetch()
        {
            var dbConferences = TConference.SelectAll();
            var result = from dbConference in dbConferences
                         select CreateDTOForFetch(dbConference);
            return result.ToList();
        }

        /// <summary>
        /// Async fetch of elements filtered by Name
        /// </summary>
        /// <param name="nameFilter"></param>
        /// <returns></returns>
        public async Task<List<ConferenceDTO>> FetchAsync(string nameFilter)
        {
            var dbConferences = await TConference.SelectByFieldAsync("Name", nameFilter);
            var result = from dbConference in dbConferences
                         select CreateDTOForFetch(dbConference);
            return result.ToList();
        }

        /// <summary>
        /// Fetch of elements filtered by Name
        /// </summary>
        /// <param name="nameFilter"></param>
        /// <returns></returns>
        public List<ConferenceDTO> Fetch(string nameFilter)
        {
            var dbConferences = TConference.SelectByField("Name", nameFilter);
            var result = from dbConference in dbConferences
                         select CreateDTOForFetch(dbConference);
            return result.ToList();
        }

        /// <summary>
        /// Async fetch of elements filtered by Key
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        /// <exception cref="DataNotFoundException"></exception>
        public async Task<ConferenceDTO> FetchAsync(Guid key)
        {
            var dbConference = await TConference.SelectOneAsync(new TConferencePrimaryKey(key));
            if (dbConference == null)
                throw new DataNotFoundException("Conference");
            var result = CreateDTOForFetch(dbConference);

            return result;
        }

        /// <summary>
        /// Fetch of elements filtered by Key
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        /// <exception cref="DataNotFoundException"></exception>
        public ConferenceDTO Fetch(Guid key)
        {
            var dbConference = TConference.SelectOne(new TConferencePrimaryKey(key));
            if (dbConference == null)
                throw new DataNotFoundException("Conference");
            var result = CreateDTOForFetch(dbConference);

            return result;
        }

        /// <summary>
        /// Async paged fetch filtered by predict
        /// </summary>
        /// <param name="conferenceListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<ConferenceListWithTotalCountModel> FetchPagedAsync(ConferenceListQueryPageObject conferenceListQueryPageObject)
        {
            if (conferenceListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (conferenceListQueryPageObject.Take <= 0) return new ConferenceListWithTotalCountModel();

                var predict = CreatePredict(conferenceListQueryPageObject);

                var dbConferenceTotalCount = await GetCountOverPredictAsync(predict);

                var sortByWithDirection = GetSortByWithDirection(conferenceListQueryPageObject);

                // Calculate total pages
                var totalPages =
                    (int)Math.Ceiling((double)dbConferenceTotalCount / (int)conferenceListQueryPageObject.Take);

                var pageSize = conferenceListQueryPageObject.Take;
                var goToPage = (conferenceListQueryPageObject.Take + conferenceListQueryPageObject.Skip) /
                               conferenceListQueryPageObject.Take;

                if (goToPage > totalPages || goToPage <= 0)
                {
                    goToPage = 1;
                }

                var dbConferenceDTOList = await CreateListOverPredictAsync(predict, (int)goToPage, (int)pageSize, sortByWithDirection);

                return new ConferenceListWithTotalCountModel()
                { TotalCount = dbConferenceTotalCount, ConferenceList = dbConferenceDTOList };
            }

            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {conferenceListQueryPageObject.Take}, pageCountParameter: {conferenceListQueryPageObject.Skip}");
        }

        /// <summary>
        /// Paged fetch filtered by predict
        /// </summary>
        /// <param name="conferenceListQueryPageObject"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public ConferenceListWithTotalCountModel FetchPaged(ConferenceListQueryPageObject conferenceListQueryPageObject)
        {
            if (conferenceListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (conferenceListQueryPageObject.Take <= 0) return new ConferenceListWithTotalCountModel();

                var predict = CreatePredict(conferenceListQueryPageObject);
                var dbConferenceTotalCount = GetCountOverPredict(predict);

                var sortByWithDirection = GetSortByWithDirection(conferenceListQueryPageObject);

                // Calculate total pages
                var totalPages =
                    (int)Math.Ceiling((double)dbConferenceTotalCount / (int)conferenceListQueryPageObject.Take);

                var pageSize = conferenceListQueryPageObject.Take;
                var goToPage = (conferenceListQueryPageObject.Take + conferenceListQueryPageObject.Skip) /
                               conferenceListQueryPageObject.Take;

                if (goToPage > totalPages || goToPage <= 0)
                {
                    goToPage = 1;
                }

                var dbConferenceDTOList = CreateListOverPredict(predict, (int)goToPage, (int)pageSize, sortByWithDirection);

                return new ConferenceListWithTotalCountModel()
                { TotalCount = dbConferenceTotalCount, ConferenceList = dbConferenceDTOList };
            }

            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {conferenceListQueryPageObject.Take}, pageCountParameter: {conferenceListQueryPageObject.Skip}");
        }

        /// <summary>
        /// Async fetch of total count filtered by predict
        /// </summary>
        public async Task<int> FetchPagedTotalCountAsync(ConferenceListQueryPageObject conferenceListQueryPageObject)
        {
            if (conferenceListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (conferenceListQueryPageObject.Take <= 0) return 0;

                var predict = CreatePredict(conferenceListQueryPageObject);

                return await GetCountOverPredictAsync(predict);
            }

            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {conferenceListQueryPageObject.Take}, pageCountParameter: {conferenceListQueryPageObject.Skip}");
        }

        /// <summary>
        /// Fetch of total count filtered by predict
        /// </summary>
        public int FetchPagedTotalCount(ConferenceListQueryPageObject conferenceListQueryPageObject)
        {
            if (conferenceListQueryPageObject is { Take: >= 0, Skip: >= 0 })
            {
                if (conferenceListQueryPageObject.Take <= 0) return 0;

                var predict = CreatePredict(conferenceListQueryPageObject);
                return GetCountOverPredict(predict);
            }
            throw new Exception(
                $"pageSizeParameter, pageCountParameter can not be negative value, pageSizeParameter: {conferenceListQueryPageObject.Take}, pageCountParameter: {conferenceListQueryPageObject.Skip}");
        }

        /// <summary>
        /// Async insert
        /// </summary>
        public async Task<ConferenceDTO> InsertAsync(ConferenceDTO conference)
        {
            TransactionHelper.BeginTransaction();

            try
            {
                var dbConference =
                new TConference()
                {
                    TSportKey = conference.TSportKey,
                    Name = conference.Name,
                    Abbreviation = conference.Abbreviation,
                    Category = conference.Category,
                    CreatedBy = conference.CreatedBy,
                };

                await dbConference.InsertAsync(true);
                conference.Key = dbConference.Key;
                TransactionHelper.CommitTransaction();
            }
            catch (Exception ex)
            {
                TransactionHelper.RollbackTransaction();
                throw;
            }

            return await Task.FromResult(conference);
        }

        /// <summary>
        /// Async update
        /// </summary>
        public async Task<ConferenceDTO> UpdateAsync(ConferenceDTO conference)
        {
            TransactionHelper.BeginTransaction();
            try
            {

                if (await TConference.ExistsAsync(new TConferencePrimaryKey(conference.Key)))
                {
                    var dbConference = await TConference.SelectOneAsync(new TConferencePrimaryKey(conference.Key));
                    if (dbConference != null)
                    {
                        dbConference.TSportKey = conference.TSportKey;
                        dbConference.Name = conference.Name;
                        dbConference.Abbreviation = conference.Abbreviation;
                        dbConference.Category = conference.Category;
                        dbConference.LastUpdatedBy = conference.LastUpdatedBy;

                        await dbConference.UpdateAsync();
                    }
                }
                TransactionHelper.CommitTransaction();
            }
            catch (Exception ex)
            {
                TransactionHelper.RollbackTransaction();
                _logger.LogError($"Update Conference failed with {ex}");
                throw;
            }

            return await Task.FromResult(conference);
        }

        /// <summary>
        /// Async delete
        /// </summary>
        public async Task<bool> DeleteAsync(Guid key)
        {
            var elementDeleted = false;

            TransactionHelper.BeginTransaction();
            try
            {
                if (await TConference.ExistsAsync(new TConferencePrimaryKey(key)))
                {
                    await TConference.DeleteAsync(new TConferencePrimaryKey(key));
                }

                TransactionHelper.CommitTransaction();
                elementDeleted = true;
            }
            catch (Exception ex)
            {
                TransactionHelper.RollbackTransaction();
                _logger.LogError("Delete Conference failed with {ExceptionObject}", ex);
                throw;
            }

            return await Task.FromResult(elementDeleted);
        }

        /// <summary>
        /// Check if exists
        /// </summary>
        public async Task<bool> ExistsAsync(Guid key)
        {
            return await TConference.ExistsAsync(new TConferencePrimaryKey(key));
        }

        /// <summary>
        /// Async create list of elements filtered by predict if exist otherwise list of all elements
        /// </summary>
        private static async Task<List<ConferenceDTO>> CreateListOverPredictAsync(string predict, [DisallowNull] int goToPage, int pageSize,
            string sortByWithDirection)
        {
            if (predict.IsNullOrEmpty())
            {
                return (await TConference.SelectAllPagedAsync(goToPage, pageSize, sortByWithDirection))
                    .Select(dbConference => CreateDTOForFetch(dbConference)).ToList();
            }
            else
            {
                return (await TConference.SelectByPredictPagedAsync(predict, (int)goToPage, (int)pageSize, sortByWithDirection))
                    .Select(dbConference => CreateDTOForFetch(dbConference)).ToList();
            }
        }

        /// <summary>
        /// Create list of elements filtered by predict if exist otherwise list of all elements
        /// </summary>
        private static List<ConferenceDTO> CreateListOverPredict(string predict, [DisallowNull] int goToPage, int pageSize,
            string sortByWithDirection)
        {
            if (predict.IsNullOrEmpty())
            {
                return TConference.SelectAllPaged(goToPage, pageSize, sortByWithDirection)
                    .Select(dbConference => CreateDTOForFetch(dbConference))
                    .ToList();
            }
            else
            {
                return TConference.SelectByPredictPaged(predict, (int)goToPage, (int)pageSize, sortByWithDirection)
                    .Select(dbConference => CreateDTOForFetch(dbConference))
                    .ToList();
            }
        }

        /// <summary>
        /// Create DTO as separate method
        /// </summary>
        private static ConferenceDTO CreateDTOForFetch(TConference conference)
        {
            return new ConferenceDTO()
            {
                Key = conference.Key,
                TSportKey = conference.TSportKey,
                Name = conference.Name,
                Abbreviation = conference.Abbreviation,
                Category = conference.Category,
                DataCollectorId = conference.DataCollectorId ?? "",
            };
        }

        /// <summary>
        /// Async get count of elements filtered by predict if exist otherwise get count of all elements
        /// </summary>
        private static async Task<int> GetCountOverPredictAsync(string predict)
        {
            if (predict.IsNullOrEmpty())
            {
                return await TConference.SelectAllCountAsync();
            }
            else
            {
                return await TConference.SelectAllCountByPredictAsync(predict);
            }
        }

        /// <summary>
        /// Get count of elements filtered by predict if exist otherwise get count of all elements
        /// </summary>
        private static int GetCountOverPredict(string predict)
        {
            if (predict.IsNullOrEmpty())
            {
                return TConference.SelectAllCount();
            }
            else
            {
                return TConference.SelectAllCountByPredict(predict);
            }
        }

        /// <summary>
        /// Helper method to map SortDirection enum to SQL direction string
        /// </summary>
        private string GetSortByWithDirection(ConferenceListQueryPageObject conferenceListQueryPageObject)
        {
            return string.IsNullOrWhiteSpace(conferenceListQueryPageObject.SortBy)
                ? string.Empty
                : $"[{conferenceListQueryPageObject.SortBy}]{GetSortDirection(conferenceListQueryPageObject.SortDirection)}";
        }

        /// <summary>
        /// Helper method to get sort direction
        /// </summary>
        private string GetSortDirection(SortDirection sortDirection) => sortDirection switch
        {
            SortDirection.Ascending => " ASC",
            SortDirection.Descending => " DESC",
            SortDirection.Auto => string.Empty,
            _ => throw new ArgumentOutOfRangeException(nameof(sortDirection), sortDirection, null)
        };

        /// <summary>
        /// Create predict
        /// </summary>
        private static string CreatePredict(ConferenceListQueryPageObject conferenceListQueryPageObject)
        {
            var parts = new List<string>();
            if (!string.IsNullOrEmpty(conferenceListQueryPageObject.NameSearchTerm))
                parts.Add($"[{TConferenceFields.Name}] LIKE '%{conferenceListQueryPageObject.NameSearchTerm}%'");
            if (!string.IsNullOrEmpty(conferenceListQueryPageObject.DataCollectorIdSearchTerm))
                parts.Add($"[{TConferenceFields.DataCollectorId}] LIKE '%{conferenceListQueryPageObject.DataCollectorIdSearchTerm}%'");
            return parts.Count > 0 ? string.Join(" AND ", parts) : "";
        }
    }
}
