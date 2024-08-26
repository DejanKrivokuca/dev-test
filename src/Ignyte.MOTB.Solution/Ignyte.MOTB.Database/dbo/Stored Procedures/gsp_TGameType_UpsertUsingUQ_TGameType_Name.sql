/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TGameType_UpsertUsingUQ_TGameType_Name
						
AUTHOR	:	Ignyte Software Inc © 2011 (DLG 5.0.0.8)
DATE	:	8/12/2024 2:32:15 PM

INPUTS	: 
		@Key uniqueidentifier  
		@Name nvarchar(50)  
		@IsPlayableOfficially bit  
		@IsPlayableByGroup bit  
		@TStamp datetime  
		@DateCreated datetime  
		@CreatedBy varchar (50)  
		@LastUpdatedBy varchar (50) = null  
		@Source varchar (50)  

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will insert/Update 1 row in the table 'TGameType' 

----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TGameType_UpsertUsingUQ_TGameType_Name]
@Key uniqueidentifier , 
@Name nvarchar(50) , 
@IsPlayableOfficially bit , 
@IsPlayableByGroup bit , 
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
	EXEC gsp_TGameType_Insert @Key,@Name,@IsPlayableOfficially,@IsPlayableByGroup,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@dlgErrorCode
--Check if record exists for update, if not insert.
ELSE IF EXISTS(SELECT 1 FROM [dbo].TGameType WHERE [Name] = @Name)
	EXEC gsp_TGameType_Update @Key,@Name,@IsPlayableOfficially,@IsPlayableByGroup,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@dlgErrorCode
ELSE
	EXEC gsp_TGameType_Insert @Key,@Name,@IsPlayableOfficially,@IsPlayableByGroup,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@dlgErrorCode


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR