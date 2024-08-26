/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TFantasyEntry_Upsert
						
AUTHOR	:	Ignyte Software Inc © 2011 (DLG 5.0.0.8)
DATE	:	8/12/2024 2:32:19 PM

INPUTS	: 
		@Key uniqueidentifier  
		@TIdentityUserId uniqueidentifier  
		@TOfficialTournamentToGameTypeKey uniqueidentifier = null  
		@TGroupToTournamentKey uniqueidentifier = null  
		@Name nvarchar(50)  
		@DateTimeEntered datetime  
		@DateTimeUpdated datetime  
		@TStamp datetime  
		@DateCreated datetime  
		@CreatedBy varchar (50)  
		@LastUpdatedBy varchar (50) = null  
		@Source varchar (50)  

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will insert/Update 1 row in the table 'TFantasyEntry' 

----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TFantasyEntry_Upsert]
@Key uniqueidentifier , 
@TIdentityUserId uniqueidentifier , 
@TOfficialTournamentToGameTypeKey uniqueidentifier = null , 
@TGroupToTournamentKey uniqueidentifier = null , 
@Name nvarchar(50) , 
@DateTimeEntered datetime , 
@DateTimeUpdated datetime , 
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
	EXEC gsp_TFantasyEntry_Insert @Key,@TIdentityUserId,@TOfficialTournamentToGameTypeKey,@TGroupToTournamentKey,@Name,@DateTimeEntered,@DateTimeUpdated,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@dlgErrorCode
--Check if record exists for update, if not insert.
ELSE IF EXISTS(SELECT 1 FROM [dbo].TFantasyEntry WHERE [Key] = @Key)
	EXEC gsp_TFantasyEntry_Update @Key,@TIdentityUserId,@TOfficialTournamentToGameTypeKey,@TGroupToTournamentKey,@Name,@DateTimeEntered,@DateTimeUpdated,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@dlgErrorCode
ELSE
	EXEC gsp_TFantasyEntry_Insert @Key,@TIdentityUserId,@TOfficialTournamentToGameTypeKey,@TGroupToTournamentKey,@Name,@DateTimeEntered,@DateTimeUpdated,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@dlgErrorCode


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR