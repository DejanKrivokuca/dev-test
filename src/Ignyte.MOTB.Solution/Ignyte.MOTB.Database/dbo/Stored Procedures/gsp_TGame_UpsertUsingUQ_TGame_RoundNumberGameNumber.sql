/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TGame_UpsertUsingUQ_TGame_RoundNumberGameNumber
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.14.3)
DATE	:	2/27/2026 4:36:30 PM

INPUTS	: 
		@Key uniqueidentifier  
		@TBracketKey uniqueidentifier  
		@Team1TTeamKey uniqueidentifier = null  
		@Team1PreviousTGameKey uniqueidentifier = null  
		@Team2TTeamKey uniqueidentifier = null  
		@Team2PreviousTGameKey uniqueidentifier = null  
		@WinnerTTeamKey uniqueidentifier = null  
		@Team1Score int  
		@Team2Score int  
		@DateTimeStart datetime  
		@RoundNumber int  
		@GameNumber int  
		@DataCollectorId nvarchar(50) = null  
		@TStamp datetime  
		@DateCreated datetime  
		@CreatedBy varchar (50)  
		@LastUpdatedBy varchar (50) = null  
		@Source varchar (50)  
		@DateLastUpdated datetime = null  

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will insert/Update 1 row in the table 'TGame' 

----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TGame_UpsertUsingUQ_TGame_RoundNumberGameNumber]
@Key uniqueidentifier , 
@TBracketKey uniqueidentifier , 
@Team1TTeamKey uniqueidentifier = null , 
@Team1PreviousTGameKey uniqueidentifier = null , 
@Team2TTeamKey uniqueidentifier = null , 
@Team2PreviousTGameKey uniqueidentifier = null , 
@WinnerTTeamKey uniqueidentifier = null , 
@Team1Score int , 
@Team2Score int , 
@DateTimeStart datetime , 
@RoundNumber int , 
@GameNumber int , 
@DataCollectorId nvarchar(50) = null , 
@TStamp datetime , 
@DateCreated datetime , 
@CreatedBy varchar (50) , 
@LastUpdatedBy varchar (50) = null , 
@Source varchar (50) , 
@DateLastUpdated datetime = null , 
@dlgErrorCode int OUTPUT

AS

SET NOCOUNT ON


--Set default values for all defaulted columns in the table except for newsquentialid()
--since t-sql does not support this in stored procedures
SET @Team1Score = ISNULL(@Team1Score, ((0)));
SET @Team2Score = ISNULL(@Team2Score, ((0)));
SET @TStamp = ISNULL(@TStamp, (getdate()));
SET @DateCreated = ISNULL(@DateCreated, (getdate()));
SET @CreatedBy = ISNULL(@CreatedBy, (suser_sname()));
SET @Source = ISNULL(@Source, (app_name()));
SET @DateLastUpdated = ISNULL(@DateLastUpdated, (getdate()));

--Check Primary Key First for Speed
IF (@Key IS NULL)
	EXEC gsp_TGame_Insert @Key,@TBracketKey,@Team1TTeamKey,@Team1PreviousTGameKey,@Team2TTeamKey,@Team2PreviousTGameKey,@WinnerTTeamKey,@Team1Score,@Team2Score,@DateTimeStart,@RoundNumber,@GameNumber,@DataCollectorId,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@DateLastUpdated,@dlgErrorCode
--Check if record exists for update, if not insert.
ELSE IF EXISTS(SELECT 1 FROM [dbo].TGame WHERE [GameNumber] = @GameNumber
 AND [RoundNumber] = @RoundNumber
 AND [TBracketKey] = @TBracketKey)
	EXEC gsp_TGame_Update @Key,@TBracketKey,@Team1TTeamKey,@Team1PreviousTGameKey,@Team2TTeamKey,@Team2PreviousTGameKey,@WinnerTTeamKey,@Team1Score,@Team2Score,@DateTimeStart,@RoundNumber,@GameNumber,@DataCollectorId,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@DateLastUpdated,@dlgErrorCode
ELSE
	EXEC gsp_TGame_Insert @Key,@TBracketKey,@Team1TTeamKey,@Team1PreviousTGameKey,@Team2TTeamKey,@Team2PreviousTGameKey,@WinnerTTeamKey,@Team1Score,@Team2Score,@DateTimeStart,@RoundNumber,@GameNumber,@DataCollectorId,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@DateLastUpdated,@dlgErrorCode


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR