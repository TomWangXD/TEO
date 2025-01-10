

USE [TEO]
GO

BEGIN TRY
	BEGIN TRANSACTION

INSERT INTO [dbo].[TEOUserVisibilityExceptions]
           ([UserAccount]
           ,[SiteCode])
     VALUES
           ('twang','ECD'),('twang','BPD'),('deverson','ECD'),('deverson','BPD'),('cmerritt','ECD'),('cmerritt','BPD'),('dsgroi','ECD'),('dsgroi','BPD')
	
	PRINT 'Added TEOUserVisibilityExceptions users'


	COMMIT TRANSACTION
END TRY
BEGIN CATCH
	ROLLBACK TRANSACTION
END CATCH