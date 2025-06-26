using Ignyte.MOTB.DataAccess.Banners.Model;
using Ignyte.MOTB.DataAccess.Banners.Query;

namespace Ignyte.MOTB.DataAccess.Banners
{
    public interface IBannerDal
    {
        List<BannerDTO> Fetch();
        Task<List<BannerDTO>> FetchAsync();

        List<BannerDTO> Fetch(string nameFilter);
        Task<List<BannerDTO>> FetchAsync(string nameFilter);
		
        BannerDTO Fetch(Guid key);
        Task<BannerDTO> FetchAsync(Guid key);

        BannerListWithTotalCountModel FetchPaged(BannerListQueryPageObject bannerListQueryPageObject);
        Task<BannerListWithTotalCountModel> FetchPagedAsync(BannerListQueryPageObject bannerListQueryPageObject);

        int FetchPagedTotalCount(BannerListQueryPageObject bannerListQueryPageObject);
        Task<int> FetchPagedTotalCountAsync(BannerListQueryPageObject bannerListQueryPageObject);

        Task<BannerDTO> InsertAsync(BannerDTO banner);
        Task<BannerDTO> UpdateAsync(BannerDTO banner);
        Task<bool> DeleteAsync(Guid key);
    }
}

