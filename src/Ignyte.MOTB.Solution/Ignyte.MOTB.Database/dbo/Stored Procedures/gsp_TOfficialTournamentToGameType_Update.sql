/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TOfficialTournamentToGameType_Update
						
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

DESCRIPTION : This stored procedure will update 1 row in the table 'TOfficialTournamentToGameType' 

----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TOfficialTournamentToGameType_Update]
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
-- UPDATE a row in the table
UPDATE [dbo].[TOfficialTournamentToGameType]
SET
	[Key] = @Key ,
	[TTournamentKey] = @TTournamentKey ,
	[TGameTypeKey] = @TGameTypeKey ,
	[TMessageBoard] = @TMessageBoard ,
	[Prizepool] = @Prizepool ,
	[FantasySalaryCup] = @FantasySalaryCup ,
	[IsPlayableOfficially] = @IsPlayableOfficially ,
	[IsPlayableByGroup] = @IsPlayableByGroup ,
	[TStamp] = @TStamp ,
	[DateCreated] = @DateCreated ,
	[CreatedBy] = @CreatedBy ,
	[LastUpdatedBy] = @LastUpdatedBy ,
	[Source] = @Source ,
	[ShowTeamRecords] = @ShowTeamRecords ,
	[MaxSpinCount] = @MaxSpinCount
WHERE
[Key] = @Key


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR