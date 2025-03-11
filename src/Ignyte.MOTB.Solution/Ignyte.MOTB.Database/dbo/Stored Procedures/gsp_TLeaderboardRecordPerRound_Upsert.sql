/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TLeaderboardRecordPerRound_Upsert
						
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

DESCRIPTION : This stored procedure will insert/Update 1 row in the table 'TLeaderboardRecordPerRound' 

----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TLeaderboardRecordPerRound_Upsert]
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

--Check Primary Key First for Speed
IF (@Key IS NULL)
	EXEC gsp_TLeaderboardRecordPerRound_Insert @Key,@TLeaderboardRecordKey,@Round,@Points,@Position,@PossiblePoints,@DateLastUpdated,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@dlgErrorCode
--Check if record exists for update, if not insert.
ELSE IF EXISTS(SELECT 1 FROM [dbo].TLeaderboardRecordPerRound WHERE [Key] = @Key)
	EXEC gsp_TLeaderboardRecordPerRound_Update @Key,@TLeaderboardRecordKey,@Round,@Points,@Position,@PossiblePoints,@DateLastUpdated,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@dlgErrorCode
ELSE
	EXEC gsp_TLeaderboardRecordPerRound_Insert @Key,@TLeaderboardRecordKey,@Round,@Points,@Position,@PossiblePoints,@DateLastUpdated,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@dlgErrorCode


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR