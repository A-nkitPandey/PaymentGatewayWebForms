namespace PaymentGatewayDemo.Models
{
    public class PaytmCheckoutContext
    {
        public string OrderId { get; set; }

        public string MerchantId { get; set; }

        public string TransactionToken { get; set; }

        public string FormActionUrl { get; set; }
    }
}
