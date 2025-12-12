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
        public Guid UserIdSearchTerm { get; set; }
        public Guid GroupIdSearchTerm { get; set; }
        public Guid TournamentIdSearchTerm { get; set; }
        public string FullUserNameSearchTerm { get; set; } = string.Empty;
        public string PaymentTypeSearchTerm { get; set; } = string.Empty;
        public string GroupNameSearchTerm { get; set; } = string.Empty;
        public string StripeStatusSearchTerm { get; set; } = string.Empty;
        public DateTime? FromDateTimePurchased { get; set; }
        public DateTime? ToDateTimePurchased { get; set; }
        public string WasSuccessSearchTerm { get; set; } = "All";
        public decimal StripeAmountSearchTerm { get; set; }

        /// <summary>
        /// Exact match filter by Stripe session/payment ID
        /// Used for post-checkout redirect to find the created group
        /// </summary>
        public string? StripeIdSearchTerm { get; set; }
    }
}

