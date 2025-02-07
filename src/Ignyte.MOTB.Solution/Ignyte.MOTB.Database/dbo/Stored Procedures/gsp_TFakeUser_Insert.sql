/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TFakeUser_Insert
						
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

DESCRIPTION : This stored procedure will insert 1 row in the table 'TFakeUser' 

----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TFakeUser_Insert]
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
	INSERT INTO [dbo].[TFakeUser]( [Key],[FirstName],[LastName],[Username],[Email],[StreetAddress1],[StreetAddress2],[City],[ZipPostalCode],[TStamp],[DateCreated],[CreatedBy],[LastUpdatedBy],[Source] )
	OUTPUT inserted.*
	VALUES ( DEFAULT,@FirstName,@LastName,@Username,@Email,@StreetAddress1,@StreetAddress2,@City,@ZipPostalCode,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source )
ELSE IF (@ShouldReturnValues = 1)
	INSERT INTO [dbo].[TFakeUser]( [Key],[FirstName],[LastName],[Username],[Email],[StreetAddress1],[StreetAddress2],[City],[ZipPostalCode],[TStamp],[DateCreated],[CreatedBy],[LastUpdatedBy],[Source] )
	OUTPUT inserted.*
	VALUES ( @Key,@FirstName,@LastName,@Username,@Email,@StreetAddress1,@StreetAddress2,@City,@ZipPostalCode,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source )
ELSE
	INSERT INTO [dbo].[TFakeUser]( [Key],[FirstName],[LastName],[Username],[Email],[StreetAddress1],[StreetAddress2],[City],[ZipPostalCode],[TStamp],[DateCreated],[CreatedBy],[LastUpdatedBy],[Source] )
	VALUES ( @Key,@FirstName,@LastName,@Username,@Email,@StreetAddress1,@StreetAddress2,@City,@ZipPostalCode,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source )


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR