/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TGame_UpsertUsingUQ_TGame_RoundNumberGameNumber
						
AUTHOR	:	Ignyte Software Inc © 2011 (DLG 5.0.0.8)
DATE	:	8/12/2024 2:32:24 PM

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
		@TStamp datetime  
		@DateCreated datetime  
		@CreatedBy varchar (50)  
		@LastUpdatedBy varchar (50) = null  
		@Source varchar (50)  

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
	EXEC gsp_TGame_Insert @Key,@TBracketKey,@Team1TTeamKey,@Team1PreviousTGameKey,@Team2TTeamKey,@Team2PreviousTGameKey,@WinnerTTeamKey,@Team1Score,@Team2Score,@DateTimeStart,@RoundNumber,@GameNumber,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@dlgErrorCode
--Check if record exists for update, if not insert.
ELSE IF EXISTS(SELECT 1 FROM [dbo].TGame WHERE [GameNumber] = @GameNumber
 AND [RoundNumber] = @RoundNumber)
	EXEC gsp_TGame_Update @Key,@TBracketKey,@Team1TTeamKey,@Team1PreviousTGameKey,@Team2TTeamKey,@Team2PreviousTGameKey,@WinnerTTeamKey,@Team1Score,@Team2Score,@DateTimeStart,@RoundNumber,@GameNumber,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@dlgErrorCode
ELSE
	EXEC gsp_TGame_Insert @Key,@TBracketKey,@Team1TTeamKey,@Team1PreviousTGameKey,@Team2TTeamKey,@Team2PreviousTGameKey,@WinnerTTeamKey,@Team1Score,@Team2Score,@DateTimeStart,@RoundNumber,@GameNumber,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@dlgErrorCode


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR