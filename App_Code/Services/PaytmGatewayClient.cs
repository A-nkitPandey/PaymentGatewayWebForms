using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using PaymentGatewayDemo.Helpers;
using PaymentGatewayDemo.Models;

namespace PaymentGatewayDemo.Services
{
    public class PaytmGatewayClient
    {
        private readonly string _baseUrl;
        private readonly string _merchantId;
        private readonly string _merchantKey;
        private readonly string _websiteName;

        public PaytmGatewayClient()
        {
            _baseUrl = ConfigHelper.GetAppSetting("Paytm:BaseUrl", "https://securestage.paytmpayments.com");
            _merchantId = ConfigHelper.GetAppSetting("Paytm:MerchantId", string.Empty);
            _merchantKey = ConfigHelper.GetAppSetting("Paytm:MerchantKey", string.Empty);
            _websiteName = ConfigHelper.GetAppSetting("Paytm:WebsiteName", "WEBSTAGING");
        }

        public PaytmCheckoutContext CreateOrFetchCheckout(PaymentTransactionDetail payment, string appBaseUrl)
        {
            ValidateSettings();

            if (!string.IsNullOrWhiteSpace(payment.ProviderSessionToken))
            {
                return BuildContext(payment.OrderId, payment.ProviderSessionToken);
            }

            string callbackUrl = appBaseUrl.TrimEnd('/') + "/PaytmCallback.aspx";
            var bodyObject = new Dictionary<string, object>
            {
                { "requestType", "Payment" },
                { "mid", _merchantId },
                { "websiteName", _websiteName },
                { "orderId", payment.OrderId },
                { "txnAmount", new Dictionary<string, string>
                    {
                        { "value", payment.Amount.ToString("0.00") },
                        { "currency", "INR" }
                    }
                },
                { "userInfo", new Dictionary<string, string>
                    {
                        { "custId", payment.OrderId },
                        { "mobile", payment.Phone },
                        { "email", payment.Email },
                        { "firstName", payment.FullName }
                    }
                },
                { "callbackUrl", callbackUrl }
            };

            string bodyJson = JsonHelper.Serialize(bodyObject);
            string signature = PaytmChecksum.GenerateSignature(bodyJson, _merchantKey);
            string requestJson = JsonHelper.Serialize(new Dictionary<string, object>
            {
                { "body", bodyObject },
                { "head", new Dictionary<string, string> { { "signature", signature } } }
            });

            string url = _baseUrl.TrimEnd('/') + "/theia/api/v1/initiateTransaction?mid=" + Uri.EscapeDataString(_merchantId) + "&orderId=" + Uri.EscapeDataString(payment.OrderId);
            string responseBody = ExecuteRequest(url, requestJson);
            dynamic response = JsonHelper.DeserializeObject(responseBody);
            dynamic resultInfo = response["body"]["resultInfo"];
            string resultStatus = Convert.ToString(resultInfo["resultStatus"]);

            if (!string.Equals(resultStatus, "S", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("Paytm initiate transaction failed: " + Convert.ToString(resultInfo["resultMsg"]));
            }

            return BuildContext(payment.OrderId, Convert.ToString(response["body"]["txnToken"]));
        }

        private PaytmCheckoutContext BuildContext(string orderId, string txnToken)
        {
            return new PaytmCheckoutContext
            {
                OrderId = orderId,
                MerchantId = _merchantId,
                TransactionToken = txnToken,
                FormActionUrl = _baseUrl.TrimEnd('/') + "/theia/api/v1/showPaymentPage?mid=" + Uri.EscapeDataString(_merchantId) + "&orderId=" + Uri.EscapeDataString(orderId)
            };
        }

        private string ExecuteRequest(string url, string requestBody)
        {
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "POST";
            request.ContentType = "application/json";

            byte[] bytes = Encoding.UTF8.GetBytes(requestBody);
            using (Stream requestStream = request.GetRequestStream())
            {
                requestStream.Write(bytes, 0, bytes.Length);
            }

            try
            {
                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                {
                    return reader.ReadToEnd();
                }
            }
            catch (WebException ex)
            {
                if (ex.Response != null)
                {
                    using (StreamReader reader = new StreamReader(ex.Response.GetResponseStream()))
                    {
                        throw new InvalidOperationException("Paytm API error: " + reader.ReadToEnd(), ex);
                    }
                }

                throw;
            }
        }

        private void ValidateSettings()
        {
            if (string.IsNullOrWhiteSpace(_merchantId) || _merchantId.StartsWith("replace-with"))
            {
                throw new InvalidOperationException("Paytm merchant ID is not configured.");
            }

            if (string.IsNullOrWhiteSpace(_merchantKey) || _merchantKey.StartsWith("replace-with"))
            {
                throw new InvalidOperationException("Paytm merchant key is not configured.");
            }
        }
    }
}
