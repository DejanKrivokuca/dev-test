/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TFakeUser_Upsert
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.14.3)
DATE	:	2025-02-06 15:34:08

INPUTS	: 
		@Key uniqueidentifier  
		@FirstName nvarchar(50)  
		@LastName nvarchar(50)  
		@Username nvarchar(50)  
		@Email nvarchar(50)  
		@StreetAddress1 nvarchar(150)  
		@StreetAddress2 nvarchar(150)  
		@City nvarchar(64)  
		@ZipPostalCode nvarchar(16)  
		@TStamp datetime  
		@DateCreated datetime  
		@CreatedBy varchar (50)  
		@LastUpdatedBy varchar (50) = null  
		@Source varchar (50)  

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will insert/Update 1 row in the table 'TFakeUser' 

----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TFakeUser_Upsert]
@Key uniqueidentifier , 
@FirstName nvarchar(50) , 
@LastName nvarchar(50) , 
@Username nvarchar(50) , 
@Email nvarchar(50) , 
@StreetAddress1 nvarchar(150) , 
@StreetAddress2 nvarchar(150) , 
@City nvarchar(64) , 
@ZipPostalCode nvarchar(16) , 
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
	EXEC gsp_TFakeUser_Insert @Key,@FirstName,@LastName,@Username,@Email,@StreetAddress1,@StreetAddress2,@City,@ZipPostalCode,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@dlgErrorCode
--Check if record exists for update, if not insert.
ELSE IF EXISTS(SELECT 1 FROM [dbo].TFakeUser WHERE [Key] = @Key)
	EXEC gsp_TFakeUser_Update @Key,@FirstName,@LastName,@Username,@Email,@StreetAddress1,@StreetAddress2,@City,@ZipPostalCode,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@dlgErrorCode
ELSE
	EXEC gsp_TFakeUser_Insert @Key,@FirstName,@LastName,@Username,@Email,@StreetAddress1,@StreetAddress2,@City,@ZipPostalCode,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@dlgErrorCode


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR