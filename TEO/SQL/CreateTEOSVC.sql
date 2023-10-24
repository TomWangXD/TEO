-- ===============================================================================
-- Author:      Aaron Pixley
-- Create date: 03/24/2023
-- Description: Grant SVC permissions to Common and App DBs
--
-- Modification History:
-- ---------------------
--  08/14/2023 
--  10/23/2023 - NED - Modified for TEO
-- ===============================================================================

USE [master]
GO


IF EXISTS 
    (SELECT [name] 
     FROM [master].[sys].[server_principals]
     WHERE [name] = 'svc_TEO')
BEGIN
	DROP LOGIN [svc_TEO]
	PRINT 'Existing login dropped'
END
GO
/* For security reasons the login is created disabled and with a random password. */
/****** Object:  Login [svc_TEO]    Script Date: 2023-10-23 2:28:28 PM ******/
CREATE LOGIN [svc_TEO] WITH PASSWORD=0x0200C56C304A431ABCE6101D5D8B3016719E6D9414D2A4C1777D4EC4F7E8988249143296F4A20ABBFA91AE9AF6ECD3C5A1FCEDD54977CC3F707EF0EB8D08BC5C3BA5EA890EEC HASHED, SID = 0x71A93C4FB57E5E44BE157B12B7729F79, DEFAULT_DATABASE=[master], DEFAULT_LANGUAGE=[us_english], CHECK_EXPIRATION=OFF, CHECK_POLICY=OFF
GO
PRINT 'Login created'

---Micrometer DB
--USE [TEO]
--GO
--PRINT 'Using TEO Table'

IF EXISTS 
    (SELECT [name] 
     FROM [TEO].[sys].[database_principals]
     WHERE [name] = 'svc_TEO')
BEGIN
	DROP USER [svc_TEO];
	PRINT 'Existing user dropped from [TEO]'
END
GO
/****** Object:  User [svc_Micrometer]    Script Date: 2023-10-23 2:28:28 PM ******/
CREATE USER [svc_TEO] FOR LOGIN [svc_TEO] WITH DEFAULT_SCHEMA=[dbo]
GO
PRINT 'User created'
ALTER ROLE [db_datareader] ADD MEMBER [svc_TEO]
GO
ALTER ROLE [db_datawriter] ADD MEMBER [svc_TEO]
GO
PRINT 'User added to  roles'



---Common DB
USE [Common]
GO

PRINT 'Using Common Table'
IF EXISTS 
    (SELECT [name] 
     FROM [Common].[sys].[database_principals]
     WHERE [name] = 'svc_TEO')
BEGIN
	DROP USER [svc_TEO];
	PRINT 'Existing user dropped from [Common]'
END
GO


/****** Object:  User [svc_TEO]    Script Date: 2023-10-23 2:28:28 PM ******/
CREATE USER [svc_TEO] FOR LOGIN [svc_TEO] WITH DEFAULT_SCHEMA=[dbo]
GO

PRINT 'User created'
ALTER ROLE [db_datareader] ADD MEMBER [svc_TEO]
GO

PRINT 'User added to  roles'