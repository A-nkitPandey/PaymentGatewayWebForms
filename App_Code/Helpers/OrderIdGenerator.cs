using System;

namespace PaymentGatewayDemo.Helpers
{
    public static class OrderIdGenerator
    {
        public static string NewOrderId()
        {
            return "ORD-" + DateTime.UtcNow.ToString("yyyyMMddHHmmssfff") + "-" + Guid.NewGuid().ToString("N").Substring(0, 6).ToUpperInvariant();
        }
    }
}
