using System;
using PaymentGatewayDemo.Models;
using PaymentGatewayDemo.Services;

namespace PaymentGatewayDemo
{
    public partial class PaymentResultPage : System.Web.UI.Page
    {
        private readonly PaymentGatewayService _paymentGatewayService = new PaymentGatewayService();

        protected string ResultCssClass { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            string orderId = Request.QueryString["orderId"];
            PaymentTransactionDetail payment = _paymentGatewayService.GetPayment(orderId);

            if (payment == null)
            {
                ResultCssClass = "fail";
                litHeading.Text = "Payment order not found";
                lblMessage.Text = "The order could not be loaded from the database.";
                pnlDetails.Visible = false;
                return;
            }

            pnlDetails.Visible = true;
            ResultCssClass = payment.PaymentStatus.Equals("Success", StringComparison.OrdinalIgnoreCase) ? "ok" : "fail";
            litHeading.Text = payment.PaymentStatus.Equals("Success", StringComparison.OrdinalIgnoreCase) ? "Payment completed successfully" : "Payment failed";
            litOrderId.Text = Server.HtmlEncode(payment.OrderId);
            litGateway.Text = Server.HtmlEncode(payment.GatewayName);
            litAmount.Text = payment.Amount.ToString("0.00");
            litStatus.Text = Server.HtmlEncode(payment.PaymentStatus);
            litReference.Text = string.IsNullOrWhiteSpace(payment.GatewayReferenceNo) ? "N/A" : Server.HtmlEncode(payment.GatewayReferenceNo);
            litFailureReason.Text = string.IsNullOrWhiteSpace(payment.FailureReason) ? "N/A" : Server.HtmlEncode(payment.FailureReason);
        }
    }
}
