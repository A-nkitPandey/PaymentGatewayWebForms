# Payment Gateway Implementation Plan

## 1. Requirement understanding

Client wants two payment gateways in an existing ASP.NET application:

- Gateway 1: Easebuzz
- Gateway 2: Paytm
- Rule: first payment should go to Easebuzz, second to Paytm, third to Easebuzz, fourth to Paytm, and continue alternating.

This is not user-specific routing. This is global sequence-based routing for every new payment request created on the website.

## 2. Deep analysis of the provided code

The provided sample shows the basic intent correctly, but it is not production-ready.

### Current positives

- It uses ASP.NET Web Forms page and code-behind.
- It already separates the decision of which gateway to open.
- It stores payment transaction rows in SQL Server.

### Gaps and risks in the current sample

1. The connection string variable `cs` is missing, so the code will not run.
2. `txtAmount` exists in UI, but the code ignores it and hardcodes amount `15200`.
3. `Page.IsValid` is not checked before processing.
4. `GetNextGateway()` and `SaveTransaction()` are two separate database operations.
5. Because of the split database calls, concurrent users can break the required sequence logic.
6. `orderId` based only on timestamp can duplicate under quick requests.
7. No exception handling is present.
8. No success/failure callback handling exists.
9. No logging, audit, reconciliation, or failure reason storage exists.
10. `AddWithValue` is used everywhere, which may create type and performance issues.
11. No real integration structure exists for Easebuzz and Paytm request signing and callback verification.
12. There is no document or manager-ready summary of dependencies, risks, and delivery effort.

## 3. Correct implementation approach

To keep the logic correct, the next gateway selection should happen in SQL Server inside a transaction.

Recommended pattern:

- Maintain one control row in a `PaymentGatewayRotation` table.
- Use `UPDLOCK` and `HOLDLOCK` in stored procedure.
- Determine next gateway inside one transaction.
- Save transaction record in the same transaction.
- Return selected gateway back to Web Forms page.

This avoids race conditions and ensures the alternation rule remains correct.

## 4. Demo-ready solution delivered here

This demo package includes:

- A Web Forms payment form
- Easebuzz hosted payment page
- Paytm demo page
- Payment result page
- Shared service and repository classes in `App_Code`
- SQL script for tables and stored procedures
- Manager-facing summary

## 5. Proposed production architecture in Web Forms only

### UI layer

- `Payment.aspx`
- `EasebuzzPayment.aspx`
- `PaytmPayment.aspx`
- `PaymentResult.aspx`

### Business layer

- `PaymentGatewayService`

Responsibilities:

- validate requests
- generate order ID
- create payment order
- update success/failure status
- load transaction details

### Data layer

- `PaymentRepository`

Responsibilities:

- call stored procedures
- map database records
- handle SQL parameter typing

### Database layer

- `PaymentGatewayRotation`
- `PaymentTransaction`
- `USP_CreatePaymentOrder`
- `USP_GetPaymentByOrderId`
- `USP_UpdatePaymentStatus`

## 6. What is needed for real gateway integration

### Easebuzz

- App ID / Client ID
- Secret key
- Sandbox and production URLs
- Create order API
- Redirect or hosted checkout flow
- Webhook or callback verification

### Paytm

- Merchant ID
- Merchant key
- Stage and production URLs
- Initiate transaction API
- Checksum/signature generation
- Callback verification

## 7. Functional checklist

- Customer enters details
- Order is created
- Gateway is chosen by alternating rule
- Transaction is saved with `Pending` status
- User is redirected to selected gateway
- Gateway returns success or failure
- Status is updated in DB
- Result page shows final outcome

## 8. Non-functional checklist

- Concurrency-safe gateway alternation
- Unique order IDs
- Input validation
- Error handling
- Audit trail
- Secure secret handling
- Callback verification
- SQL indexing and reporting support

## 9. Effort estimate

### Demo version

- Requirement validation and design: 2 to 3 hours
- Web Forms payment pages: 4 to 5 hours
- SQL tables and stored procedures: 2 to 3 hours
- Demo callback and result flow: 2 to 3 hours
- QA and walkthrough prep: 2 hours

Estimated total for demo: 1 to 2 working days

### Production-ready version

- Real Easebuzz integration: 1 to 2 days
- Real Paytm integration: 1 to 2 days
- Callback validation and reconciliation: 1 day
- Logging and error handling: 0.5 to 1 day
- UAT fixes and deployment support: 1 to 2 days

Estimated total for production-ready build: 5 to 8 working days

If the existing ASP.NET Web Forms application is complex or has shared payment modules already, effort can increase depending on integration constraints.

## 10. Risks to highlight to manager

1. Alternation logic must be global and concurrency-safe, otherwise business rule will fail.
2. Real gateway testing depends on valid sandbox credentials.
3. Callback hashes, signatures, and response formats differ between Easebuzz and Paytm.
4. Refunds, cancellations, and timeout reconciliations are separate scope unless added now.
5. Existing site session flow or authentication may affect redirect handling.

## 11. Manager summary you can use

We have prepared a Web Forms-only payment gateway design that alternates requests between Easebuzz and Paytm in a fixed sequence. The important part is not only redirecting users, but ensuring the sequence remains correct when multiple users submit at the same time. For that reason, the gateway decision should be controlled in SQL Server inside a transaction. A demo can be prepared in 1 to 2 days, while a real production integration with both gateways, callbacks, validation, logging, and testing will typically take 5 to 8 working days.

## 12. Demo script

1. Open `Payment.aspx`
2. Create payment for User 1 and show Easebuzz is selected
3. Complete or fail the payment
4. Return to payment page
5. Create payment for User 2 and show Paytm is selected
6. Create payment for User 3 and show Easebuzz is selected again
7. Show database table entries proving the sequence and status updates

## 13. Final recommendation

For demo:

- Use the current scaffold as-is
- Show alternation logic
- Show stored transaction rows
- Show success/failure update flow

For production:

- Integrate real Easebuzz API
- Integrate real Paytm API
- Add webhook verification
- Add reconciliation and logging
- Move credentials to secure storage
