/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TLeaderboardRecord_Upsert
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.14.3)
DATE	:	2/6/2026 12:23:20 PM

INPUTS	: 
		@Key uniqueidentifier  
		@TOfficialTournamentToGameTypeKey uniqueidentifier  
		@TTraditionalEntryKey uniqueidentifier = null  
		@TFantasyEntryKey uniqueidentifier = null  
		@TRandomPickEntryKey uniqueidentifier = null  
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
		@PossiblePoints int  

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
@TRandomPickEntryKey uniqueidentifier = null , 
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
@PossiblePoints int , 
@dlgErrorCode int OUTPUT

AS

SET NOCOUNT ON


--Set default values for all defaulted columns in the table except for newsquentialid()
--since t-sql does not support this in stored procedures
SET @TStamp = ISNULL(@TStamp, (getdate()));
SET @DateCreated = ISNULL(@DateCreated, (getdate()));
SET @CreatedBy = ISNULL(@CreatedBy, (suser_sname()));
SET @Source = ISNULL(@Source, (app_name()));
SET @PossiblePoints = ISNULL(@PossiblePoints, ((0)));

--Check Primary Key First for Speed
IF (@Key IS NULL)
	EXEC gsp_TLeaderboardRecord_Insert @Key,@TOfficialTournamentToGameTypeKey,@TTraditionalEntryKey,@TFantasyEntryKey,@TRandomPickEntryKey,@TIdentityUserId,@EntryName,@TournamentName,@Username,@Points,@Position,@DateLastUpdated,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@PossiblePoints,@dlgErrorCode
--Check if record exists for update, if not insert.
ELSE IF EXISTS(SELECT 1 FROM [dbo].TLeaderboardRecord WHERE [Key] = @Key)
	EXEC gsp_TLeaderboardRecord_Update @Key,@TOfficialTournamentToGameTypeKey,@TTraditionalEntryKey,@TFantasyEntryKey,@TRandomPickEntryKey,@TIdentityUserId,@EntryName,@TournamentName,@Username,@Points,@Position,@DateLastUpdated,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@PossiblePoints,@dlgErrorCode
ELSE
	EXEC gsp_TLeaderboardRecord_Insert @Key,@TOfficialTournamentToGameTypeKey,@TTraditionalEntryKey,@TFantasyEntryKey,@TRandomPickEntryKey,@TIdentityUserId,@EntryName,@TournamentName,@Username,@Points,@Position,@DateLastUpdated,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@PossiblePoints,@dlgErrorCode


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR