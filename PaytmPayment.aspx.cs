using System;
using PaymentGatewayDemo.Models;
using PaymentGatewayDemo.Services;

namespace PaymentGatewayDemo
{
    public partial class PaytmPaymentPage : System.Web.UI.Page
    {
        private readonly PaymentGatewayService _paymentGatewayService = new PaymentGatewayService();

        protected string MerchantId { get; set; }

        protected string PaytmOrderId { get; set; }

        protected string PaytmTransactionToken { get; set; }

        protected string PaytmFormActionUrl { get; set; }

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
                PaytmCheckoutContext checkout = _paymentGatewayService.PreparePaytmCheckout(orderId, GetApplicationBaseUrl());
                pnlDetails.Visible = true;
                MerchantId = checkout.MerchantId;
                PaytmOrderId = checkout.OrderId;
                PaytmTransactionToken = checkout.TransactionToken;
                PaytmFormActionUrl = checkout.FormActionUrl;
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
