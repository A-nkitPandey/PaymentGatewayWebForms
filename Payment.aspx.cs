using System;
using PaymentGatewayDemo.Models;
using PaymentGatewayDemo.Services;

namespace PaymentGatewayDemo
{
    public partial class PaymentPage : System.Web.UI.Page
    {
        private readonly PaymentGatewayService _paymentGatewayService = new PaymentGatewayService();

        protected void btnPay_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
            {
                return;
            }

            try
            {
                PaymentRequest request = new PaymentRequest
                {
                    FullName = txtName.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    Phone = txtPhone.Text.Trim(),
                    Address = txtAddress.Text.Trim(),
                    Amount = Convert.ToDecimal(txtAmount.Text.Trim())
                };

                PaymentOrderResult result = _paymentGatewayService.StartPayment(request);

                string redirectPage;

                if (result.GatewayName.Equals("Easebuzz", StringComparison.OrdinalIgnoreCase))
                {
                    redirectPage = "EasebuzzPayment.aspx";
                }
                else if (result.GatewayName.Equals("Paytm", StringComparison.OrdinalIgnoreCase))
                {
                    redirectPage = "PaytmPayment.aspx";
                }
                else
                {
                    throw new InvalidOperationException("Unsupported gateway returned from database: " + result.GatewayName);
                }

                Response.Redirect(redirectPage + "?orderId=" + Server.UrlEncode(result.OrderId), false);
                Context.ApplicationInstance.CompleteRequest();
            }
            catch (Exception ex)
            {
                lblMessage.Visible = true;
                lblMessage.CssClass = "error";
                lblMessage.Text = "Unable to create payment order. " + Server.HtmlEncode(ex.Message);
            }
        }
    }
}
