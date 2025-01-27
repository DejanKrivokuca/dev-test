/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : usp_TGroupUserInvite_SelectAllCountByField_WithGrouping
						
AUTHOR	:	Dejan Krivokuca
DATE	:	2025-01-24 18:10:00

INPUTS	: 
		@Field varchar(100)
		@Value varchar(2000)

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select all rows count from the table 'TGroupUserInvite' 
				filtered by field value 
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[usp_TGroupUserInvite_SelectAllCountByField_WithGrouping]
@Field varchar(100),
@Value varchar(2000),
@dlgErrorCode int OUTPUT
AS
BEGIN
	SET NOCOUNT ON
	SET @Value = REPLACE(@Value,'''','''''')
	-- SELECT all row(s) count from the table filtered by field value
	DECLARE @Query nvarchar(max)

	SET @Query = N'
		WITH LatestInvitation AS (
			SELECT 
				GUI.[Key],
				GUI.Email,			
				GUI.TIdentityUserId,
				GUI.TGroupKey,
				GUI.IsAccepted,
				GUI.InvitationDate,			
				GUI.DateAccepted,
				GUI.TStamp,
				GUI.DateCreated,
				GUI.CreatedBy,
				GUI.LastUpdatedBy,
				GUI.Source,
				ROW_NUMBER() OVER (PARTITION BY GUI.Email ORDER BY GUI.InvitationDate DESC) AS rn,
				COUNT(*) OVER(PARTITION BY GUI.Email) AS TotalNumber
			FROM [dbo].[TGroupUserInvite] AS GUI
			WHERE GUI.IsAccepted = 0
		)
		FROM LatestInvitation LI
		WHERE LI.rn = 1 
		AND [' + REPLACE(@Field, ']', ']]') + '] LIKE @Value'

	EXEC sp_executesql @Query, N'@Value nvarchar(2000)', @Value

	-- Get the Error Code for the statment just executed
	SET @dlgErrorCode = @@ERROR
END
