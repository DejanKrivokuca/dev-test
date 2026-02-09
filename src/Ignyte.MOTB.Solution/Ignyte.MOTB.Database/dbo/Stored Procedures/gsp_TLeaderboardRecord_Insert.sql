/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TLeaderboardRecord_Insert
						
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

DESCRIPTION : This stored procedure will insert 1 row in the table 'TLeaderboardRecord' 

----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TLeaderboardRecord_Insert]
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

DECLARE @ShouldReturnValues AS BIT = 0


--Check all columns with defined default values to see if we need to return the generated values
IF (@Key IS NULL OR
@TStamp IS NULL OR
@DateCreated IS NULL OR
@CreatedBy IS NULL OR
@Source IS NULL OR
@PossiblePoints IS NULL)
	SET @ShouldReturnValues = 1


--Set default values for all defaulted columns in the table except for newsquentialid()
--since t-sql does not support this in stored procedures
SET @TStamp = ISNULL(@TStamp, (getdate()));
SET @DateCreated = ISNULL(@DateCreated, (getdate()));
SET @CreatedBy = ISNULL(@CreatedBy, (suser_sname()));
SET @Source = ISNULL(@Source, (app_name()));
SET @PossiblePoints = ISNULL(@PossiblePoints, ((0)));

--Insert default value if the primary key column is using a default value of newsequentialid().
--Otherwise, we should just check @ShouldReturnValues = 1
IF (@Key IS NULL)
	INSERT INTO [dbo].[TLeaderboardRecord]( [Key],[TOfficialTournamentToGameTypeKey],[TTraditionalEntryKey],[TFantasyEntryKey],[TRandomPickEntryKey],[TIdentityUserId],[EntryName],[TournamentName],[Username],[Points],[Position],[DateLastUpdated],[TStamp],[DateCreated],[CreatedBy],[LastUpdatedBy],[Source],[PossiblePoints] )
	OUTPUT inserted.*
	VALUES ( DEFAULT,@TOfficialTournamentToGameTypeKey,@TTraditionalEntryKey,@TFantasyEntryKey,@TRandomPickEntryKey,@TIdentityUserId,@EntryName,@TournamentName,@Username,@Points,@Position,@DateLastUpdated,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@PossiblePoints )
ELSE IF (@ShouldReturnValues = 1)
	INSERT INTO [dbo].[TLeaderboardRecord]( [Key],[TOfficialTournamentToGameTypeKey],[TTraditionalEntryKey],[TFantasyEntryKey],[TRandomPickEntryKey],[TIdentityUserId],[EntryName],[TournamentName],[Username],[Points],[Position],[DateLastUpdated],[TStamp],[DateCreated],[CreatedBy],[LastUpdatedBy],[Source],[PossiblePoints] )
	OUTPUT inserted.*
	VALUES ( @Key,@TOfficialTournamentToGameTypeKey,@TTraditionalEntryKey,@TFantasyEntryKey,@TRandomPickEntryKey,@TIdentityUserId,@EntryName,@TournamentName,@Username,@Points,@Position,@DateLastUpdated,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@PossiblePoints )
ELSE
	INSERT INTO [dbo].[TLeaderboardRecord]( [Key],[TOfficialTournamentToGameTypeKey],[TTraditionalEntryKey],[TFantasyEntryKey],[TRandomPickEntryKey],[TIdentityUserId],[EntryName],[TournamentName],[Username],[Points],[Position],[DateLastUpdated],[TStamp],[DateCreated],[CreatedBy],[LastUpdatedBy],[Source],[PossiblePoints] )
	VALUES ( @Key,@TOfficialTournamentToGameTypeKey,@TTraditionalEntryKey,@TFantasyEntryKey,@TRandomPickEntryKey,@TIdentityUserId,@EntryName,@TournamentName,@Username,@Points,@Position,@DateLastUpdated,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@PossiblePoints )


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR