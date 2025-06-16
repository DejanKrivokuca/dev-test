/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TRandomPickEntry_Upsert
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.14.3)
DATE	:	11/06/2025 15:36:42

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
		@TGroupToTournamentKey uniqueidentifier = null  
		@Name nvarchar(50)  
		@DateTimeUpdated datetime  

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will insert/Update 1 row in the table 'TRandomPickEntry' 

----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TRandomPickEntry_Upsert]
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
@TGroupToTournamentKey uniqueidentifier = null , 
@Name nvarchar(50) , 
@DateTimeUpdated datetime , 
@dlgErrorCode int OUTPUT

AS

SET NOCOUNT ON


--Set default values for all defaulted columns in the table except for newsquentialid()
--since t-sql does not support this in stored procedures
SET @TStamp = ISNULL(@TStamp, (getdate()));
SET @DateCreated = ISNULL(@DateCreated, (getdate()));
SET @CreatedBy = ISNULL(@CreatedBy, (suser_sname()));
SET @Source = ISNULL(@Source, (app_name()));

--Check Primary Key First for Speed
IF (@Key IS NULL)
	EXEC gsp_TRandomPickEntry_Insert @Key,@TIdentityUserId,@TOfficialTournamentToGameTypeKey,@TTeamKey,@DateTimeEntered,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@TGroupToTournamentKey,@Name,@DateTimeUpdated,@dlgErrorCode
--Check if record exists for update, if not insert.
ELSE IF EXISTS(SELECT 1 FROM [dbo].TRandomPickEntry WHERE [Key] = @Key)
	EXEC gsp_TRandomPickEntry_Update @Key,@TIdentityUserId,@TOfficialTournamentToGameTypeKey,@TTeamKey,@DateTimeEntered,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@TGroupToTournamentKey,@Name,@DateTimeUpdated,@dlgErrorCode
ELSE
	EXEC gsp_TRandomPickEntry_Insert @Key,@TIdentityUserId,@TOfficialTournamentToGameTypeKey,@TTeamKey,@DateTimeEntered,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@TGroupToTournamentKey,@Name,@DateTimeUpdated,@dlgErrorCode


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR