/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TCountry_UpsertUsingUQ_TCountry_Code
						
AUTHOR	:	Ignyte Software Inc © 2011 (DLG 5.0.0.8)
DATE	:	8/12/2024 2:32:22 PM

INPUTS	: 
		@Key uniqueidentifier  
		@Code varchar (3)  
		@Name nvarchar(100)  
		@PhoneCode varchar (3)  
		@TStamp datetime  
		@DateCreated datetime  
		@CreatedBy varchar (50)  
		@LastUpdatedBy varchar (50) = null  
		@Source varchar (50)  

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will insert/Update 1 row in the table 'TCountry' 

----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TCountry_UpsertUsingUQ_TCountry_Code]
@Key uniqueidentifier , 
@Code varchar (3) , 
@Name nvarchar(100) , 
@PhoneCode varchar (3) , 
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
	EXEC gsp_TCountry_Insert @Key,@Code,@Name,@PhoneCode,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@dlgErrorCode
--Check if record exists for update, if not insert.
ELSE IF EXISTS(SELECT 1 FROM [dbo].TCountry WHERE [Code] = @Code)
	EXEC gsp_TCountry_Update @Key,@Code,@Name,@PhoneCode,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@dlgErrorCode
ELSE
	EXEC gsp_TCountry_Insert @Key,@Code,@Name,@PhoneCode,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@dlgErrorCode


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR