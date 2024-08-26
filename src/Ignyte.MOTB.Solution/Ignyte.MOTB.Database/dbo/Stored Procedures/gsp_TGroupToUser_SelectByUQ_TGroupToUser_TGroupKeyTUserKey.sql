/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TGroupToUser_SelectByUQ_TGroupToUser_TGroupKeyTUserKey
						
AUTHOR	:	Ignyte Software Inc © 2011 (DLG 5.0.0.8)
DATE	:	8/12/2024 2:32:16 PM

INPUTS	: 
		@TGroupKey uniqueidentifier 
		@TIdentityUserId uniqueidentifier 

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select row(s) from the table 'TGroupToUser'
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TGroupToUser_SelectByUQ_TGroupToUser_TGroupKeyTUserKey]
@TGroupKey uniqueidentifier ,
@TIdentityUserId uniqueidentifier ,
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON

-- SELECT a row from the table
SELECT	[Key],[TGroupKey],[TIdentityUserId],[TStamp],[DateCreated],[CreatedBy],[LastUpdatedBy],[Source]
FROM	[dbo].[TGroupToUser]
WHERE
	[TGroupKey] = @TGroupKey
 AND [TIdentityUserId] = @TIdentityUserId

-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR