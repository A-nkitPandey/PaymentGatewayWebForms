<%@ Page Language="C#" AutoEventWireup="true" CodeFile="EasebuzzPayment.aspx.cs" Inherits="PaymentGatewayDemo.EasebuzzPaymentPage" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Easebuzz Payment</title>
    <style>
        :root {
            --bg-1: #07111f;
            --bg-2: #17324f;
            --panel: rgba(255,255,255,.94);
            --cyan: #0ea5e9;
            --cyan-soft: rgba(14, 165, 233, 0.12);
            --navy: #102033;
            --muted: #5b6b7d;
            --shadow: 0 26px 80px rgba(2, 8, 23, 0.25);
        }

        body {
            margin: 0;
            font-family: Segoe UI, Arial, sans-serif;
            background:
                radial-gradient(circle at top left, rgba(14,165,233,.22), transparent 28%),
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
            border-top: 6px solid #0ea5e9;
            backdrop-filter: blur(18px);
        }

        .badge {
            display: inline-block;
            padding: 9px 14px;
            border-radius: 999px;
            background: #e0f2fe;
            color: #0369a1;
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
            background: linear-gradient(180deg, rgba(14,165,233,.08), rgba(14,165,233,.02));
            border-radius: 20px;
            line-height: 1.9;
            border: 1px solid rgba(14,165,233,.12);
        }

        .meta {
            display: grid;
            grid-template-columns: repeat(3, 1fr);
            gap: 14px;
            margin: 22px 0 18px;
        }

        .meta-card {
            padding: 16px;
            background: var(--cyan-soft);
            border-radius: 18px;
        }

        .meta-card strong {
            display: block;
            font-size: 21px;
            margin-bottom: 5px;
        }

        .meta-card span {
            color: #33515b;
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
            background: linear-gradient(135deg, #0284c7, #38bdf8);
            color: #ffffff;
            box-shadow: 0 18px 34px rgba(2,132,199,.22);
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
                <span class="badge">Easebuzz Selected</span>
                <h1>Easebuzz Checkout</h1>
                <p class="sub">
                    Your order is ready. The page will continue to Easebuzz sandbox checkout automatically.
                </p>

                <asp:Panel ID="pnlDetails" runat="server" Visible="false">
                    <div class="meta">
                        <div class="meta-card">
                            <strong>Easebuzz</strong>
                            <span>Assigned gateway</span>
                        </div>
                        <div class="meta-card">
                            <strong>Hosted</strong>
                            <span>Easebuzz payment page</span>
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
                        <button id="btnLaunchEasebuzz" type="button" class="btn" onclick="document.getElementById('frmEasebuzzLaunch').submit();">Continue to Easebuzz</button>
                        <div class="helper">If the gateway does not open automatically, use the button above.</div>
                    </div>
                </asp:Panel>

                <asp:Label ID="lblMessage" runat="server" CssClass="msg"></asp:Label>
            </div>
        </div>
    </form>

    <form id="frmEasebuzzLaunch" method="post" action="<%= PaymentUrl %>">
        <input type="hidden" name="key" value="<%= MerchantKey %>" />
        <input type="hidden" name="txnid" value="<%= TransactionId %>" />
        <input type="hidden" name="amount" value="<%= Amount %>" />
        <input type="hidden" name="productinfo" value="<%= ProductInfo %>" />
        <input type="hidden" name="firstname" value="<%= FirstName %>" />
        <input type="hidden" name="email" value="<%= Email %>" />
        <input type="hidden" name="phone" value="<%= Phone %>" />
        <input type="hidden" name="surl" value="<%= SuccessUrl %>" />
        <input type="hidden" name="furl" value="<%= FailureUrl %>" />
        <input type="hidden" name="hash" value="<%= RequestHash %>" />
    </form>

    <script type="text/javascript">
        if ('<%= RequestHash %>') {
            window.setTimeout(function () {
                document.getElementById('frmEasebuzzLaunch').submit();
            }, 400);
        }
    </script>
</body>
</html>
