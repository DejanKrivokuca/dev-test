/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TOfficialTournamentToGameType_Insert
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.14.3)
DATE	:	2/10/2026 2:05:27 PM

INPUTS	: 
		@Key uniqueidentifier  
		@TTournamentKey uniqueidentifier  
		@TGameTypeKey uniqueidentifier  
		@TMessageBoard uniqueidentifier  
		@Prizepool float  
		@FantasySalaryCup float  
		@IsPlayableOfficially bit  
		@IsPlayableByGroup bit  
		@TStamp datetime  
		@DateCreated datetime  
		@CreatedBy varchar (50)  
		@LastUpdatedBy varchar (50) = null  
		@Source varchar (50)  
		@ShowTeamRecords bit  
		@MaxSpinCount int  

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will insert 1 row in the table 'TOfficialTournamentToGameType' 

----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TOfficialTournamentToGameType_Insert]
@Key uniqueidentifier , 
@TTournamentKey uniqueidentifier , 
@TGameTypeKey uniqueidentifier , 
@TMessageBoard uniqueidentifier , 
@Prizepool float , 
@FantasySalaryCup float , 
@IsPlayableOfficially bit , 
@IsPlayableByGroup bit , 
@TStamp datetime , 
@DateCreated datetime , 
@CreatedBy varchar (50) , 
@LastUpdatedBy varchar (50) = null , 
@Source varchar (50) , 
@ShowTeamRecords bit , 
@MaxSpinCount int , 
@dlgErrorCode int OUTPUT

AS

SET NOCOUNT ON

DECLARE @ShouldReturnValues AS BIT = 0


--Check all columns with defined default values to see if we need to return the generated values
IF (@Key IS NULL OR
@Prizepool IS NULL OR
@FantasySalaryCup IS NULL OR
@TStamp IS NULL OR
@DateCreated IS NULL OR
@CreatedBy IS NULL OR
@Source IS NULL OR
@ShowTeamRecords IS NULL OR
@MaxSpinCount IS NULL)
	SET @ShouldReturnValues = 1


--Set default values for all defaulted columns in the table except for newsquentialid()
--since t-sql does not support this in stored procedures
SET @Prizepool = ISNULL(@Prizepool, ((0.0)));
SET @FantasySalaryCup = ISNULL(@FantasySalaryCup, ((0.0)));
SET @TStamp = ISNULL(@TStamp, (getdate()));
SET @DateCreated = ISNULL(@DateCreated, (getdate()));
SET @CreatedBy = ISNULL(@CreatedBy, (suser_sname()));
SET @Source = ISNULL(@Source, (app_name()));
SET @ShowTeamRecords = ISNULL(@ShowTeamRecords, ((1)));
SET @MaxSpinCount = ISNULL(@MaxSpinCount, ((1)));

--Insert default value if the primary key column is using a default value of newsequentialid().
--Otherwise, we should just check @ShouldReturnValues = 1
IF (@Key IS NULL)
	INSERT INTO [dbo].[TOfficialTournamentToGameType]( [Key],[TTournamentKey],[TGameTypeKey],[TMessageBoard],[Prizepool],[FantasySalaryCup],[IsPlayableOfficially],[IsPlayableByGroup],[TStamp],[DateCreated],[CreatedBy],[LastUpdatedBy],[Source],[ShowTeamRecords],[MaxSpinCount] )
	OUTPUT inserted.*
	VALUES ( DEFAULT,@TTournamentKey,@TGameTypeKey,@TMessageBoard,@Prizepool,@FantasySalaryCup,@IsPlayableOfficially,@IsPlayableByGroup,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@ShowTeamRecords,@MaxSpinCount )
ELSE IF (@ShouldReturnValues = 1)
	INSERT INTO [dbo].[TOfficialTournamentToGameType]( [Key],[TTournamentKey],[TGameTypeKey],[TMessageBoard],[Prizepool],[FantasySalaryCup],[IsPlayableOfficially],[IsPlayableByGroup],[TStamp],[DateCreated],[CreatedBy],[LastUpdatedBy],[Source],[ShowTeamRecords],[MaxSpinCount] )
	OUTPUT inserted.*
	VALUES ( @Key,@TTournamentKey,@TGameTypeKey,@TMessageBoard,@Prizepool,@FantasySalaryCup,@IsPlayableOfficially,@IsPlayableByGroup,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@ShowTeamRecords,@MaxSpinCount )
ELSE
	INSERT INTO [dbo].[TOfficialTournamentToGameType]( [Key],[TTournamentKey],[TGameTypeKey],[TMessageBoard],[Prizepool],[FantasySalaryCup],[IsPlayableOfficially],[IsPlayableByGroup],[TStamp],[DateCreated],[CreatedBy],[LastUpdatedBy],[Source],[ShowTeamRecords],[MaxSpinCount] )
	VALUES ( @Key,@TTournamentKey,@TGameTypeKey,@TMessageBoard,@Prizepool,@FantasySalaryCup,@IsPlayableOfficially,@IsPlayableByGroup,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@ShowTeamRecords,@MaxSpinCount )


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR