using Ignyte.MOTB.DataAccess.Conferences.Models;
using Ignyte.MOTB.DataAccess.Conferences.Query;

namespace Ignyte.MOTB.DataAccess.Conferences
{
    public interface IConferenceDal
    {
        Task<List<ConferenceDTO>> FetchAsync();
        List<ConferenceDTO> Fetch();

        Task<List<ConferenceDTO>> FetchAsync(string nameFilter);
        List<ConferenceDTO> Fetch(string nameFilter);

        Task<ConferenceListWithTotalCountModel> FetchPagedAsync(ConferenceListQueryPageObject conferenceListQueryPageObject);
        ConferenceListWithTotalCountModel FetchPaged(ConferenceListQueryPageObject conferenceListQueryPageObject);

        Task<int> FetchPagedTotalCountAsync(ConferenceListQueryPageObject conferenceListQueryPageObject);
        int FetchPagedTotalCount(ConferenceListQueryPageObject conferenceListQueryPageObject);

        Task<ConferenceDTO> FetchAsync(Guid key);
        ConferenceDTO Fetch(Guid key);

        Task<ConferenceDTO> InsertAsync(ConferenceDTO conference);
        Task<ConferenceDTO> UpdateAsync(ConferenceDTO conference);
        Task<bool> DeleteAsync(Guid key);

        Task<bool> ExistsAsync(Guid key);
    }
}
