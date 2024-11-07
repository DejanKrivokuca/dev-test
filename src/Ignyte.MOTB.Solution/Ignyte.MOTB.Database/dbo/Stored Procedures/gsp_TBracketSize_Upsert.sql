/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TBracketSize_Upsert
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.10.3)
DATE	:	2024-10-23 09:55:20

INPUTS	: 
		@Key uniqueidentifier  
		@Size int  
		@TStamp datetime  
		@DateCreated datetime  
		@CreatedBy varchar (50)  
		@LastUpdatedBy varchar (50) = null  
		@Source varchar (50)  

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will insert/Update 1 row in the table 'TBracketSize' 

----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TBracketSize_Upsert]
@Key uniqueidentifier , 
@Size int , 
@TStamp datetime , 
@DateCreated datetime , 
@CreatedBy varchar (50) , 
@LastUpdatedBy varchar (50) = null , 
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

--Check Primary Key First for Speed
IF (@Key IS NULL)
	EXEC gsp_TBracketSize_Insert @Key,@Size,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@dlgErrorCode
--Check if record exists for update, if not insert.
ELSE IF EXISTS(SELECT 1 FROM [dbo].TBracketSize WHERE [Key] = @Key)
	EXEC gsp_TBracketSize_Update @Key,@Size,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@dlgErrorCode
ELSE
	EXEC gsp_TBracketSize_Insert @Key,@Size,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@dlgErrorCode


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR