/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TTournamentToTeam_Update
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.14.3)
DATE	:	2/24/2026 6:49:47 PM

INPUTS	: 
		@Key uniqueidentifier  
		@TTournamentKey uniqueidentifier  
		@TTeamKey uniqueidentifier  
		@TConferenceKey uniqueidentifier = null  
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
@TConferenceKey uniqueidentifier = null , 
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


--Set default values for all defaulted columns in the table except for newsquentialid()
--since t-sql does not support this in stored procedures
SET @TStamp = ISNULL(@TStamp, (getdate()));
SET @DateCreated = ISNULL(@DateCreated, (getdate()));
SET @CreatedBy = ISNULL(@CreatedBy, (suser_sname()));
SET @Source = ISNULL(@Source, (app_name()));
-- UPDATE a row in the table
UPDATE [dbo].[TTournamentToTeam]
SET
	[Key] = @Key ,
	[TTournamentKey] = @TTournamentKey ,
	[TTeamKey] = @TTeamKey ,
	[TConferenceKey] = @TConferenceKey ,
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