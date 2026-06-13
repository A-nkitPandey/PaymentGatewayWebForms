using System;
using PaymentGatewayDemo.Data;
using PaymentGatewayDemo.Helpers;
using PaymentGatewayDemo.Models;

namespace PaymentGatewayDemo.Services
{
    public class PaymentGatewayService
    {
        private readonly PaymentRepository _paymentRepository;
        private readonly EasebuzzGatewayClient _easebuzzGatewayClient;
        private readonly PaytmGatewayClient _paytmGatewayClient;

        public PaymentGatewayService()
        {
            _paymentRepository = new PaymentRepository();
            _easebuzzGatewayClient = new EasebuzzGatewayClient();
            _paytmGatewayClient = new PaytmGatewayClient();
        }

        public PaymentOrderResult StartPayment(PaymentRequest request)
        {
            ValidateRequest(request);

            request.OrderId = OrderIdGenerator.NewOrderId();
            request.CreatedOn = DateTime.UtcNow;

            return _paymentRepository.CreatePaymentOrder(request);
        }

        public PaymentTransactionDetail GetPayment(string orderId)
        {
            if (string.IsNullOrWhiteSpace(orderId))
            {
                return null;
            }

            return _paymentRepository.GetPaymentByOrderId(orderId);
        }

        public void MarkPaymentSuccess(string orderId, string gatewayReferenceNo)
        {
            _paymentRepository.UpdatePaymentStatus(orderId, "Success", gatewayReferenceNo, null);
        }

        public void MarkPaymentFailure(string orderId, string failureReason)
        {
            _paymentRepository.UpdatePaymentStatus(orderId, "Failed", null, failureReason);
        }

        public EasebuzzCheckoutContext PrepareEasebuzzCheckout(string orderId, string appBaseUrl)
        {
            PaymentTransactionDetail payment = GetRequiredPayment(orderId, "Easebuzz");
            EasebuzzCheckoutContext checkout = _easebuzzGatewayClient.CreateCheckout(payment, appBaseUrl);

            _paymentRepository.SaveProviderOrderContext(orderId, new ProviderOrderContext
            {
                ProviderOrderReference = checkout.TransactionId,
                ProviderSessionToken = checkout.Hash,
                ProviderRawResponse = "Easebuzz form context prepared"
            });

            return checkout;
        }

        public PaytmCheckoutContext PreparePaytmCheckout(string orderId, string appBaseUrl)
        {
            PaymentTransactionDetail payment = GetRequiredPayment(orderId, "Paytm");
            PaytmCheckoutContext checkout = _paytmGatewayClient.CreateOrFetchCheckout(payment, appBaseUrl);

            _paymentRepository.SaveProviderOrderContext(orderId, new ProviderOrderContext
            {
                ProviderOrderReference = checkout.OrderId,
                ProviderSessionToken = checkout.TransactionToken,
                ProviderRawResponse = "Paytm transaction token prepared"
            });

            return checkout;
        }

        public void HandleEasebuzzResponse(string orderId, string postedHash, string status, string additionalCharges, string easepayId, string amount, string productInfo, string firstName, string email)
        {
            GetRequiredPayment(orderId, "Easebuzz");

            bool isValid = _easebuzzGatewayClient.VerifyResponse(
                status,
                additionalCharges,
                postedHash,
                orderId,
                amount,
                productInfo,
                firstName,
                email);

            if (!isValid)
            {
                _paymentRepository.UpdatePaymentStatus(orderId, "Failed", easepayId, "Easebuzz response hash verification failed.");
                return;
            }

            if (string.Equals(status, "success", StringComparison.OrdinalIgnoreCase))
            {
                _paymentRepository.UpdatePaymentStatus(orderId, "Success", easepayId, null);
            }
            else
            {
                _paymentRepository.UpdatePaymentStatus(orderId, "Failed", easepayId, "Easebuzz payment status: " + status);
            }
        }

        public void HandlePaytmCallback(string orderId, string transactionId, string status, string responseMessage)
        {
            if (string.Equals(status, "TXN_SUCCESS", StringComparison.OrdinalIgnoreCase))
            {
                _paymentRepository.UpdatePaymentStatus(orderId, "Success", transactionId, null);
            }
            else
            {
                _paymentRepository.UpdatePaymentStatus(orderId, "Failed", transactionId, responseMessage);
            }
        }

        private PaymentTransactionDetail GetRequiredPayment(string orderId, string expectedGateway)
        {
            PaymentTransactionDetail payment = GetPayment(orderId);
            if (payment == null)
            {
                throw new InvalidOperationException("Payment order not found.");
            }

            if (!payment.GatewayName.Equals(expectedGateway, StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("This order is assigned to " + payment.GatewayName + ", not " + expectedGateway + ".");
            }

            return payment;
        }

        private static void ValidateRequest(PaymentRequest request)
        {
            if (request == null)
            {
                throw new ArgumentNullException("request");
            }

            if (string.IsNullOrWhiteSpace(request.FullName))
            {
                throw new InvalidOperationException("Full name is required.");
            }

            if (string.IsNullOrWhiteSpace(request.Email))
            {
                throw new InvalidOperationException("Email is required.");
            }

            if (string.IsNullOrWhiteSpace(request.Phone))
            {
                throw new InvalidOperationException("Phone is required.");
            }

            if (request.Amount <= 0)
            {
                throw new InvalidOperationException("Amount must be greater than zero.");
            }
        }
    }
}
