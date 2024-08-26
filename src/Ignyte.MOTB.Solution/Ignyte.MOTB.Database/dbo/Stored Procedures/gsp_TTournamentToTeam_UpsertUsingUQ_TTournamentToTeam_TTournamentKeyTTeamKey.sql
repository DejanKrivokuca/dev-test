/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TTournamentToTeam_UpsertUsingUQ_TTournamentToTeam_TTournamentKeyTTeamKey
						
AUTHOR	:	Ignyte Software Inc © 2011 (DLG 5.0.0.8)
DATE	:	8/12/2024 2:32:17 PM

INPUTS	: 
		@Key uniqueidentifier  
		@TTournamentKey uniqueidentifier  
		@TTeamKey uniqueidentifier  
		@Conference nvarchar(50)  
		@OverallRecord nvarchar(7)  
		@ConferenceRecord nvarchar(7)  
		@Seed int  
		@FantasyValue int  
		@TStamp datetime  
		@DateCreated datetime  
		@CreatedBy varchar (50)  
		@LastUpdatedBy varchar (50)  
		@Source varchar (50)  

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will insert/Update 1 row in the table 'TTournamentToTeam' 

----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TTournamentToTeam_UpsertUsingUQ_TTournamentToTeam_TTournamentKeyTTeamKey]
@Key uniqueidentifier , 
@TTournamentKey uniqueidentifier , 
@TTeamKey uniqueidentifier , 
@Conference nvarchar(50) , 
@OverallRecord nvarchar(7) , 
@ConferenceRecord nvarchar(7) , 
@Seed int , 
@FantasyValue int , 
@TStamp datetime , 
@DateCreated datetime , 
@CreatedBy varchar (50) , 
@LastUpdatedBy varchar (50) , 
@Source varchar (50) , 
@dlgErrorCode int OUTPUT

AS

SET NOCOUNT ON


--Check Primary Key First for Speed
IF (@Key IS NULL)
	EXEC gsp_TTournamentToTeam_Insert @Key,@TTournamentKey,@TTeamKey,@Conference,@OverallRecord,@ConferenceRecord,@Seed,@FantasyValue,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@dlgErrorCode
--Check if record exists for update, if not insert.
ELSE IF EXISTS(SELECT 1 FROM [dbo].TTournamentToTeam WHERE [TTeamKey] = @TTeamKey
 AND [TTournamentKey] = @TTournamentKey)
	EXEC gsp_TTournamentToTeam_Update @Key,@TTournamentKey,@TTeamKey,@Conference,@OverallRecord,@ConferenceRecord,@Seed,@FantasyValue,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@dlgErrorCode
ELSE
	EXEC gsp_TTournamentToTeam_Insert @Key,@TTournamentKey,@TTeamKey,@Conference,@OverallRecord,@ConferenceRecord,@Seed,@FantasyValue,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@dlgErrorCode


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR