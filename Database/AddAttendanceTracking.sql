/*
    Attendance Tracking Schema Script for ElectionCampaignDB
    --------------------------------------------------------
    Adds IsAttended and AttendedOn columns to dbo.CampaignMembers
    for tracking event attendance via Attendance QR scans.
*/

IF COL_LENGTH('dbo.CampaignMembers', 'IsAttended') IS NULL
BEGIN
    ALTER TABLE dbo.CampaignMembers
    ADD IsAttended BIT NOT NULL
        CONSTRAINT DF_CampaignMembers_IsAttended DEFAULT (0);
END
GO

IF COL_LENGTH('dbo.CampaignMembers', 'AttendedOn') IS NULL
BEGIN
    ALTER TABLE dbo.CampaignMembers
    ADD AttendedOn DATETIME NULL;
END
GO
