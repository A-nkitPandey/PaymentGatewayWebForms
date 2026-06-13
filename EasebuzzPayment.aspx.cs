using System;
using PaymentGatewayDemo.Models;
using PaymentGatewayDemo.Services;

namespace PaymentGatewayDemo
{
    public partial class EasebuzzPaymentPage : System.Web.UI.Page
    {
        private readonly PaymentGatewayService _paymentGatewayService = new PaymentGatewayService();

        protected string MerchantKey { get; set; }

        protected string TransactionId { get; set; }

        protected string Amount { get; set; }

        protected string ProductInfo { get; set; }

        protected string FirstName { get; set; }

        protected string Email { get; set; }

        protected string Phone { get; set; }

        protected string SuccessUrl { get; set; }

        protected string FailureUrl { get; set; }

        protected string RequestHash { get; set; }

        protected string PaymentUrl { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindPayment();
            }
        }

        private void BindPayment()
        {
            string orderId = Request.QueryString["orderId"];
            PaymentTransactionDetail payment = _paymentGatewayService.GetPayment(orderId);

            if (payment == null)
            {
                lblMessage.Text = "Payment order not found.";
                pnlDetails.Visible = false;
                return;
            }

            try
            {
                EasebuzzCheckoutContext checkout = _paymentGatewayService.PrepareEasebuzzCheckout(orderId, GetApplicationBaseUrl());
                pnlDetails.Visible = true;
                MerchantKey = checkout.MerchantKey;
                TransactionId = checkout.TransactionId;
                Amount = checkout.Amount;
                ProductInfo = checkout.ProductInfo;
                FirstName = checkout.FirstName;
                Email = checkout.Email;
                Phone = checkout.Phone;
                SuccessUrl = checkout.SuccessUrl;
                FailureUrl = checkout.FailureUrl;
                RequestHash = checkout.Hash;
                PaymentUrl = checkout.PaymentUrl;
                litOrderId.Text = Server.HtmlEncode(payment.OrderId);
                litCustomer.Text = Server.HtmlEncode(payment.FullName);
                litAmount.Text = payment.Amount.ToString("0.00");
                litStatus.Text = Server.HtmlEncode(payment.PaymentStatus);
            }
            catch (Exception ex)
            {
                lblMessage.Text = Server.HtmlEncode(ex.Message);
                pnlDetails.Visible = false;
            }
        }

        private string GetApplicationBaseUrl()
        {
            Uri url = Request.Url;
            string appPath = Request.ApplicationPath == "/" ? string.Empty : Request.ApplicationPath;
            return url.Scheme + "://" + url.Authority + appPath;
        }
    }
}
