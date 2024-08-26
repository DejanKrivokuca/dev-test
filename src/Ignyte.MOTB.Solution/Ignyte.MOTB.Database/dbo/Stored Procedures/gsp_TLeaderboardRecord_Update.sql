/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TLeaderboardRecord_Update
						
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

DESCRIPTION : This stored procedure will update 1 row in the table 'TLeaderboardRecord' 

----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TLeaderboardRecord_Update]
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

-- UPDATE a row in the table
UPDATE [dbo].[TLeaderboardRecord]
SET
	[Key] = @Key ,
	[TOfficialTournamentToGameTypeKey] = @TOfficialTournamentToGameTypeKey ,
	[TTraditionalEntryKey] = @TTraditionalEntryKey ,
	[TFantasyEntryKey] = @TFantasyEntryKey ,
	[TIdentityUserId] = @TIdentityUserId ,
	[EntryName] = @EntryName ,
	[TournamentName] = @TournamentName ,
	[Username] = @Username ,
	[Points] = @Points ,
	[Position] = @Position ,
	[DateLastUpdated] = @DateLastUpdated ,
	[TStamp] = @TStamp ,
	[DateCreated] = @DateCreated ,
	[CreatedBy] = @CreatedBy ,
	[LastUpdatedBy] = @LastUpdatedBy ,
	[Source] = @Source
WHERE
[Key] = @Key


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR