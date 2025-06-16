/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TRandomPickEntry_Insert
						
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

DESCRIPTION : This stored procedure will insert 1 row in the table 'TRandomPickEntry' 

----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TRandomPickEntry_Insert]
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

DECLARE @ShouldReturnValues AS BIT = 0


--Check all columns with defined default values to see if we need to return the generated values
IF (@Key IS NULL OR
@TStamp IS NULL OR
@DateCreated IS NULL OR
@CreatedBy IS NULL OR
@Source IS NULL)
	SET @ShouldReturnValues = 1


--Set default values for all defaulted columns in the table except for newsquentialid()
--since t-sql does not support this in stored procedures
SET @TStamp = ISNULL(@TStamp, (getdate()));
SET @DateCreated = ISNULL(@DateCreated, (getdate()));
SET @CreatedBy = ISNULL(@CreatedBy, (suser_sname()));
SET @Source = ISNULL(@Source, (app_name()));

--Insert default value if the primary key column is using a default value of newsequentialid().
--Otherwise, we should just check @ShouldReturnValues = 1
IF (@Key IS NULL)
	INSERT INTO [dbo].[TRandomPickEntry]( [Key],[TIdentityUserId],[TOfficialTournamentToGameTypeKey],[TTeamKey],[DateTimeEntered],[TStamp],[DateCreated],[CreatedBy],[LastUpdatedBy],[Source],[TGroupToTournamentKey],[Name],[DateTimeUpdated] )
	OUTPUT inserted.*
	VALUES ( DEFAULT,@TIdentityUserId,@TOfficialTournamentToGameTypeKey,@TTeamKey,@DateTimeEntered,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@TGroupToTournamentKey,@Name,@DateTimeUpdated )
ELSE IF (@ShouldReturnValues = 1)
	INSERT INTO [dbo].[TRandomPickEntry]( [Key],[TIdentityUserId],[TOfficialTournamentToGameTypeKey],[TTeamKey],[DateTimeEntered],[TStamp],[DateCreated],[CreatedBy],[LastUpdatedBy],[Source],[TGroupToTournamentKey],[Name],[DateTimeUpdated] )
	OUTPUT inserted.*
	VALUES ( @Key,@TIdentityUserId,@TOfficialTournamentToGameTypeKey,@TTeamKey,@DateTimeEntered,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@TGroupToTournamentKey,@Name,@DateTimeUpdated )
ELSE
	INSERT INTO [dbo].[TRandomPickEntry]( [Key],[TIdentityUserId],[TOfficialTournamentToGameTypeKey],[TTeamKey],[DateTimeEntered],[TStamp],[DateCreated],[CreatedBy],[LastUpdatedBy],[Source],[TGroupToTournamentKey],[Name],[DateTimeUpdated] )
	VALUES ( @Key,@TIdentityUserId,@TOfficialTournamentToGameTypeKey,@TTeamKey,@DateTimeEntered,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@TGroupToTournamentKey,@Name,@DateTimeUpdated )


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR