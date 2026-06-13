IF DB_ID('PaymentGatewayDemo') IS NULL
BEGIN
    CREATE DATABASE PaymentGatewayDemo;
END;
GO

USE PaymentGatewayDemo;
GO

IF OBJECT_ID('dbo.PaymentTransaction', 'U') IS NOT NULL
BEGIN
    DROP TABLE dbo.PaymentTransaction;
END;
GO

IF OBJECT_ID('dbo.PaymentGatewayRotation', 'U') IS NOT NULL
BEGIN
    DROP TABLE dbo.PaymentGatewayRotation;
END;
GO

CREATE TABLE dbo.PaymentGatewayRotation
(
    RotationId INT NOT NULL PRIMARY KEY,
    LastGatewayServed VARCHAR(20) NULL,
    UpdatedOn DATETIME NOT NULL DEFAULT GETDATE()
);
GO

INSERT INTO dbo.PaymentGatewayRotation (RotationId, LastGatewayServed)
VALUES (1, NULL);
GO

CREATE TABLE dbo.PaymentTransaction
(
    PaymentTransactionId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    FullName NVARCHAR(100) NOT NULL,
    Email VARCHAR(150) NOT NULL,
    Phone VARCHAR(20) NOT NULL,
    Address NVARCHAR(500) NULL,
    GatewayName VARCHAR(20) NOT NULL,
    Amount DECIMAL(18,2) NOT NULL,
    OrderId VARCHAR(40) NOT NULL UNIQUE,
    PaymentStatus VARCHAR(20) NOT NULL,
    GatewayReferenceNo VARCHAR(100) NULL,
    ProviderOrderReference VARCHAR(100) NULL,
    ProviderSessionToken NVARCHAR(MAX) NULL,
    ProviderRawResponse NVARCHAR(MAX) NULL,
    FailureReason NVARCHAR(500) NULL,
    CreatedOn DATETIME NOT NULL DEFAULT GETDATE(),
    UpdatedOn DATETIME NULL
);
GO

IF OBJECT_ID('dbo.USP_CreatePaymentOrder', 'P') IS NOT NULL
BEGIN
    DROP PROCEDURE dbo.USP_CreatePaymentOrder;
END;
GO

CREATE PROCEDURE dbo.USP_CreatePaymentOrder
    @OrderId VARCHAR(40),
    @FullName NVARCHAR(100),
    @Email VARCHAR(150),
    @Phone VARCHAR(20),
    @Address NVARCHAR(500) = NULL,
    @Amount DECIMAL(18,2)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @NextGateway VARCHAR(20);

    BEGIN TRANSACTION;

    SELECT @NextGateway =
        CASE
            WHEN LastGatewayServed = 'Easebuzz' THEN 'Paytm'
            ELSE 'Easebuzz'
        END
    FROM dbo.PaymentGatewayRotation WITH (UPDLOCK, HOLDLOCK)
    WHERE RotationId = 1;

    UPDATE dbo.PaymentGatewayRotation
    SET LastGatewayServed = @NextGateway,
        UpdatedOn = GETDATE()
    WHERE RotationId = 1;

    INSERT INTO dbo.PaymentTransaction
    (
        FullName,
        Email,
        Phone,
        Address,
        GatewayName,
        Amount,
        OrderId,
        PaymentStatus,
        CreatedOn
    )
    VALUES
    (
        @FullName,
        @Email,
        @Phone,
        @Address,
        @NextGateway,
        @Amount,
        @OrderId,
        'Pending',
        GETDATE()
    );

    COMMIT TRANSACTION;

    SELECT
        @OrderId AS OrderId,
        @NextGateway AS GatewayName,
        @Amount AS Amount,
        'Pending' AS PaymentStatus;
END;
GO

IF OBJECT_ID('dbo.USP_GetPaymentByOrderId', 'P') IS NOT NULL
BEGIN
    DROP PROCEDURE dbo.USP_GetPaymentByOrderId;
END;
GO

CREATE PROCEDURE dbo.USP_GetPaymentByOrderId
    @OrderId VARCHAR(40)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        PaymentTransactionId,
        OrderId,
        FullName,
        Email,
        Phone,
        Address,
        GatewayName,
        Amount,
        PaymentStatus,
        GatewayReferenceNo,
        ProviderOrderReference,
        ProviderSessionToken,
        ProviderRawResponse,
        FailureReason,
        CreatedOn,
        UpdatedOn
    FROM dbo.PaymentTransaction
    WHERE OrderId = @OrderId;
END;
GO

IF OBJECT_ID('dbo.USP_SaveProviderOrderContext', 'P') IS NOT NULL
BEGIN
    DROP PROCEDURE dbo.USP_SaveProviderOrderContext;
END;
GO

CREATE PROCEDURE dbo.USP_SaveProviderOrderContext
    @OrderId VARCHAR(40),
    @ProviderOrderReference VARCHAR(100) = NULL,
    @ProviderSessionToken NVARCHAR(MAX) = NULL,
    @ProviderRawResponse NVARCHAR(MAX) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.PaymentTransaction
    SET ProviderOrderReference = @ProviderOrderReference,
        ProviderSessionToken = @ProviderSessionToken,
        ProviderRawResponse = @ProviderRawResponse,
        UpdatedOn = GETDATE()
    WHERE OrderId = @OrderId;
END;
GO

IF OBJECT_ID('dbo.USP_UpdatePaymentStatus', 'P') IS NOT NULL
BEGIN
    DROP PROCEDURE dbo.USP_UpdatePaymentStatus;
END;
GO

CREATE PROCEDURE dbo.USP_UpdatePaymentStatus
    @OrderId VARCHAR(40),
    @PaymentStatus VARCHAR(20),
    @GatewayReferenceNo VARCHAR(100) = NULL,
    @FailureReason NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.PaymentTransaction
    SET PaymentStatus = @PaymentStatus,
        GatewayReferenceNo = @GatewayReferenceNo,
        FailureReason = @FailureReason,
        UpdatedOn = GETDATE()
    WHERE OrderId = @OrderId;
END;
GO
