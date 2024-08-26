/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TTournamentToTeam_Update
						
AUTHOR	:	Ignyte Software Inc © 2011 (DLG 5.0.0.8)
DATE	:	8/12/2024 2:32:17 PM

INPUTS	: 
		@Key uniqueidentifier  
		@TTournamentKey uniqueidentifier  
		@TTeamKey uniqueidentifier  
		@Conference nvarchar(50)  
		@OverallRecord nvarchar(7)  
		@ConferenceRecord nvarchar(7)  
		@Seed int  
		@FantasyValue int  
		@TStamp datetime  
		@DateCreated datetime  
		@CreatedBy varchar (50)  
		@LastUpdatedBy varchar (50)  
		@Source varchar (50)  

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will update 1 row in the table 'TTournamentToTeam' 

----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TTournamentToTeam_Update]
@Key uniqueidentifier , 
@TTournamentKey uniqueidentifier , 
@TTeamKey uniqueidentifier , 
@Conference nvarchar(50) , 
@OverallRecord nvarchar(7) , 
@ConferenceRecord nvarchar(7) , 
@Seed int , 
@FantasyValue int , 
@TStamp datetime , 
@DateCreated datetime , 
@CreatedBy varchar (50) , 
@LastUpdatedBy varchar (50) , 
@Source varchar (50) , 
@dlgErrorCode int OUTPUT

AS

SET NOCOUNT ON

-- UPDATE a row in the table
UPDATE [dbo].[TTournamentToTeam]
SET
	[Key] = @Key ,
	[TTournamentKey] = @TTournamentKey ,
	[TTeamKey] = @TTeamKey ,
	[Conference] = @Conference ,
	[OverallRecord] = @OverallRecord ,
	[ConferenceRecord] = @ConferenceRecord ,
	[Seed] = @Seed ,
	[FantasyValue] = @FantasyValue ,
	[TStamp] = @TStamp ,
	[DateCreated] = @DateCreated ,
	[CreatedBy] = @CreatedBy ,
	[LastUpdatedBy] = @LastUpdatedBy ,
	[Source] = @Source
WHERE
[Key] = @Key


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR