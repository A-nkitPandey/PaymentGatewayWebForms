<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PaymentResult.aspx.cs" Inherits="PaymentGatewayDemo.PaymentResultPage" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Payment Result</title>
    <style>
        :root {
            --bg-1: #07111f;
            --bg-2: #0e2238;
            --panel: rgba(255,255,255,.94);
            --navy: #102033;
            --muted: #5b6b7d;
            --ok: #166534;
            --ok-soft: rgba(22, 101, 52, 0.10);
            --fail: #991b1b;
            --fail-soft: rgba(153, 27, 27, 0.08);
            --shadow: 0 26px 80px rgba(2, 8, 23, 0.25);
        }

        body {
            margin: 0;
            font-family: Segoe UI, Arial, sans-serif;
            background:
                radial-gradient(circle at top left, rgba(37,99,235,.20), transparent 28%),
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
            backdrop-filter: blur(18px);
        }

        .eyebrow {
            display: inline-block;
            padding: 9px 14px;
            border-radius: 999px;
            background: rgba(15,23,42,.92);
            color: #ffffff;
            font-size: 12px;
            font-weight: 700;
            letter-spacing: .8px;
            text-transform: uppercase;
        }

        h1 {
            margin: 16px 0 8px;
            font-size: 38px;
            letter-spacing: -1px;
        }

        .sub {
            color: var(--muted);
            line-height: 1.7;
            margin-bottom: 24px;
        }

        .ok {
            color: var(--ok);
        }

        .fail {
            color: var(--fail);
        }

        .result-banner {
            margin-top: 16px;
            padding: 18px 20px;
            border-radius: 20px;
            font-size: 18px;
            font-weight: 700;
        }

        .result-banner.ok {
            background: var(--ok-soft);
            border: 1px solid rgba(22, 101, 52, 0.15);
        }

        .result-banner.fail {
            background: var(--fail-soft);
            border: 1px solid rgba(153, 27, 27, 0.15);
        }

        .summary {
            margin-top: 22px;
            padding: 22px;
            background: rgba(255,255,255,.74);
            border-radius: 20px;
            line-height: 1.8;
            border: 1px solid rgba(148,163,184,.16);
        }

        .summary-grid {
            display: grid;
            grid-template-columns: 1fr 1fr;
            gap: 16px;
        }

        .summary-item {
            padding: 16px 18px;
            background: #f8fafc;
            border-radius: 16px;
            border: 1px solid rgba(148,163,184,.12);
        }

        .summary-item span {
            display: block;
            color: var(--muted);
            font-size: 12px;
            text-transform: uppercase;
            letter-spacing: .7px;
            margin-bottom: 7px;
        }

        .summary-item strong {
            font-size: 15px;
            color: #0f172a;
            word-break: break-word;
        }

        .link {
            display: inline-block;
            margin-top: 24px;
            padding: 14px 20px;
            border-radius: 16px;
            text-decoration: none;
            background: linear-gradient(135deg, #0f172a, #1d4ed8);
            color: #ffffff;
            font-weight: 700;
            box-shadow: 0 18px 34px rgba(29,78,216,.20);
        }

        @media (max-width: 760px) {
            .summary-grid {
                grid-template-columns: 1fr;
            }
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="shell">
            <div class="card">
                <span class="eyebrow">Payment Outcome</span>
                <h1>Payment Result</h1>
                <p class="sub">
                    Final transaction state after gateway completion. This screen is useful in the demo to show status persistence and audit visibility.
                </p>
                <div class="result-banner <%= ResultCssClass %>">
                    <asp:Literal ID="litHeading" runat="server"></asp:Literal>
                </div>

                <asp:Panel ID="pnlDetails" runat="server" Visible="false">
                    <div class="summary">
                        <div class="summary-grid">
                            <div class="summary-item">
                                <span>Order ID</span>
                                <strong><asp:Literal ID="litOrderId" runat="server"></asp:Literal></strong>
                            </div>
                            <div class="summary-item">
                                <span>Gateway</span>
                                <strong><asp:Literal ID="litGateway" runat="server"></asp:Literal></strong>
                            </div>
                            <div class="summary-item">
                                <span>Amount</span>
                                <strong><asp:Literal ID="litAmount" runat="server"></asp:Literal></strong>
                            </div>
                            <div class="summary-item">
                                <span>Status</span>
                                <strong><asp:Literal ID="litStatus" runat="server"></asp:Literal></strong>
                            </div>
                            <div class="summary-item">
                                <span>Gateway Reference</span>
                                <strong><asp:Literal ID="litReference" runat="server"></asp:Literal></strong>
                            </div>
                            <div class="summary-item">
                                <span>Failure Reason</span>
                                <strong><asp:Literal ID="litFailureReason" runat="server"></asp:Literal></strong>
                            </div>
                        </div>
                    </div>
                </asp:Panel>

                <asp:Label ID="lblMessage" runat="server"></asp:Label>
                <a class="link" href="Payment.aspx">Create Another Payment</a>
            </div>
        </div>
    </form>
</body>
</html>
