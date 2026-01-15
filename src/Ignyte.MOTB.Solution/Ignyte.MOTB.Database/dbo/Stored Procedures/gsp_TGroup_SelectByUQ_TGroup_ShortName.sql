/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TGroup_SelectByUQ_TGroup_ShortName
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.14.3)
DATE	:	2025-12-26 19:10:49

INPUTS	: 
		@ShortName nvarchar(20) 

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select row(s) from the table 'TGroup'
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TGroup_SelectByUQ_TGroup_ShortName]
@ShortName nvarchar(20) ,
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON

-- SELECT a row from the table
SELECT	[Key],[LeaderTIdentityUserId],[SubscrptionTStripePlanKey],[TMessageBoardKey],[Name],[ShortName],[IsPublic],[TournamentCredits],[IsOfficial],[IsSystem],[IsActive],[DateTimeLastViewed],[TStamp],[DateCreated],[CreatedBy],[LastUpdatedBy],[Source]
FROM	[dbo].[TGroup]
WHERE
	[ShortName] = @ShortName

-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR