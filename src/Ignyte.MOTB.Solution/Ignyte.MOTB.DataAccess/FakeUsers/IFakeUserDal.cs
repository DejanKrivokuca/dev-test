using Ignyte.MOTB.DataAccess.FakeUsers.Model;
using Ignyte.MOTB.DataAccess.FakeUsers.Query;

namespace Ignyte.MOTB.DataAccess.FakeUsers
{
    public interface IFakeUserDal
    {
        List<FakeUserDTO> Fetch();
        Task<List<FakeUserDTO>> FetchAsync();

        List<FakeUserDTO> Fetch(string nameFilter);
        Task<List<FakeUserDTO>> FetchAsync(string nameFilter);
		
        FakeUserDTO Fetch(Guid key);
        Task<FakeUserDTO> FetchAsync(Guid key);

        FakeUserListWithTotalCountModel FetchPaged(FakeUserListQueryPageObject fakeUserListQueryPageObject);
        Task<FakeUserListWithTotalCountModel> FetchPagedAsync(FakeUserListQueryPageObject fakeUserListQueryPageObject);

        int FetchPagedTotalCount(FakeUserListQueryPageObject fakeUserListQueryPageObject);
        Task<int> FetchPagedTotalCountAsync(FakeUserListQueryPageObject fakeUserListQueryPageObject);

        Task<FakeUserDTO> InsertAsync(FakeUserDTO fakeUser);
        Task<FakeUserDTO> UpdateAsync(FakeUserDTO fakeUser);
        Task<bool> DeleteAsync(Guid key);
    }
}

