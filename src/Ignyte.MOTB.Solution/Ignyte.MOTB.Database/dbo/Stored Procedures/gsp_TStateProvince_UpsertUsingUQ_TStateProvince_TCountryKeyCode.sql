/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TStateProvince_UpsertUsingUQ_TStateProvince_TCountryKeyCode
						
AUTHOR	:	Ignyte Software Inc © 2011 (DLG 5.0.0.8)
DATE	:	8/12/2024 2:32:23 PM

INPUTS	: 
		@Key uniqueidentifier  
		@TCountryKey uniqueidentifier  
		@Code varchar (2)  
		@Name nvarchar(64)  
		@TStamp datetime  
		@DateCreated datetime  
		@CreatedBy varchar (50)  
		@LastUpdatedBy varchar (50) = null  
		@Source varchar (50)  

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will insert/Update 1 row in the table 'TStateProvince' 

----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TStateProvince_UpsertUsingUQ_TStateProvince_TCountryKeyCode]
@Key uniqueidentifier , 
@TCountryKey uniqueidentifier , 
@Code varchar (2) , 
@Name nvarchar(64) , 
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
	EXEC gsp_TStateProvince_Insert @Key,@TCountryKey,@Code,@Name,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@dlgErrorCode
--Check if record exists for update, if not insert.
ELSE IF EXISTS(SELECT 1 FROM [dbo].TStateProvince WHERE [Code] = @Code
 AND [TCountryKey] = @TCountryKey)
	EXEC gsp_TStateProvince_Update @Key,@TCountryKey,@Code,@Name,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@dlgErrorCode
ELSE
	EXEC gsp_TStateProvince_Insert @Key,@TCountryKey,@Code,@Name,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@dlgErrorCode


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR