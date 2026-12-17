/*
    Database Schema & Relationship Fix Script for ElectionCampaignDB
    ----------------------------------------------------------------
    Fixes:
    1. Backfills QRCodeManagment.EventID -> Events.EventID
    2. Backfills CampaignMembers.EventID -> Events.EventID via QRCodeManagment / EventName+EventDate
    3. Removes orphaned QRCodeManagment and CampaignMembers rows whose parent Event was already deleted
    4. Widens EventName / EventLocation / EventState columns so long event metadata is not truncated
    5. Ensures Primary Keys and Foreign Key constraints (ON DELETE CASCADE from Events) exist
    6. Updates dbo.sp_DeleteEvent for transactional cleanup of CampaignMembers + QRCodeManagment + Events
*/

SET XACT_ABORT ON;
BEGIN TRANSACTION;

-- 1. Backfill QRCodeManagment.EventID from dbo.Events where NULL
UPDATE q
SET q.EventID = matched.EventID
FROM dbo.QRCodeManagment q
CROSS APPLY (
    SELECT TOP 1 e.EventID
    FROM dbo.Events e
    WHERE LOWER(LTRIM(RTRIM(e.EventName))) = LOWER(LTRIM(RTRIM(q.EventName)))
      AND e.EventDate = q.EventDate
    ORDER BY
        CASE
            WHEN LOWER(LTRIM(RTRIM(e.Location))) = LOWER(LTRIM(RTRIM(q.EventLocation))) THEN 0
            ELSE 1
        END,
        e.EventID DESC
) matched
WHERE q.EventID IS NULL;

-- 2. Delete orphaned CampaignMembers belonging to events no longer in dbo.Events
DELETE cm
FROM dbo.CampaignMembers cm
WHERE cm.QRCodeID IS NOT NULL
  AND NOT EXISTS (
      SELECT 1
      FROM dbo.QRCodeManagment q
      INNER JOIN dbo.Events e ON e.EventID = q.EventID
      WHERE q.QRCodeID = cm.QRCodeID
  )
  AND (
      cm.EventID IS NULL
      OR NOT EXISTS (SELECT 1 FROM dbo.Events e WHERE e.EventID = cm.EventID)
      OR cm.EventID = cm.QRCodeID
  );

DELETE cm
FROM dbo.CampaignMembers cm
WHERE cm.QRCodeID IS NULL
  AND (cm.EventID IS NULL OR NOT EXISTS (SELECT 1 FROM dbo.Events e WHERE e.EventID = cm.EventID))
  AND NOT EXISTS (
      SELECT 1
      FROM dbo.Events e
      WHERE LOWER(LTRIM(RTRIM(e.EventName))) = LOWER(LTRIM(RTRIM(ISNULL(cm.EventName, N''))))
        AND (cm.EventDate IS NULL OR e.EventDate = cm.EventDate)
  );

-- 3. Delete orphaned QRCodeManagment rows whose parent Event no longer exists in dbo.Events
DELETE q
FROM dbo.QRCodeManagment q
WHERE q.EventID IS NULL
   OR NOT EXISTS (SELECT 1 FROM dbo.Events e WHERE e.EventID = q.EventID);

-- 4. Fix CampaignMembers.EventID where legacy code stored QRCodeID instead of dbo.Events.EventID
UPDATE cm
SET cm.EventID = q.EventID
FROM dbo.CampaignMembers cm
INNER JOIN dbo.QRCodeManagment q ON q.QRCodeID = cm.QRCodeID
WHERE q.EventID IS NOT NULL
  AND (cm.EventID IS NULL OR cm.EventID <> q.EventID);

-- 5. Widen Event metadata columns so event titles/locations are never truncated
IF EXISTS (
    SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = 'QRCodeManagment' AND COLUMN_NAME = 'EventName'
      AND (CHARACTER_MAXIMUM_LENGTH IS NOT NULL AND CHARACTER_MAXIMUM_LENGTH < 200)
)
    ALTER TABLE dbo.QRCodeManagment ALTER COLUMN EventName NVARCHAR(200) NOT NULL;

IF EXISTS (
    SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = 'QRCodeManagment' AND COLUMN_NAME = 'EventLocation'
      AND (CHARACTER_MAXIMUM_LENGTH IS NOT NULL AND CHARACTER_MAXIMUM_LENGTH < 250)
)
    ALTER TABLE dbo.QRCodeManagment ALTER COLUMN EventLocation NVARCHAR(250) NOT NULL;

