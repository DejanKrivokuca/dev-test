/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TFantasyDraftedTeam_UpsertUsingUQ_TFantasyDraftedTeam_TFantasyEntryKeyTTeamKey
						
AUTHOR	:	Ignyte Software Inc © 2011 (DLG 5.0.0.8)
DATE	:	8/12/2024 2:32:21 PM

INPUTS	: 
		@Key uniqueidentifier  
		@TFantasyEntryKey uniqueidentifier  
		@TTeamKey uniqueidentifier  
		@TStamp datetime  
		@DateCreated datetime  
		@CreatedBy varchar (50)  
		@LastUpdatedBy varchar (50) = null  
		@Source varchar (50)  

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will insert/Update 1 row in the table 'TFantasyDraftedTeam' 

----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TFantasyDraftedTeam_UpsertUsingUQ_TFantasyDraftedTeam_TFantasyEntryKeyTTeamKey]
@Key uniqueidentifier , 
@TFantasyEntryKey uniqueidentifier , 
@TTeamKey uniqueidentifier , 
@TStamp datetime , 
@DateCreated datetime , 
@CreatedBy varchar (50) , 
@LastUpdatedBy varchar (50) = null , 
@Source varchar (50) , 
@dlgErrorCode int OUTPUT

AS

SET NOCOUNT ON


--Check Primary Key First for Speed
IF (@Key IS NULL)
	EXEC gsp_TFantasyDraftedTeam_Insert @Key,@TFantasyEntryKey,@TTeamKey,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@dlgErrorCode
--Check if record exists for update, if not insert.
ELSE IF EXISTS(SELECT 1 FROM [dbo].TFantasyDraftedTeam WHERE [TFantasyEntryKey] = @TFantasyEntryKey
 AND [TTeamKey] = @TTeamKey)
	EXEC gsp_TFantasyDraftedTeam_Update @Key,@TFantasyEntryKey,@TTeamKey,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@dlgErrorCode
ELSE
	EXEC gsp_TFantasyDraftedTeam_Insert @Key,@TFantasyEntryKey,@TTeamKey,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@dlgErrorCode


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR