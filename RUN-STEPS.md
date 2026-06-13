# How To Run This Web Forms Demo

## What this project is

This is an ASP.NET Web Forms `Web Site` project.

That means:

- it can run without a `.csproj`
- it can be opened directly as a website in Visual Studio
- I have also added a `.sln` so it is easier to open

## Files to open

Open this file in Visual Studio:

- `PaymentGatewayWebForms.sln`

## Prerequisites

1. Visual Studio 2022 with `ASP.NET and web development` workload
2. `.NET Framework 4.8` targeting pack
3. SQL Server or SQL Server Express
4. IIS Express enabled in Visual Studio

## Database setup

Run this SQL script first:

- `Database/01_CreatePaymentGatewayDemo.sql`

This will create:

- database `PaymentGatewayDemo`
- payment tables
- stored procedures

## Connection string

Open:

- `web.config`

Default connection string is:

```xml
Data Source=.;Initial Catalog=PaymentGatewayDemo;Integrated Security=True
```

Change `Data Source` if your SQL Server instance is different, for example:

```xml
Data Source=.\\SQLEXPRESS;Initial Catalog=PaymentGatewayDemo;Integrated Security=True
```

## How to run in Visual Studio

1. Open `PaymentGatewayWebForms.sln`
2. Allow Visual Studio to load the website
3. Right-click `Payment.aspx`
4. Click `Set As Start Page`
5. Press `F5`

Expected start URL:

- `http://localhost:54321/Payment.aspx`

## Sandbox flow to test hosted screens

1. Submit first payment
2. It should open `EasebuzzPayment.aspx`
3. The page should continue to Easebuzz sandbox checkout
4. Go back and create second payment
5. It should open `PaytmPayment.aspx`
6. The page should continue to Paytm sandbox hosted screen
7. Create third payment
8. It should again open `EasebuzzPayment.aspx`

## If solution does not open

Use Visual Studio menu:

1. `File`
2. `Open`
3. `Web Site`
4. Browse to folder `PaymentGatewayWebForms`

Then run `Payment.aspx`.

## If you get SQL errors

Check:

1. SQL Server service is running
2. database script executed successfully
3. `web.config` connection string matches your SQL instance

## Important note

This project now points to real sandbox gateway screens, but you still need valid merchant credentials for:

- Easebuzz test environment
- Paytm staging

Without those credentials, the gateway launch pages will show configuration errors.
