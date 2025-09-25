USE [master]
GO
-- ===============================================================================
-- Author:      Matt Petschauer
-- Create date: 2024-3-29
-- Description: Grant SVC permissions to Syteline
--
-- Modification History:
-- ---------------------
-- ===============================================================================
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
CREATE LOGIN [svc_TEO] 
WITH PASSWORD = 0x0200284EB01B9C171C7389315A083FD8F7968417BE5CBBFC5DC6A812A20E03C5B9D457DA0FBA11EB4465F4656CB3DBD8B667DDF05A7E0EE62878AFAA4439B9FD986985890BD7 HASHED,
SID = 0xB12F2C5BEEC17041BF7E619CFFBA7D93, DEFAULT_DATABASE = [master], CHECK_POLICY = OFF, CHECK_EXPIRATION = OFF
PRINT 'Login created'
GO


USE [IND_App]
GO

IF EXISTS 
    (SELECT [name] 
     FROM [IND_App].[sys].[database_principals]
     WHERE [name] = 'svc_TEO')
BEGIN
	DROP USER [svc_TEO];
	PRINT 'Existing user dropped'
END
GO

CREATE USER [svc_TEO] FOR LOGIN [svc_TEO] WITH DEFAULT_SCHEMA=[dbo]
PRINT 'User created'

GRANT SELECT ON [dbo].[IND_VirtualFactory_MST] TO [svc_TEO]
GRANT SELECT ON [dbo].[IND_ChangeOrder_Grp_mst] TO [svc_TEO]



PRINT 'User granted permissions'
GO
