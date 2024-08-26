/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TLeaderboardRecord_Upsert
						
AUTHOR	:	Ignyte Software Inc © 2011 (DLG 5.0.0.8)
DATE	:	8/12/2024 2:32:23 PM

INPUTS	: 
		@Key uniqueidentifier  
		@TOfficialTournamentToGameTypeKey uniqueidentifier  
		@TTraditionalEntryKey uniqueidentifier = null  
		@TFantasyEntryKey uniqueidentifier = null  
		@TIdentityUserId uniqueidentifier  
		@EntryName nvarchar(50)  
		@TournamentName nvarchar(125)  
		@Username nvarchar(25)  
		@Points int  
		@Position int  
		@DateLastUpdated datetime  
		@TStamp datetime  
		@DateCreated datetime  
		@CreatedBy varchar (50)  
		@LastUpdatedBy varchar (50) = null  
		@Source varchar (50)  

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will insert/Update 1 row in the table 'TLeaderboardRecord' 

----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TLeaderboardRecord_Upsert]
@Key uniqueidentifier , 
@TOfficialTournamentToGameTypeKey uniqueidentifier , 
@TTraditionalEntryKey uniqueidentifier = null , 
@TFantasyEntryKey uniqueidentifier = null , 
@TIdentityUserId uniqueidentifier , 
@EntryName nvarchar(50) , 
@TournamentName nvarchar(125) , 
@Username nvarchar(25) , 
@Points int , 
@Position int , 
@DateLastUpdated datetime , 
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
	EXEC gsp_TLeaderboardRecord_Insert @Key,@TOfficialTournamentToGameTypeKey,@TTraditionalEntryKey,@TFantasyEntryKey,@TIdentityUserId,@EntryName,@TournamentName,@Username,@Points,@Position,@DateLastUpdated,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@dlgErrorCode
--Check if record exists for update, if not insert.
ELSE IF EXISTS(SELECT 1 FROM [dbo].TLeaderboardRecord WHERE [Key] = @Key)
	EXEC gsp_TLeaderboardRecord_Update @Key,@TOfficialTournamentToGameTypeKey,@TTraditionalEntryKey,@TFantasyEntryKey,@TIdentityUserId,@EntryName,@TournamentName,@Username,@Points,@Position,@DateLastUpdated,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@dlgErrorCode
ELSE
	EXEC gsp_TLeaderboardRecord_Insert @Key,@TOfficialTournamentToGameTypeKey,@TTraditionalEntryKey,@TFantasyEntryKey,@TIdentityUserId,@EntryName,@TournamentName,@Username,@Points,@Position,@DateLastUpdated,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@dlgErrorCode


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR