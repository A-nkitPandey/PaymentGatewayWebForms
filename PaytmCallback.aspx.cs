using System;
using PaymentGatewayDemo.Services;

namespace PaymentGatewayDemo
{
    public partial class PaytmCallbackPage : System.Web.UI.Page
    {
        private readonly PaymentGatewayService _paymentGatewayService = new PaymentGatewayService();

        protected void Page_Load(object sender, EventArgs e)
        {
            string orderId = Request.Form["ORDERID"];
            string transactionId = Request.Form["TXNID"];
            string status = Request.Form["STATUS"];
            string responseMessage = Request.Form["RESPMSG"];

            if (string.IsNullOrWhiteSpace(orderId))
            {
                lblMessage.Text = "Paytm callback did not return an order id.";
                return;
            }

            try
            {
                _paymentGatewayService.HandlePaytmCallback(orderId, transactionId, status, responseMessage);
                Response.Redirect("PaymentResult.aspx?orderId=" + Server.UrlEncode(orderId), false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (Exception ex)
            {
                lblMessage.Text = Server.HtmlEncode(ex.Message);
            }
        }
    }
}
