using System;

namespace PaymentGatewayDemo.Models
{
    public class PaymentRequest
    {
        public string FullName { get; set; }

        public string Email { get; set; }

        public string Phone { get; set; }

        public string Address { get; set; }

        public decimal Amount { get; set; }

        public string OrderId { get; set; }

        public DateTime CreatedOn { get; set; }
    }
}
