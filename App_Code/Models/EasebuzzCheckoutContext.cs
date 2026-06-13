namespace PaymentGatewayDemo.Models
{
    public class EasebuzzCheckoutContext
    {
        public string OrderId { get; set; }

        public string TransactionId { get; set; }

        public string MerchantKey { get; set; }

        public string Amount { get; set; }

        public string ProductInfo { get; set; }

        public string FirstName { get; set; }

        public string Email { get; set; }

        public string Phone { get; set; }

        public string SuccessUrl { get; set; }

        public string FailureUrl { get; set; }

        public string Hash { get; set; }

        public string PaymentUrl { get; set; }
    }
}
