-- ===============================================================================
-- Author:      Aaron Pixley
-- Create date: 03/24/2023
-- Description: Grant SVC permissions to Common and App DBs
--
-- Modification History:
-- ---------------------
--  08/14/2023 
--  10/23/2023 - NED - Modified for TEO
-- 10/30/2023 - apixley - fixed password to match Appsettings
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
--If password is changed, updated login with gui and run 'EXEC sp_help_revlogin' to get updated hash 
-- Login: svc_TEO
CREATE LOGIN [svc_TEO] WITH PASSWORD = 0x0200284EB01B9C171C7389315A083FD8F7968417BE5CBBFC5DC6A812A20E03C5B9D457DA0FBA11EB4465F4656CB3DBD8B667DDF05A7E0EE62878AFAA4439B9FD986985890BD7 HASHED, SID = 0xB12F2C5BEEC17041BF7E619CFFBA7D93, DEFAULT_DATABASE = [master], CHECK_POLICY = OFF, CHECK_EXPIRATION = OFF
GO
PRINT 'Login created'

USE [TEO]
GO
PRINT 'Using TEO Table'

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