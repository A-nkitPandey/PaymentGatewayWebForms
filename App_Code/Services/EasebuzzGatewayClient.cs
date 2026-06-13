using System;
using PaymentGatewayDemo.Helpers;
using PaymentGatewayDemo.Models;

namespace PaymentGatewayDemo.Services
{
    public class EasebuzzGatewayClient
    {
        private readonly string _merchantKey;
        private readonly string _salt;
        private readonly string _baseUrl;

        public EasebuzzGatewayClient()
        {
            _merchantKey = ConfigHelper.GetAppSetting("Easebuzz:MerchantKey", string.Empty);
            _salt = ConfigHelper.GetAppSetting("Easebuzz:Salt", string.Empty);
            _baseUrl = ConfigHelper.GetAppSetting("Easebuzz:BaseUrl", "https://testpay.easebuzz.in");
        }

        public EasebuzzCheckoutContext CreateCheckout(PaymentTransactionDetail payment, string appBaseUrl)
        {
            ValidateSettings();

            string amount = payment.Amount.ToString("0.00");
            string productInfo = "Order Payment";
            string successUrl = appBaseUrl.TrimEnd('/') + "/EasebuzzResponse.aspx";
            string failureUrl = appBaseUrl.TrimEnd('/') + "/EasebuzzResponse.aspx";
            string hash = EasebuzzHashHelper.GenerateRequestHash(
                _merchantKey,
                payment.OrderId,
                amount,
                productInfo,
                payment.FullName,
                payment.Email,
                _salt);

            return new EasebuzzCheckoutContext
            {
                OrderId = payment.OrderId,
                TransactionId = payment.OrderId,
                MerchantKey = _merchantKey,
                Amount = amount,
                ProductInfo = productInfo,
                FirstName = payment.FullName,
                Email = payment.Email,
                Phone = payment.Phone,
                SuccessUrl = successUrl,
                FailureUrl = failureUrl,
                Hash = hash,
                PaymentUrl = _baseUrl.TrimEnd('/') + "/pay/secure"
            };
        }

        public bool VerifyResponse(string status, string additionalCharges, string postedHash, string txnId, string amount, string productInfo, string firstName, string email)
        {
            ValidateSettings();

            string expectedHash = EasebuzzHashHelper.GenerateResponseHash(
                status,
                additionalCharges,
                _salt,
                _merchantKey,
                txnId,
                amount,
                productInfo,
                firstName,
                email);

            return string.Equals(expectedHash, postedHash, StringComparison.OrdinalIgnoreCase);
        }

        private void ValidateSettings()
        {
            if (string.IsNullOrWhiteSpace(_merchantKey) || _merchantKey.StartsWith("replace-with"))
            {
                throw new InvalidOperationException("Easebuzz merchant key is not configured.");
            }

            if (string.IsNullOrWhiteSpace(_salt) || _salt.StartsWith("replace-with"))
            {
                throw new InvalidOperationException("Easebuzz salt is not configured.");
            }
        }
    }
}