IF EXISTS (
    SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = 'CampaignMembers' AND COLUMN_NAME = 'EventName'
      AND (CHARACTER_MAXIMUM_LENGTH IS NOT NULL AND CHARACTER_MAXIMUM_LENGTH < 200)
)
    ALTER TABLE dbo.CampaignMembers ALTER COLUMN EventName NVARCHAR(200) NULL;

IF EXISTS (
    SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
    WHERE TABLE_SCHEMA = 'dbo' AND TABLE_NAME = 'CampaignMembers' AND COLUMN_NAME = 'EventLocation'
      AND (CHARACTER_MAXIMUM_LENGTH IS NOT NULL AND CHARACTER_MAXIMUM_LENGTH < 250)
)
    ALTER TABLE dbo.CampaignMembers ALTER COLUMN EventLocation NVARCHAR(250) NULL;

-- 6. Ensure Primary Keys exist
IF NOT EXISTS (SELECT 1 FROM sys.key_constraints WHERE type = 'PK' AND parent_object_id = OBJECT_ID('dbo.Events'))
    ALTER TABLE dbo.Events ADD CONSTRAINT PK_Events PRIMARY KEY CLUSTERED (EventID);

IF NOT EXISTS (SELECT 1 FROM sys.key_constraints WHERE type = 'PK' AND parent_object_id = OBJECT_ID('dbo.QRCodeManagment'))
    ALTER TABLE dbo.QRCodeManagment ADD CONSTRAINT PK_QRCodeManagment PRIMARY KEY CLUSTERED (QRCodeID);

IF NOT EXISTS (SELECT 1 FROM sys.key_constraints WHERE type = 'PK' AND parent_object_id = OBJECT_ID('dbo.CampaignMembers'))
    ALTER TABLE dbo.CampaignMembers ADD CONSTRAINT PK_CampaignMembers PRIMARY KEY CLUSTERED (MemberID);

-- 7. Add Foreign Keys (cascade from dbo.Events without multiple cascade path conflicts)
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_QRCodeManagment_Events')
BEGIN
    ALTER TABLE dbo.QRCodeManagment WITH CHECK
    ADD CONSTRAINT FK_QRCodeManagment_Events
        FOREIGN KEY (EventID) REFERENCES dbo.Events (EventID) ON DELETE CASCADE;
END

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_CampaignMembers_Events')
BEGIN
    ALTER TABLE dbo.CampaignMembers WITH CHECK
    ADD CONSTRAINT FK_CampaignMembers_Events
        FOREIGN KEY (EventID) REFERENCES dbo.Events (EventID) ON DELETE CASCADE;
END

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_CampaignMembers_QRCodeManagment')
BEGIN
    ALTER TABLE dbo.CampaignMembers WITH CHECK
    ADD CONSTRAINT FK_CampaignMembers_QRCodeManagment
        FOREIGN KEY (QRCodeID) REFERENCES dbo.QRCodeManagment (QRCodeID) ON DELETE NO ACTION;
END

COMMIT TRANSACTION;
GO

-- 8. Update sp_DeleteEvent so direct DB/stored procedure calls also clean up child records cleanly
CREATE OR ALTER PROCEDURE dbo.sp_DeleteEvent
    @EventID INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @EventName NVARCHAR(200) = N'';
    DECLARE @EventDate DATE = NULL;

    SELECT
        @EventName = ISNULL(EventName, N''),
        @EventDate = EventDate
    FROM dbo.Events
    WHERE EventID = @EventID;

    IF @@ROWCOUNT = 0
    BEGIN
        COMMIT TRANSACTION;
        SELECT 0 AS DeletedRows;
        RETURN;
    END

    DELETE cm
    FROM dbo.CampaignMembers cm
    WHERE cm.EventID = @EventID
       OR cm.QRCodeID IN (
           SELECT q.QRCodeID
           FROM dbo.QRCodeManagment q
           WHERE q.EventID = @EventID
              OR (
                  q.EventID IS NULL
                  AND LOWER(LTRIM(RTRIM(q.EventName))) = LOWER(LTRIM(RTRIM(@EventName)))
                  AND (@EventDate IS NULL OR q.EventDate = @EventDate)
              )
       );

    DELETE FROM dbo.QRCodeManagment
    WHERE EventID = @EventID
       OR (
           EventID IS NULL
           AND LOWER(LTRIM(RTRIM(EventName))) = LOWER(LTRIM(RTRIM(@EventName)))
           AND (@EventDate IS NULL OR EventDate = @EventDate)
       );

    DELETE FROM dbo.Events
    WHERE EventID = @EventID;

    DECLARE @DeletedRows INT = @@ROWCOUNT;
    COMMIT TRANSACTION;

    SELECT @DeletedRows AS DeletedRows;
END;
GO
