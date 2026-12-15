/*
   Brio Activaciones - SQL Server seed data
   Run schema.sql first, then run this script in the target database.
   The script is idempotent for campaigns, assignments, and prospect identity.
*/

SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRANSACTION;

DECLARE @PdvCampaignId UNIQUEIDENTIFIER = '11111111-1111-1111-1111-111111111111';
DECLARE @UniCampaignId UNIQUEIDENTIFIER = '22222222-2222-2222-2222-222222222222';
DECLARE @FerCampaignId UNIQUEIDENTIFIER = '33333333-3333-3333-3333-333333333333';
DECLARE @SyntheticProspectsToInsert INT = 20;

IF NOT EXISTS (SELECT 1 FROM dbo.campaigns WHERE Code = N'PDV-27')
BEGIN
    INSERT INTO dbo.campaigns
    (
        Id, Code, BrandName, Name, StartsAt, EndsAt, MinimumAge, MaximumAge,
        GiftQuota, GiftsClaimed, PolicyVersion
    )
    VALUES
    (
        @PdvCampaignId,
        N'PDV-27',
        N'Cervecería Quebrada Alta',
        N'Activación en puntos de venta',
        '2026-11-01 00:00:00 -05:00',
        '2027-06-30 23:59:59 -05:00',
        18,
        NULL,
        6000,
        5588,
        N'PTD-2026-03'
    );
END;

IF NOT EXISTS (SELECT 1 FROM dbo.campaigns WHERE Code = N'UNI-27')
BEGIN
    INSERT INTO dbo.campaigns
    (
        Id, Code, BrandName, Name, StartsAt, EndsAt, MinimumAge, MaximumAge,
        GiftQuota, GiftsClaimed, PolicyVersion
    )
    VALUES
    (
        @UniCampaignId,
        N'UNI-27',
        N'Banco Nímbar',
        N'Ruta universitaria Cuenta Joven',
        '2026-12-01 00:00:00 -05:00',
        '2027-11-30 23:59:59 -05:00',
        18,
        28,
        20000,
        2,
        N'PTD-2026-03'
    );
END;

IF NOT EXISTS (SELECT 1 FROM dbo.campaigns WHERE Code = N'FER-OCT26')
BEGIN
    /* GiftsClaimed represents the exhausted financed quota; the incident delivered 4,180 historically. */
    INSERT INTO dbo.campaigns
    (
        Id, Code, BrandName, Name, StartsAt, EndsAt, MinimumAge, MaximumAge,
        GiftQuota, GiftsClaimed, PolicyVersion
    )
    VALUES
    (
        @FerCampaignId,
        N'FER-OCT26',
        N'Cervecería Quebrada Alta',
        N'Feria de Octubre (piloto)',
        '2026-10-20 00:00:00 -05:00',
        '2026-10-27 23:59:59 -05:00',
        18,
        NULL,
        4000,
        4000,
        N'PTD-2026-02'
    );
END;

INSERT INTO dbo.campaign_promoter_assignments (CampaignId, PromoterId)
SELECT @PdvCampaignId, V.PromoterId
FROM (VALUES (N'PRM-014'), (N'PRM-022')) V(PromoterId)
WHERE NOT EXISTS
(
    SELECT 1
    FROM dbo.campaign_promoter_assignments A
    WHERE A.CampaignId = @PdvCampaignId
      AND A.PromoterId = V.PromoterId
);

INSERT INTO dbo.campaign_promoter_assignments (CampaignId, PromoterId)
SELECT @UniCampaignId, N'PRM-022'
WHERE NOT EXISTS
(
    SELECT 1
    FROM dbo.campaign_promoter_assignments
    WHERE CampaignId = @UniCampaignId
      AND PromoterId = N'PRM-022'
);

INSERT INTO dbo.campaign_promoter_assignments (CampaignId, PromoterId)
SELECT @FerCampaignId, N'PRM-031'
WHERE NOT EXISTS
(
    SELECT 1
    FROM dbo.campaign_promoter_assignments
    WHERE CampaignId = @FerCampaignId
      AND PromoterId = N'PRM-031'
);

INSERT INTO dbo.prospects
(
    Id, CampaignId, DocumentType, DocumentNumber, FirstName, LastName, BirthDate,
    PhoneNumber, Email, City, AuthorizedChannels, PolicyAccepted, PolicyVersion,
    PolicyAcceptedAt, PromoterId, GiftDelivered, RegisteredAt
)
SELECT
    V.Id, V.CampaignId, V.DocumentType, V.DocumentNumber, V.FirstName, V.LastName,
    V.BirthDate, V.PhoneNumber, V.Email, V.City, V.AuthorizedChannels,
    V.PolicyAccepted, V.PolicyVersion, V.PolicyAcceptedAt, V.PromoterId,
    V.GiftDelivered, V.RegisteredAt
