<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PaytmPayment.aspx.cs" Inherits="PaymentGatewayDemo.PaytmPaymentPage" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Paytm Payment</title>
    <style>
        :root {
            --bg-1: #07111f;
            --bg-2: #10243f;
            --panel: rgba(255,255,255,.94);
            --blue: #1d4ed8;
            --blue-soft: rgba(37, 99, 235, 0.12);
            --navy: #102033;
            --muted: #5b6b7d;
            --shadow: 0 26px 80px rgba(2, 8, 23, 0.25);
        }

        body {
            margin: 0;
            font-family: Segoe UI, Arial, sans-serif;
            background:
                radial-gradient(circle at top right, rgba(37,99,235,.22), transparent 28%),
                linear-gradient(135deg, var(--bg-1), var(--bg-2));
            color: var(--navy);
            min-height: 100vh;
        }

        .shell {
            max-width: 920px;
            margin: 0 auto;
            padding: 44px 22px;
        }

        .card {
            background: var(--panel);
            border-radius: 28px;
            box-shadow: var(--shadow);
            padding: 34px;
            border: 1px solid rgba(255,255,255,.38);
            border-top: 6px solid #2563eb;
            backdrop-filter: blur(18px);
        }

        .badge {
            display: inline-block;
            padding: 9px 14px;
            border-radius: 999px;
            background: #dbeafe;
            color: #1d4ed8;
            font-weight: 700;
            font-size: 12px;
            text-transform: uppercase;
            letter-spacing: .8px;
        }

        h1 {
            margin: 16px 0 10px;
            font-size: 36px;
            letter-spacing: -1px;
        }

        .sub {
            color: var(--muted);
            line-height: 1.7;
            margin-bottom: 24px;
        }

        .summary {
            padding: 20px;
            background: linear-gradient(180deg, rgba(37,99,235,.08), rgba(37,99,235,.02));
            border-radius: 20px;
            line-height: 1.9;
            border: 1px solid rgba(37,99,235,.12);
        }

        .meta {
            display: grid;
            grid-template-columns: repeat(3, 1fr);
            gap: 14px;
            margin: 22px 0 18px;
        }

        .meta-card {
            padding: 16px;
            background: var(--blue-soft);
            border-radius: 18px;
        }

        .meta-card strong {
            display: block;
            font-size: 21px;
            margin-bottom: 5px;
        }

        .meta-card span {
            color: #334e78;
            font-size: 12px;
        }

        .cta {
            display: grid;
            grid-template-columns: 1fr;
            gap: 16px;
            margin-top: 26px;
        }

        .btn {
            padding: 15px;
            border: 0;
            border-radius: 16px;
            font-size: 15px;
            font-weight: 700;
            cursor: pointer;
            transition: .2s ease;
            background: linear-gradient(135deg, #1d4ed8, #3b82f6);
            color: #ffffff;
            box-shadow: 0 18px 34px rgba(29,78,216,.22);
        }

        .btn:hover {
            transform: translateY(-1px);
        }

        .helper,
        .msg {
            color: var(--muted);
            line-height: 1.6;
        }

        .msg {
            color: #b91c1c;
            margin-top: 16px;
        }

        @media (max-width: 820px) {
            .meta {
                grid-template-columns: 1fr;
            }
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="shell">
            <div class="card">
                <span class="badge">Paytm Selected</span>
                <h1>Paytm Checkout</h1>
                <p class="sub">
                    Your order is ready. The page will continue to Paytm sandbox checkout automatically.
                </p>

                <asp:Panel ID="pnlDetails" runat="server" Visible="false">
                    <div class="meta">
                        <div class="meta-card">
                            <strong>Paytm</strong>
                            <span>Assigned gateway</span>
                        </div>
                        <div class="meta-card">
                            <strong>Hosted</strong>
                            <span>Paytm payment page</span>
                        </div>
                        <div class="meta-card">
                            <strong>Sandbox</strong>
                            <span>Test environment</span>
                        </div>
                    </div>

                    <div class="summary">
                        <strong>Order ID:</strong> <asp:Literal ID="litOrderId" runat="server"></asp:Literal><br />
                        <strong>Customer:</strong> <asp:Literal ID="litCustomer" runat="server"></asp:Literal><br />
                        <strong>Amount:</strong> <asp:Literal ID="litAmount" runat="server"></asp:Literal><br />
                        <strong>Status:</strong> <asp:Literal ID="litStatus" runat="server"></asp:Literal>
                    </div>

                    <div class="cta">
                        <button id="btnLaunchPaytm" type="button" class="btn" onclick="document.getElementById('frmPaytmLaunch').submit();">Continue to Paytm</button>
                        <div class="helper">If the gateway does not open automatically, use the button above.</div>
                    </div>
                </asp:Panel>

                <asp:Label ID="lblMessage" runat="server" CssClass="msg"></asp:Label>
            </div>
        </div>
    </form>

    <form id="frmPaytmLaunch" method="post" action="<%= PaytmFormActionUrl %>">
        <input type="hidden" name="mid" value="<%= MerchantId %>" />
        <input type="hidden" name="orderId" value="<%= PaytmOrderId %>" />
        <input type="hidden" name="txnToken" value="<%= PaytmTransactionToken %>" />
    </form>

    <script type="text/javascript">
        if ('<%= PaytmTransactionToken %>') {
            window.setTimeout(function () {
                document.getElementById('frmPaytmLaunch').submit();
            }, 400);
        }
    </script>
</body>
</html>
