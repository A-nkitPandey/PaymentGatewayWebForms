<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Payment.aspx.cs" Inherits="PaymentGatewayDemo.PaymentPage" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Payment Gateway Demo</title>
    <style>
        :root {
            --bg-1: #07111f;
            --bg-2: #0e2238;
            --panel: rgba(255, 255, 255, 0.92);
            --text: #102033;
            --muted: #526277;
            --line: rgba(148, 163, 184, 0.28);
            --blue: #2563eb;
            --danger: #b91c1c;
            --shadow: 0 26px 80px rgba(2, 8, 23, 0.28);
        }

        body {
            margin: 0;
            font-family: "Segoe UI", Arial, sans-serif;
            background:
                radial-gradient(circle at top left, rgba(37, 99, 235, 0.24), transparent 30%),
                radial-gradient(circle at bottom right, rgba(212, 168, 79, 0.18), transparent 28%),
                linear-gradient(135deg, var(--bg-1), var(--bg-2));
            color: var(--text);
            min-height: 100vh;
        }

        .wrap {
            max-width: 980px;
            margin: 0 auto;
            padding: 38px 22px 56px;
        }

        .card {
            position: relative;
            overflow: hidden;
            background: var(--panel);
            backdrop-filter: blur(18px);
            border: 1px solid rgba(255, 255, 255, 0.42);
            border-radius: 26px;
            box-shadow: var(--shadow);
            padding: 30px;
        }

        .card:before {
            content: "";
            position: absolute;
            inset: 0;
            background: linear-gradient(145deg, rgba(255,255,255,.18), transparent 45%);
            pointer-events: none;
        }

        .eyebrow {
            display: inline-block;
            background: rgba(15, 23, 42, 0.92);
            color: #f8fafc;
            padding: 9px 14px;
            border-radius: 999px;
            font-size: 12px;
            font-weight: 700;
            letter-spacing: .9px;
            text-transform: uppercase;
        }

        h1 {
            margin: 16px 0 10px;
            font-size: 42px;
            line-height: 1.03;
            letter-spacing: -1.4px;
        }

        .sub {
            margin: 0 0 26px;
            color: var(--muted);
            line-height: 1.75;
            max-width: 700px;
            font-size: 15px;
        }

        .grid {
            display: grid;
            grid-template-columns: 1fr 1fr;
            gap: 18px;
        }

        .field {
            margin-bottom: 18px;
        }

        .field.full {
            grid-column: 1 / -1;
        }

        label {
            display: block;
            margin-bottom: 8px;
            font-weight: 700;
            font-size: 13px;
            letter-spacing: .2px;
            color: #1e293b;
        }

        .textbox {
            width: 100%;
            padding: 14px 16px;
            border: 1px solid var(--line);
            border-radius: 16px;
            box-sizing: border-box;
            font-size: 14px;
            background: rgba(255, 255, 255, 0.92);
            transition: .2s ease;
        }

        .textbox:focus {
            border-color: var(--blue);
            outline: none;
            transform: translateY(-1px);
            box-shadow: 0 0 0 5px rgba(37, 99, 235, 0.12);
            background: #ffffff;
        }

        .validation-summary {
            margin-bottom: 18px;
            padding: 14px 16px;
            border-radius: 16px;
            background: rgba(185, 28, 28, 0.08);
            border: 1px solid rgba(185, 28, 28, 0.15);
            color: var(--danger);
            line-height: 1.6;
        }

        .btn {
            width: 100%;
            padding: 16px;
            border: 0;
            border-radius: 18px;
            background: linear-gradient(135deg, #0f172a, #1d4ed8);
            color: #ffffff;
            font-size: 16px;
            font-weight: 700;
            cursor: pointer;
            letter-spacing: .2px;
            box-shadow: 0 18px 30px rgba(29, 78, 216, 0.22);
            transition: .2s ease;
        }

        .btn:hover {
            transform: translateY(-1px);
            box-shadow: 0 22px 38px rgba(29, 78, 216, 0.26);
            background: linear-gradient(135deg, #111827, #2563eb);
        }

        .validator,
        .error {
            display: block;
            margin-top: 6px;
            color: var(--danger);
            font-size: 13px;
        }

        .status {
            margin-bottom: 18px;
            padding: 14px 16px;
            border-radius: 16px;
            background: rgba(37, 99, 235, 0.08);
            border: 1px solid rgba(37, 99, 235, 0.14);
            color: #1746a2;
            font-size: 14px;
        }

        .note {
            margin-top: 22px;
            padding: 18px;
            border-radius: 18px;
            background: linear-gradient(180deg, rgba(15, 23, 42, 0.035), rgba(15, 23, 42, 0.012));
            border: 1px solid rgba(148, 163, 184, 0.15);
            color: #334155;
        }

        .note strong {
            display: block;
            margin-bottom: 8px;
        }

        @media (max-width: 860px) {
            .grid {
                grid-template-columns: 1fr;
            }

            h1 {
                font-size: 34px;
            }
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="wrap">
            <div class="card">
                <span class="eyebrow">ASP.NET Web Forms</span>
                <h1>Alternating Payment Gateway Checkout</h1>
                <p class="sub">
                    Enter payment details and continue to the real sandbox screen of the assigned gateway.
                    Routing follows the required sequence: Easebuzz, then Paytm, then Easebuzz again.
                </p>

                <asp:Label ID="lblMessage" runat="server" CssClass="status" Visible="false"></asp:Label>
                <asp:ValidationSummary ID="vsPayment" runat="server" CssClass="validation-summary" DisplayMode="BulletList" HeaderText="Please correct the following:" />

                <div class="grid">
                    <div class="field">
                        <label for="txtName">Full Name</label>
                        <asp:TextBox ID="txtName" runat="server" CssClass="textbox" placeholder="Enter customer full name"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvName" runat="server" ControlToValidate="txtName" CssClass="validator" ErrorMessage="Name is required." Display="Dynamic" />
                    </div>

                    <div class="field">
                        <label for="txtEmail">Email</label>
                        <asp:TextBox ID="txtEmail" runat="server" CssClass="textbox" placeholder="customer@example.com"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail" CssClass="validator" ErrorMessage="Email is required." Display="Dynamic" />
                        <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail" CssClass="validator" ErrorMessage="Enter a valid email address." Display="Dynamic" ValidationExpression="^\S+@\S+\.\S+$" />
                    </div>

                    <div class="field">
                        <label for="txtPhone">Phone Number</label>
                        <asp:TextBox ID="txtPhone" runat="server" CssClass="textbox" placeholder="10-digit mobile number"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvPhone" runat="server" ControlToValidate="txtPhone" CssClass="validator" ErrorMessage="Phone is required." Display="Dynamic" />
                    </div>

                    <div class="field">
                        <label for="txtAmount">Amount</label>
                        <asp:TextBox ID="txtAmount" runat="server" CssClass="textbox" placeholder="e.g. 15200.00"></asp:TextBox>
                        <asp:RequiredFieldValidator ID="rfvAmount" runat="server" ControlToValidate="txtAmount" CssClass="validator" ErrorMessage="Amount is required." Display="Dynamic" />
                        <asp:RegularExpressionValidator ID="revAmount" runat="server" ControlToValidate="txtAmount" CssClass="validator" ErrorMessage="Enter a valid amount." Display="Dynamic" ValidationExpression="^\d+(\.\d{1,2})?$" />
                    </div>

                    <div class="field full">
                        <label for="txtAddress">Address</label>
                        <asp:TextBox ID="txtAddress" runat="server" CssClass="textbox" TextMode="MultiLine" Rows="4" placeholder="Billing or customer address"></asp:TextBox>
                    </div>
                </div>

                <asp:Button ID="btnPay" runat="server" Text="Continue to Payment Gateway" CssClass="btn" OnClick="btnPay_Click" />

                <div class="note">
                    <strong>Sandbox setup</strong>
                    Add valid Easebuzz test and Paytm staging credentials in <code>web.config</code> before testing the hosted payment screens.
                </div>
            </div>
        </div>
    </form>
</body>
</html>
