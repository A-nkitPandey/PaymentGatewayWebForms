using System;

namespace PaymentGatewayDemo.Models
{
    public class PaymentTransactionDetail
    {
        public int PaymentTransactionId { get; set; }

        public string OrderId { get; set; }

        public string FullName { get; set; }

        public string Email { get; set; }

        public string Phone { get; set; }

        public string Address { get; set; }

        public string GatewayName { get; set; }

        public decimal Amount { get; set; }

        public string PaymentStatus { get; set; }

        public string GatewayReferenceNo { get; set; }

        public string ProviderOrderReference { get; set; }

        public string ProviderSessionToken { get; set; }

        public string ProviderRawResponse { get; set; }

        public string FailureReason { get; set; }

        public DateTime CreatedOn { get; set; }

        public DateTime? UpdatedOn { get; set; }
    }
}
