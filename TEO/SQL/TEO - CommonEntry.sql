-- ===============================================================================
-- Author:      Anthony Chiffy
-- Create date: 08/22/2023
-- Description: Add TEO to Common apps
--
--	Modification History:
--	---------------------
--	??/??/????	??	[Description]
-- ===============================================================================

USE [Common]
GO

DECLARE @Environment NVARCHAR(50)
SET @Environment = CASE
	WHEN @@SERVERNAME = 'APP-DB-PROD'
		THEN 'https://apps.ica.com/'
	WHEN @@SERVERNAME = 'APP-DB-STAGING'
		THEN 'https://apps-staging.ica.com/'
	WHEN @@SERVERNAME = 'APP-DB-TEST'
		THEN 'https://apps-test.ica.com/'
	WHEN @@SERVERNAME = 'APP-DB-DEV'
		THEN 'https://apps-dev.ica.com/'
		ELSE 'https://apps-dev.ica.com/'
END

IF NOT EXISTS (
	SELECT 1 
    FROM [dbo].[cmApplicationMaster]
    WHERE [DisplayName] LIKE '%TEO%'
)
BEGIN
	INSERT INTO [dbo].[cmApplicationMaster]
		([DisplayName], [SitePath], [Display])
	VALUES
		(N'TEO', @Environment + 'TEO', 1)

	PRINT 'App added to cmApplicationMaster'
END

DECLARE @AppId INT
SET @AppId = (
	SELECT TOP (1) [Id]
    FROM [dbo].[cmApplicationMaster]
    WHERE [DisplayName] LIKE '%TEO%'
	ORDER BY [Id] ASC
)

IF NOT EXISTS (
	SELECT 1 
    FROM [dbo].[cmApplicationPermission]
    WHERE [ApplicationId] = @AppId
)
BEGIN
	INSERT INTO [dbo].[cmApplicationPermission]
		([ApplicationId], [ActiveDirectoryGroup], [PermissionName], [Description], [Sequence], [DisplayPublicly])
	VALUES
		(@AppId, N'TEO Limited', N'Limited', 'Limited view permissions for TEO web app', 1, 1),
		(@AppId, N'TEO Users', N'User', 'Standard permissions for TEO web app', 2, 1),
		(@AppId, N'TEO Admin', N'Admin', 'Elevated permissions for Stakeholders of TEO web app', 3, 1)

	PRINT 'App permissions added to cmApplicationPermission'
END

IF NOT EXISTS (
	SELECT 1 
    FROM [dbo].[cmApplicationOwner]
    WHERE [ApplicationId] = @AppId
)
BEGIN
	DECLARE @mcampbell INT,
		@dwisner INT,
		@jmacpherson INT,
		@cnimon INT

	SET @mcampbell = (
		SELECT TOP (1) [Id]
		FROM [dbo].[cmEmployeeMaster]
		WHERE [SAMAccountName] = 'mcampbell'
		ORDER BY [ActiveForDisplay] DESC, [LastUpdated] DESC
	)
	SET @dwisner = (
		SELECT TOP (1) [Id]
		FROM [dbo].[cmEmployeeMaster]
		WHERE [SAMAccountName] = 'dwisner'
		ORDER BY [ActiveForDisplay] DESC, [LastUpdated] DESC
	)
	SET @jmacpherson = (
		SELECT TOP (1) [Id]
		FROM [dbo].[cmEmployeeMaster]
		WHERE [SAMAccountName] = 'jmacpherson'
		ORDER BY [ActiveForDisplay] DESC, [LastUpdated] DESC
	)
	SET @cnimon = (
		SELECT TOP (1) [Id]
		FROM [dbo].[cmEmployeeMaster]
		WHERE [SAMAccountName] = 'cnimon'
		ORDER BY [ActiveForDisplay] DESC, [LastUpdated] DESC
	)

	INSERT INTO [dbo].[cmApplicationOwner]
		([ApplicationId], [EmployeeId], [Sequence])
	VALUES
		(@AppId, @mcampbell, 1),
		(@AppId, @dwisner, 2),
		(@AppId, @jmacpherson, 3),
		(@AppId, @cnimon, 4)

	PRINT 'App owners added to cmApplicationOwner'
END