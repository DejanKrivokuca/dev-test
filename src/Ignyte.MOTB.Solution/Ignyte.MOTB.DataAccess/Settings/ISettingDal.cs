using Ignyte.MOTB.DataAccess.Settings.Model;
using Ignyte.MOTB.DataAccess.Settings.Query;

namespace Ignyte.MOTB.DataAccess.Settings
{
    public interface ISettingDal
    {
        Task<List<SettingDTO>> FetchAsync();
        List<SettingDTO> Fetch();

        Task<List<SettingDTO>> FetchAsync(string nameFilter);
        List<SettingDTO> Fetch(string nameFilter);

        Task<SettingListWithTotalCountModel> FetchAsyncPaged(SettingListQueryPageObject settingListQueryPageObject);
        SettingListWithTotalCountModel FetchPaged(SettingListQueryPageObject settingListQueryPageObject);

        Task<int> FetchAsyncPagedTotalCount(SettingListQueryPageObject settingListQueryPageObject);
        int FetchPagedTotalCount(SettingListQueryPageObject settingListQueryPageObject);

        Task<SettingDTO> FetchAsync(Guid key);
        SettingDTO Fetch(Guid key);

        Task<SettingDTO> InsertAsync(SettingDTO setting);
        Task<SettingDTO> UpdateAsync(SettingDTO setting);
        Task<bool> DeleteAsync(Guid key);
    }
}
