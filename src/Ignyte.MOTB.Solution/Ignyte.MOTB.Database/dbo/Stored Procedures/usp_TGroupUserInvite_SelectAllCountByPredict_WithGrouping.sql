/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : usp_TGroupUserInvite_SelectAllCountByPredict_WithGrouping
						
AUTHOR	:	Dejan Krivokuca
DATE	:	2025-01-24 18:10:00

INPUTS	: 
		@Predict varchar(2000)

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select all rows count from the table 'TGroupUserInvite' 
				filtered by predict value 
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[usp_TGroupUserInvite_SelectAllCountByPredict_WithGrouping]
@Predict varchar(2000),
@dlgErrorCode int OUTPUT
AS
BEGIN
	SET NOCOUNT ON
	-- SELECT all row(s) count from the table filtered by field value
	DECLARE @Query nvarchar(max)

	-- Start of base query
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
				ROW_NUMBER() OVER (PARTITION BY GUI.Email, GUI.TGroupKey ORDER BY GUI.InvitationDate DESC) AS rn,
			-- MOTB-12691: Count per Email AND TGroupKey, not just Email
			COUNT(*) OVER(PARTITION BY GUI.Email, GUI.TGroupKey) AS TotalNumber
			FROM [dbo].[TGroupUserInvite] AS GUI
			WHERE GUI.IsAccepted = 0
		)
		SELECT COUNT(*)
		FROM LatestInvitation LI
		WHERE LI.rn = 1';

	-- Check if @Predict is empty or NULL
	IF (@Predict IS NOT NULL AND LTRIM(RTRIM(@Predict)) <> '')
	BEGIN
		-- Adding  WHERE clause if @Predict is not empty
		SET @Query += N' AND ' + @Predict;
	END

	EXEC sp_executesql @Query


	-- Get the Error Code for the statment just executed
	SET @dlgErrorCode = @@ERROR
END
