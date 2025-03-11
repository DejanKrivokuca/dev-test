/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TLeaderboardRecordPerRound_Update
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.14.3)
DATE	:	3/10/2025 9:41:37 AM

INPUTS	: 
		@Key uniqueidentifier  
		@TLeaderboardRecordKey uniqueidentifier  
		@Round int  
		@Points int  
		@Position int  
		@PossiblePoints int  
		@DateLastUpdated datetime  
		@TStamp datetime  
		@DateCreated datetime  
		@CreatedBy varchar (50)  
		@LastUpdatedBy varchar (50) = null  
		@Source varchar (50)  

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will update 1 row in the table 'TLeaderboardRecordPerRound' 

----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TLeaderboardRecordPerRound_Update]
@Key uniqueidentifier , 
@TLeaderboardRecordKey uniqueidentifier , 
@Round int , 
@Points int , 
@Position int , 
@PossiblePoints int , 
@DateLastUpdated datetime , 
@TStamp datetime , 
@DateCreated datetime , 
@CreatedBy varchar (50) , 
@LastUpdatedBy varchar (50) = null , 
@Source varchar (50) , 
@dlgErrorCode int OUTPUT

AS

SET NOCOUNT ON


--Set default values for all defaulted columns in the table except for newsquentialid()
--since t-sql does not support this in stored procedures
SET @Round = ISNULL(@Round, ((0)));
SET @Points = ISNULL(@Points, ((0)));
SET @Position = ISNULL(@Position, ((0)));
SET @PossiblePoints = ISNULL(@PossiblePoints, ((0)));
SET @TStamp = ISNULL(@TStamp, (getdate()));
SET @DateCreated = ISNULL(@DateCreated, (getdate()));
SET @CreatedBy = ISNULL(@CreatedBy, (suser_sname()));
SET @Source = ISNULL(@Source, (app_name()));
-- UPDATE a row in the table
UPDATE [dbo].[TLeaderboardRecordPerRound]
SET
	[Key] = @Key ,
	[TLeaderboardRecordKey] = @TLeaderboardRecordKey ,
	[Round] = @Round ,
	[Points] = @Points ,
	[Position] = @Position ,
	[PossiblePoints] = @PossiblePoints ,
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