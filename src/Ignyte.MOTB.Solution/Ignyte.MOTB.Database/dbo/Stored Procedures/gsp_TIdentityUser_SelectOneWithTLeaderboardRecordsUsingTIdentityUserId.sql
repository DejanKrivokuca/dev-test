/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TIdentityUser_SelectOneWithTLeaderboardRecordsUsingTIdentityUserId
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.14.3)
DATE	:	2025-02-20 13:35:26

INPUTS	: 
		@Id uniqueidentifier 

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select a row from the table 'TIdentityUser' and also the respective child records from 'TLeaderboardRecords'
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TIdentityUser_SelectOneWithTLeaderboardRecordsUsingTIdentityUserId]
@Id uniqueidentifier ,
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON

-- SELECT a row from the main table
											
EXEC gsp_TIdentityUser_SelectByPrimaryKey @Id = @Id ,@dlgErrorCode=@dlgErrorCode
EXEC gsp_TLeaderboardRecord_SelectAllByForeignKeyTIdentityUserId  @Id = @Id, @dlgErrorCode=@dlgErrorCode

-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR