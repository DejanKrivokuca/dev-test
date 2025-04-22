using Microsoft.AspNetCore.Components.QuickGrid;

namespace Ignyte.MOTB.DataAccess.PaymentRecords.Query
{
    [Serializable]
    public class PaymentRecordListQueryPageObject
    {
        public int? Take { get; set; } = 10;
        public int Skip { get; set; } = 0;
        public string SortBy { get; set; } = "DateTimePurchased";
        public SortDirection SortDirection { get; set; } = SortDirection.Ascending;
        public string NameSearchTerm { get; set; } = "";
        public string ValueSearchTerm { get; set; } = "";
        public string DescriptionSearchTerm { get; set; } = "";


    }
}

