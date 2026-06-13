namespace PaymentGatewayDemo.Models
{
    public class ProviderOrderContext
    {
        public string ProviderOrderReference { get; set; }

        public string ProviderSessionToken { get; set; }

        public string ProviderRawResponse { get; set; }
    }
}
