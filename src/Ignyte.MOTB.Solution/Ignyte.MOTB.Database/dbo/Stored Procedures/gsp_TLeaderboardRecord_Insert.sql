------------------------------------------------------------------------


/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TLeaderboardRecord_Insert
						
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

DESCRIPTION : This stored procedure will insert 1 row in the table 'TLeaderboardRecord' 

----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TLeaderboardRecord_Insert]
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

DECLARE @ShouldReturnValues AS BIT = 0


--Check all columns with defined default values to see if we need to return the generated values
IF (@Key IS NULL OR
@TStamp IS NULL OR
@DateCreated IS NULL OR
@CreatedBy IS NULL OR
@Source IS NULL)
	SET @ShouldReturnValues = 1


--Set default values for all defaulted columns in the table except for newsquentialid()
--since t-sql does not support this in stored procedures
SET @TStamp = ISNULL(@TStamp, (getdate()));
SET @DateCreated = ISNULL(@DateCreated, (getdate()));
SET @CreatedBy = ISNULL(@CreatedBy, (suser_sname()));
SET @Source = ISNULL(@Source, (app_name()));

--Insert default value if the primary key column is using a default value of newsequentialid().
--Otherwise, we should just check @ShouldReturnValues = 1
IF (@Key IS NULL)
	INSERT INTO [dbo].[TLeaderboardRecord]( [Key],[TOfficialTournamentToGameTypeKey],[TTraditionalEntryKey],[TFantasyEntryKey],[TIdentityUserId],[EntryName],[TournamentName],[Username],[Points],[Position],[DateLastUpdated],[TStamp],[DateCreated],[CreatedBy],[LastUpdatedBy],[Source] )
	OUTPUT inserted.*
	VALUES ( DEFAULT,@TOfficialTournamentToGameTypeKey,@TTraditionalEntryKey,@TFantasyEntryKey,@TIdentityUserId,@EntryName,@TournamentName,@Username,@Points,@Position,@DateLastUpdated,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source )
ELSE IF (@ShouldReturnValues = 1)
	INSERT INTO [dbo].[TLeaderboardRecord]( [Key],[TOfficialTournamentToGameTypeKey],[TTraditionalEntryKey],[TFantasyEntryKey],[TIdentityUserId],[EntryName],[TournamentName],[Username],[Points],[Position],[DateLastUpdated],[TStamp],[DateCreated],[CreatedBy],[LastUpdatedBy],[Source] )
	OUTPUT inserted.*
	VALUES ( @Key,@TOfficialTournamentToGameTypeKey,@TTraditionalEntryKey,@TFantasyEntryKey,@TIdentityUserId,@EntryName,@TournamentName,@Username,@Points,@Position,@DateLastUpdated,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source )
ELSE
	INSERT INTO [dbo].[TLeaderboardRecord]( [Key],[TOfficialTournamentToGameTypeKey],[TTraditionalEntryKey],[TFantasyEntryKey],[TIdentityUserId],[EntryName],[TournamentName],[Username],[Points],[Position],[DateLastUpdated],[TStamp],[DateCreated],[CreatedBy],[LastUpdatedBy],[Source] )
	VALUES ( @Key,@TOfficialTournamentToGameTypeKey,@TTraditionalEntryKey,@TFantasyEntryKey,@TIdentityUserId,@EntryName,@TournamentName,@Username,@Points,@Position,@DateLastUpdated,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source )


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR