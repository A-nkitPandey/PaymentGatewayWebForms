using System;
using PaymentGatewayDemo.Services;

namespace PaymentGatewayDemo
{
    public partial class EasebuzzResponsePage : System.Web.UI.Page
    {
        private readonly PaymentGatewayService _paymentGatewayService = new PaymentGatewayService();

        protected void Page_Load(object sender, EventArgs e)
        {
            string orderId = Request.Form["txnid"];
            string postedHash = Request.Form["hash"];
            string status = Request.Form["status"];
            string additionalCharges = Request.Form["additionalCharges"];
            string easepayId = Request.Form["easepayid"];
            string amount = Request.Form["amount"];
            string productInfo = Request.Form["productinfo"];
            string firstName = Request.Form["firstname"];
            string email = Request.Form["email"];

            if (string.IsNullOrWhiteSpace(orderId))
            {
                lblMessage.Text = "Easebuzz response did not return an order id.";
                return;
            }

            try
            {
                _paymentGatewayService.HandleEasebuzzResponse(orderId, postedHash, status, additionalCharges, easepayId, amount, productInfo, firstName, email);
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
