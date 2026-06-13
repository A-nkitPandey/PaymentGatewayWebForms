<%@ Page Language="C#" AutoEventWireup="true" CodeFile="EasebuzzResponse.aspx.cs" Inherits="PaymentGatewayDemo.EasebuzzResponsePage" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Easebuzz Response</title>
    <style>
        body { margin: 0; font-family: Segoe UI, Arial, sans-serif; background: #0f172a; color: #fff; }
        .shell { max-width: 680px; margin: 0 auto; padding: 80px 22px; text-align: center; }
        .card { background: rgba(255,255,255,.08); border-radius: 24px; padding: 34px; }
        p { color: rgba(255,255,255,.78); line-height: 1.7; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="shell">
            <div class="card">
                <h1>Returning from Easebuzz</h1>
                <p>We are checking the response details and redirecting you to the result page.</p>
                <asp:Label ID="lblMessage" runat="server"></asp:Label>
            </div>
        </div>
    </form>
</body>
</html>