FROM
(
    VALUES
    (
        '40111111-1111-1111-1111-111111111111', @PdvCampaignId, 0, N'1032458871',
        N'Julián Andrés', N'Salcedo Ríos', CAST('1994-02-11' AS DATE), N'3204417788',
        N'j.salcedo@correo.com', N'Bogotá', N'0,1', CAST(1 AS BIT), N'PTD-2026-03',
        CAST('2026-12-02 10:14:00 -05:00' AS DATETIMEOFFSET), N'PRM-014', CAST(1 AS BIT),
        CAST('2026-12-02 10:14:00 -05:00' AS DATETIMEOFFSET)
    ),
    (
        '40111111-1111-1111-1111-111111111112', @PdvCampaignId, 1, N'845221',
        N'Mariana Belén', N'Ortega', CAST('1999-07-30' AS DATE), N'3016652210',
        N'mbortega@correo.com', N'Medellín', N'', CAST(1 AS BIT), N'PTD-2026-03',
        CAST('2026-12-02 10:21:00 -05:00' AS DATETIMEOFFSET), N'PRM-014', CAST(1 AS BIT),
        CAST('2026-12-02 10:21:00 -05:00' AS DATETIMEOFFSET)
    ),
    (
        '40222222-2222-2222-2222-222222222221', @UniCampaignId, 0, N'1001877345',
        N'Sara Lucía', N'Montoya Gil', CAST('2005-09-03' AS DATE), N'3128890011',
        N'sara.montoya@correo.com', N'Cali', N'2', CAST(1 AS BIT), N'PTD-2026-03',
        CAST('2026-12-03 09:02:00 -05:00' AS DATETIMEOFFSET), N'PRM-022', CAST(1 AS BIT),
        CAST('2026-12-03 09:02:00 -05:00' AS DATETIMEOFFSET)
    ),
    (
        '40222222-2222-2222-2222-222222222222', @UniCampaignId, 2, N'5562201',
        N'Daniel José', N'Peña Rangel', CAST('2003-01-19' AS DATE), N'3507721345',
        N'dpena@correo.com', N'Barranquilla', N'0,2', CAST(1 AS BIT), N'PTD-2026-03',
        CAST('2026-12-03 09:10:00 -05:00' AS DATETIMEOFFSET), N'PRM-022', CAST(1 AS BIT),
        CAST('2026-12-03 09:10:00 -05:00' AS DATETIMEOFFSET)
    ),
    (
        '40222222-2222-2222-2222-222222222223', @UniCampaignId, 0, N'1007345120',
        N'Valeria', N'Cárdenas Ruiz', CAST('2004-11-08' AS DATE), N'3184402219',
        N'vcardenas@correo.com', N'Bucaramanga', N'0', CAST(1 AS BIT), N'PTD-2026-03',
        CAST('2026-12-04 21:47:00 -05:00' AS DATETIMEOFFSET), N'WEB-FORM', CAST(0 AS BIT),
        CAST('2026-12-04 21:47:00 -05:00' AS DATETIMEOFFSET)
    )
) V
(
    Id, CampaignId, DocumentType, DocumentNumber, FirstName, LastName, BirthDate,
    PhoneNumber, Email, City, AuthorizedChannels, PolicyAccepted, PolicyVersion,
    PolicyAcceptedAt, PromoterId, GiftDelivered, RegisteredAt
)
WHERE NOT EXISTS (SELECT 1 FROM dbo.prospects P WHERE P.Id = V.Id);

/*
   Development seed: insert a small synthetic sample by default.
   Set @SyntheticProspectsToInsert to 239997 for the full performance dataset.
*/
;WITH Digits AS
(
    SELECT D FROM (VALUES (0), (1), (2), (3), (4), (5), (6), (7), (8), (9)) V(D)
), Numbers AS
(
    SELECT TOP (@SyntheticProspectsToInsert)
        ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS N
    FROM Digits A
    CROSS JOIN Digits B
    CROSS JOIN Digits C
    CROSS JOIN Digits D
    CROSS JOIN Digits E
    CROSS JOIN Digits F
)
INSERT INTO dbo.prospects
(
    Id, CampaignId, DocumentType, DocumentNumber, FirstName, LastName, BirthDate,
    PhoneNumber, Email, City, AuthorizedChannels, PolicyAccepted, PolicyVersion,
    PolicyAcceptedAt, PromoterId, GiftDelivered, RegisteredAt
)
SELECT
    NEWID(),
    @UniCampaignId,
    0,
    CONVERT(NVARCHAR(12), 2000000000 + N),
    N'Synthetic',
    CONCAT(N'UNI-', RIGHT(CONCAT(N'000000', N), 6)),
    DATEFROMPARTS(2000 + (N % 9), 1, 1),
    CONVERT(NVARCHAR(30), 3000000000 + N),
    CONCAT(N'synthetic.', N, N'@example.invalid'),
    N'Bogotá',
    N'0',
    1,
    N'PTD-2026-03',
    DATEADD(SECOND, N % 86400, CAST('2026-12-01 12:00:00 -05:00' AS DATETIMEOFFSET)),
    N'WEB-FORM',
    0,
    DATEADD(SECOND, N % 86400, CAST('2026-12-01 12:00:00 -05:00' AS DATETIMEOFFSET))
FROM Numbers
WHERE NOT EXISTS
(
    SELECT 1
    FROM dbo.prospects P
    WHERE P.CampaignId = @UniCampaignId
      AND P.DocumentNumber = CONVERT(NVARCHAR(12), 2000000000 + N)
);

COMMIT TRANSACTION;
