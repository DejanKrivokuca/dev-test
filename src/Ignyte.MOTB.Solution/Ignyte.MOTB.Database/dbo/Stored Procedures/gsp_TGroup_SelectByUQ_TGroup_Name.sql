/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TGroup_SelectByUQ_TGroup_Name
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.14.3)
DATE	:	2025-12-26 19:10:49

INPUTS	: 
		@Name nvarchar(50) 

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select row(s) from the table 'TGroup'
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TGroup_SelectByUQ_TGroup_Name]
@Name nvarchar(50) ,
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON

-- SELECT a row from the table
SELECT	[Key],[LeaderTIdentityUserId],[SubscrptionTStripePlanKey],[TMessageBoardKey],[Name],[ShortName],[IsPublic],[TournamentCredits],[IsOfficial],[IsSystem],[IsActive],[DateTimeLastViewed],[TStamp],[DateCreated],[CreatedBy],[LastUpdatedBy],[Source]
FROM	[dbo].[TGroup]
WHERE
	[Name] = @Name

-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR