# Payment Gateway Web Forms Demo

This is a pure ASP.NET Web Forms integration sample that alternates payment gateway selection between `Easebuzz` and `Paytm`.

## Client requirement

If the first user pays through Easebuzz, the next user must go to Paytm, the third user must go to Easebuzz again, and so on.

## Flow

1. Open `Payment.aspx`.
2. Enter customer details and amount.
3. Submit the form.
4. The application saves the transaction with the selected gateway in SQL Server.
5. The user is redirected to either `EasebuzzPayment.aspx` or `PaytmPayment.aspx`.
6. Easebuzz launches hosted checkout using a signed form post to the hosted payment page.
7. Paytm launches hosted checkout using `txnToken` and `showPaymentPage`.
8. Review the final result in `PaymentResult.aspx`.

## Why this structure is safe for the rule

The gateway decision is made inside `USP_CreatePaymentOrder`, not in page memory and not with two separate database calls. That prevents two users from getting the same gateway during concurrent requests.

## Files to review

- `Payment.aspx` and `Payment.aspx.cs`
- `EasebuzzPayment.aspx` and `EasebuzzPayment.aspx.cs`
- `PaytmPayment.aspx` and `PaytmPayment.aspx.cs`
- `PaymentResult.aspx` and `PaymentResult.aspx.cs`
- `PaymentGatewayWebForms.sln`
- `App_Code/Data/PaymentRepository.cs`
- `App_Code/Services/PaymentGatewayService.cs`
- `Database/01_CreatePaymentGatewayDemo.sql`
- `RUN-STEPS.md`
- `docs/PaymentGateway-Implementation-Plan.md`

## Current integration state

1. Easebuzz hosted payment page flow is wired through a signed request hash and form post.
2. Paytm initiate transaction flow is wired to hosted `showPaymentPage`.
3. Both payment pages remain ASP.NET Web Forms pages.
4. You must configure sandbox credentials before testing.
5. Easebuzz response hash verification is included and should be validated against your merchant account test results.
6. Paytm callback verification should be hardened before production.
