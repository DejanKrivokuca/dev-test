using Ignyte.MOTB.DataAccess.GroupToTournaments;
using Ignyte.MOTB.DataAccess.PaymentRecords.Model;
using Ignyte.MOTB.DataAccess.PaymentRecords.Query;

namespace Ignyte.MOTB.DataAccess.PaymentRecords
{
    public interface IPaymentRecordDal
    {
        List<PaymentRecordDTO> Fetch();
        Task<List<PaymentRecordDTO>> FetchAsync();

        List<PaymentRecordDTO> Fetch(string nameFilter);
        Task<List<PaymentRecordDTO>> FetchAsync(string nameFilter);
        
        PaymentRecordDTO Fetch(Guid key);
        Task<PaymentRecordDTO> FetchAsync(Guid key);

        PaymentRecordListWithTotalCountModel FetchPaged(PaymentRecordListQueryPageObject paymentRecordListQueryPageObject);
        Task<PaymentRecordListWithTotalCountModel> FetchPagedAsync(PaymentRecordListQueryPageObject paymentRecordListQueryPageObject);

        int FetchPagedTotalCount(PaymentRecordListQueryPageObject paymentRecordListQueryPageObject);
        Task<int> FetchPagedTotalCountAsync(PaymentRecordListQueryPageObject paymentRecordListQueryPageObject);

        Task<PaymentRecordDTO> InsertAsync(PaymentRecordDTO paymentRecord);
        Task<PaymentRecordDTO> UpdateAsync(PaymentRecordDTO paymentRecord);
        Task<bool> DeleteAsync(Guid key);
        Task<List<PaymentRecordDTO?>> FetchByGroupId(Guid groupId);
    }
}

