namespace PaymentGatewayDemo.Models
{
    public class PaymentOrderResult
    {
        public string OrderId { get; set; }

        public string GatewayName { get; set; }

        public decimal Amount { get; set; }

        public string PaymentStatus { get; set; }
    }
}
