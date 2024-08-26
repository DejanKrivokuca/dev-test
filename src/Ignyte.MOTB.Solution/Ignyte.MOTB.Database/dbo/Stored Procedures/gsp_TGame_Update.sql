/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TGame_Update
						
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

DESCRIPTION : This stored procedure will update 1 row in the table 'TGame' 

----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TGame_Update]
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

-- UPDATE a row in the table
UPDATE [dbo].[TGame]
SET
	[Key] = @Key ,
	[TBracketKey] = @TBracketKey ,
	[Team1TTeamKey] = @Team1TTeamKey ,
	[Team1PreviousTGameKey] = @Team1PreviousTGameKey ,
	[Team2TTeamKey] = @Team2TTeamKey ,
	[Team2PreviousTGameKey] = @Team2PreviousTGameKey ,
	[WinnerTTeamKey] = @WinnerTTeamKey ,
	[Team1Score] = @Team1Score ,
	[Team2Score] = @Team2Score ,
	[DateTimeStart] = @DateTimeStart ,
	[RoundNumber] = @RoundNumber ,
	[GameNumber] = @GameNumber ,
	[TStamp] = @TStamp ,
	[DateCreated] = @DateCreated ,
	[CreatedBy] = @CreatedBy ,
	[LastUpdatedBy] = @LastUpdatedBy ,
	[Source] = @Source
WHERE
[Key] = @Key


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR