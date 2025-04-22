using Ignyte.MOTB.DataAccess.SharedModels;

namespace Ignyte.MOTB.DataAccess.PaymentRecords.Model;

public class PaymentRecordListWithTotalCountModel : IModel
{
    public int TotalCount { get; set; } = 0;

    public List<PaymentRecordDTO> PaymentRecordList { get; set; } = [];


}

