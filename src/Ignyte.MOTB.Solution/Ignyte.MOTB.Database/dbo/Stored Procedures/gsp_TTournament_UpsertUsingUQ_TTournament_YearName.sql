/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TTournament_UpsertUsingUQ_TTournament_YearName
						
AUTHOR	:	Ignyte Software Inc © 2011 (DLG 5.0.0.8)
DATE	:	8/12/2024 2:32:16 PM

INPUTS	: 
		@Key uniqueidentifier  
		@TSportKey uniqueidentifier  
		@MasterTBracketKey uniqueidentifier  
		@Name nvarchar(100)  
		@Year int  
		@DateTimeStart datetime  
		@TStamp datetime  
		@DateCreated datetime  
		@CreatedBy varchar (50)  
		@LastUpdatedBy varchar (50) = null  
		@Source varchar (50)  

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will insert/Update 1 row in the table 'TTournament' 

----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TTournament_UpsertUsingUQ_TTournament_YearName]
@Key uniqueidentifier , 
@TSportKey uniqueidentifier , 
@MasterTBracketKey uniqueidentifier , 
@Name nvarchar(100) , 
@Year int , 
@DateTimeStart datetime , 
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
	EXEC gsp_TTournament_Insert @Key,@TSportKey,@MasterTBracketKey,@Name,@Year,@DateTimeStart,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@dlgErrorCode
--Check if record exists for update, if not insert.
ELSE IF EXISTS(SELECT 1 FROM [dbo].TTournament WHERE [Name] = @Name
 AND [Year] = @Year)
	EXEC gsp_TTournament_Update @Key,@TSportKey,@MasterTBracketKey,@Name,@Year,@DateTimeStart,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@dlgErrorCode
ELSE
	EXEC gsp_TTournament_Insert @Key,@TSportKey,@MasterTBracketKey,@Name,@Year,@DateTimeStart,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@dlgErrorCode


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR