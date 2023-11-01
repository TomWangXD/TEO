/*
	Staffing Changes Remote Approver
	Created By: Anthony Chiffy
	Created On: 11/01/23
	Description: Approver is on vacation and needs forced approval
*/
BEGIN TRY
	BEGIN TRANSACTION

	DECLARE @Approver NVARCHAR(50)
	SET @Approver = 'yliu'

	DECLARE @StaffingChangeIds TABLE (
		id INT NOT NULL
	)
	INSERT INTO @StaffingChangeIds (id)
	VALUES (2076), (2077)

	SELECT [ID] AS [BEFORE]
		,[Name]
		,[ApprovingManager]
		,[HRApprover]
		,[HRApprovalDate]
		,[Status]
		,[HRComments]
	FROM [WorkforceManagement].[dbo].[StaffingChangesForm]
	WHERE [ID] IN (
		SELECT id FROM @StaffingChangeIds
	)

	UPDATE [WorkforceManagement].[dbo].[StaffingChangesForm]
	SET [HRApprover] = @Approver
		,[HRApprovalDate] = GETDATE()
		,[Status] = 'Completed'
		,[HRComments] = 'Approver is on vacation and approved this through email'
	FROM [WorkforceManagement].[dbo].[StaffingChangesForm]
	WHERE [ID] IN (
		SELECT id FROM @StaffingChangeIds
	)
	PRINT 'Staffing Changes have been completed'

	SELECT [ID] AS [AFTER]
		,[Name]
		,[ApprovingManager]
		,[HRApprover]
		,[HRApprovalDate]
		,[Status]
		,[HRComments]
	FROM [WorkforceManagement].[dbo].[StaffingChangesForm]
	WHERE [ID] IN (
		SELECT id FROM @StaffingChangeIds
	)

	COMMIT TRANSACTION
END TRY
BEGIN CATCH
	PRINT 'Unable to commit transaction. Rolling back!'
	ROLLBACK TRANSACTION
END CATCH