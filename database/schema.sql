/*
   Brio Activaciones - SQL Server schema
   This script creates the database if it does not exist, then creates its schema.
*/

IF DB_ID(N'BrioActivaciones') IS NULL
BEGIN
    EXEC(N'CREATE DATABASE [BrioActivaciones]');
END;
GO

USE [BrioActivaciones];
GO

IF OBJECT_ID(N'dbo.campaigns', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.campaigns
    (
        Id UNIQUEIDENTIFIER NOT NULL,
        Code NVARCHAR(50) NOT NULL,
        BrandName NVARCHAR(200) NOT NULL,
        Name NVARCHAR(200) NOT NULL,
        StartsAt DATETIMEOFFSET(7) NOT NULL,
        EndsAt DATETIMEOFFSET(7) NOT NULL,
        MinimumAge INT NOT NULL,
        MaximumAge INT NULL,
        GiftQuota INT NOT NULL,
        GiftsClaimed INT NOT NULL,
        PolicyVersion NVARCHAR(30) NOT NULL,

        CONSTRAINT PK_campaigns PRIMARY KEY (Id),
        CONSTRAINT UQ_campaigns_Code UNIQUE (Code),
        CONSTRAINT CK_campaigns_DateRange CHECK (EndsAt >= StartsAt),
        CONSTRAINT CK_campaigns_Ages CHECK
        (
            MinimumAge >= 0
            AND MinimumAge <= 120
            AND (MaximumAge IS NULL OR (MaximumAge >= MinimumAge AND MaximumAge <= 120))
        ),
        CONSTRAINT CK_campaigns_GiftQuota CHECK
        (
            GiftQuota >= 0
            AND GiftsClaimed >= 0
            AND GiftsClaimed <= GiftQuota
        )
    );
END;
GO

IF OBJECT_ID(N'dbo.campaign_promoter_assignments', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.campaign_promoter_assignments
    (
        CampaignId UNIQUEIDENTIFIER NOT NULL,
        PromoterId NVARCHAR(50) NOT NULL,

        CONSTRAINT PK_campaign_promoter_assignments PRIMARY KEY (CampaignId, PromoterId),
        CONSTRAINT FK_campaign_promoter_assignments_Campaign
            FOREIGN KEY (CampaignId) REFERENCES dbo.campaigns (Id)
    );
END;
GO

IF OBJECT_ID(N'dbo.prospects', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.prospects
    (
        Id UNIQUEIDENTIFIER NOT NULL,
        CampaignId UNIQUEIDENTIFIER NOT NULL,
        DocumentType INT NOT NULL,
        DocumentNumber NVARCHAR(12) NOT NULL,
        FirstName NVARCHAR(150) NOT NULL,
        LastName NVARCHAR(150) NOT NULL,
        BirthDate DATE NOT NULL,
        PhoneNumber NVARCHAR(30) NOT NULL,
        Email NVARCHAR(254) NOT NULL,
        City NVARCHAR(100) NOT NULL,
        AuthorizedChannels NVARCHAR(100) NOT NULL,
        PolicyAccepted BIT NOT NULL,
        PolicyVersion NVARCHAR(30) NOT NULL,
        PolicyAcceptedAt DATETIMEOFFSET(7) NOT NULL,
        PromoterId NVARCHAR(50) NOT NULL,
        GiftDelivered BIT NOT NULL,
        RegisteredAt DATETIMEOFFSET(7) NOT NULL,
        DeletedAt DATETIMEOFFSET(7) NULL,

        CONSTRAINT PK_prospects PRIMARY KEY (Id),
        CONSTRAINT FK_prospects_Campaign
            FOREIGN KEY (CampaignId) REFERENCES dbo.campaigns (Id),
        CONSTRAINT CK_prospects_DocumentType CHECK (DocumentType IN (0, 1, 2, 3)),
        CONSTRAINT CK_prospects_PolicyAccepted CHECK (PolicyAccepted = 1)
    );
END;
GO

IF COL_LENGTH(N'dbo.prospects', N'DeletedAt') IS NULL
BEGIN
    ALTER TABLE dbo.prospects ADD DeletedAt DATETIMEOFFSET(7) NULL;
END;
GO

IF EXISTS
(
    SELECT 1
    FROM sys.key_constraints
    WHERE name = N'UQ_prospects_CampaignDocument'
      AND parent_object_id = OBJECT_ID(N'dbo.prospects')
)
BEGIN
    ALTER TABLE dbo.prospects DROP CONSTRAINT UQ_prospects_CampaignDocument;
END;
GO

IF NOT EXISTS
(
    SELECT 1
    FROM sys.indexes
    WHERE name = N'UX_prospects_ActiveCampaignDocument'
      AND object_id = OBJECT_ID(N'dbo.prospects')
)
BEGIN
    CREATE UNIQUE INDEX UX_prospects_ActiveCampaignDocument
        ON dbo.prospects (CampaignId, DocumentType, DocumentNumber)
        WHERE DeletedAt IS NULL;
END;
GO

IF NOT EXISTS
(
    SELECT 1
    FROM sys.indexes
    WHERE name = N'IX_campaign_promoter_assignments_PromoterId'
      AND object_id = OBJECT_ID(N'dbo.campaign_promoter_assignments')
)
BEGIN
    CREATE INDEX IX_campaign_promoter_assignments_PromoterId
        ON dbo.campaign_promoter_assignments (PromoterId);
END;
GO

IF NOT EXISTS
(
    SELECT 1
    FROM sys.indexes
    WHERE name = N'IX_prospects_Campaign_RegisteredAt'
      AND object_id = OBJECT_ID(N'dbo.prospects')
)
BEGIN
    CREATE INDEX IX_prospects_Campaign_RegisteredAt
        ON dbo.prospects (CampaignId, RegisteredAt DESC, Id DESC);
END;
GO
