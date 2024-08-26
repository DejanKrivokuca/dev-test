/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TRandomPickEntry_Update
						
AUTHOR	:	Ignyte Software Inc © 2011 (DLG 5.0.0.8)
DATE	:	8/12/2024 2:32:22 PM

INPUTS	: 
		@Key uniqueidentifier  
		@TIdentityUserId uniqueidentifier  
		@TOfficialTournamentToGameTypeKey uniqueidentifier  
		@TTeamKey uniqueidentifier  
		@DateTimeEntered datetime  
		@TStamp datetime  
		@DateCreated datetime  
		@CreatedBy varchar (50)  
		@LastUpdatedBy varchar (50) = null  
		@Source varchar (50)  

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will update 1 row in the table 'TRandomPickEntry' 

----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TRandomPickEntry_Update]
@Key uniqueidentifier , 
@TIdentityUserId uniqueidentifier , 
@TOfficialTournamentToGameTypeKey uniqueidentifier , 
@TTeamKey uniqueidentifier , 
@DateTimeEntered datetime , 
@TStamp datetime , 
@DateCreated datetime , 
@CreatedBy varchar (50) , 
@LastUpdatedBy varchar (50) = null , 
@Source varchar (50) , 
@dlgErrorCode int OUTPUT

AS

SET NOCOUNT ON

-- UPDATE a row in the table
UPDATE [dbo].[TRandomPickEntry]
SET
	[Key] = @Key ,
	[TIdentityUserId] = @TIdentityUserId ,
	[TOfficialTournamentToGameTypeKey] = @TOfficialTournamentToGameTypeKey ,
	[TTeamKey] = @TTeamKey ,
	[DateTimeEntered] = @DateTimeEntered ,
	[TStamp] = @TStamp ,
	[DateCreated] = @DateCreated ,
	[CreatedBy] = @CreatedBy ,
	[LastUpdatedBy] = @LastUpdatedBy ,
	[Source] = @Source
WHERE
[Key] = @Key


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR