USE [DotnetPracticalInterviewAssessment]
GO

-- Tracking monthly statistics for rewards and multipliers
CREATE TABLE [dbo].[CustomerMonthlyRewardTracking](
    [Id] [bigint] IDENTITY(1,1) PRIMARY KEY,
    [CustomerId] [bigint] NOT NULL,
    [Year] [int] NOT NULL,
    [Month] [int] NOT NULL,
    [PointsAccumulated] [int] NOT NULL DEFAULT 0,
    [CashbackAwarded] [bit] NOT NULL DEFAULT 0,
    [QualifyingTransferCount] [int] NOT NULL DEFAULT 0,
    [AirtimeAwarded] [bit] NOT NULL DEFAULT 0,
    [TenureMultiplierTransfers] [int] NOT NULL DEFAULT 0,
    CONSTRAINT [UC_CustomerMonthYear] UNIQUE([CustomerId], [Year], [Month]),
    CONSTRAINT [FK_CustomerMonthlyRewardTracking_CustomerData] FOREIGN KEY([CustomerId]) REFERENCES [dbo].[CustomerData] ([CustomerId])
)
GO

-- Supporting table for Idempotency extra credit
CREATE TABLE [dbo].[IdempotencyKeys] (
    [IdempotencyKey] [uniqueidentifier] PRIMARY KEY,
    [CreatedAt] [datetime] NOT NULL,
    [ResponseStatusCode] [int] NULL,
    [ResponseBody] [nvarchar](max) NULL
)
GO

-- Modifying TransactionData to hold transaction type and earned points
ALTER TABLE [dbo].[TransactionData] ADD [TransactionType] [varchar](50) NULL
GO

ALTER TABLE [dbo].[TransactionData] ADD [PointsEarned] [int] NOT NULL DEFAULT 0
GO

-- Existing transactions are likely transfers
UPDATE [dbo].[TransactionData] SET [TransactionType] = 'Transfer' WHERE [TransactionType] IS NULL
GO
