/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TFakeUser_Update
						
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

DESCRIPTION : This stored procedure will update 1 row in the table 'TFakeUser' 

----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TFakeUser_Update]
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
-- UPDATE a row in the table
UPDATE [dbo].[TFakeUser]
SET
	[Key] = @Key ,
	[FirstName] = @FirstName ,
	[LastName] = @LastName ,
	[Username] = @Username ,
	[Email] = @Email ,
	[StreetAddress1] = @StreetAddress1 ,
	[StreetAddress2] = @StreetAddress2 ,
	[City] = @City ,
	[ZipPostalCode] = @ZipPostalCode ,
	[TStamp] = @TStamp ,
	[DateCreated] = @DateCreated ,
	[CreatedBy] = @CreatedBy ,
	[LastUpdatedBy] = @LastUpdatedBy ,
	[Source] = @Source
WHERE
[Key] = @Key


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR