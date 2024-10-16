/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TSetting_Insert
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.0.9)
DATE	:	2024-09-25 19:56:04

INPUTS	: 
		@Key uniqueidentifier  
		@Name nvarchar(50)  
		@Value nvarchar(50)  
		@Description nvarchar(100) = null  
		@TStamp datetime  
		@DateCreated datetime  
		@CreatedBy varchar (50)  
		@LastUpdatedBy varchar (50) = null  
		@Source varchar (50)  

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will insert 1 row in the table 'TSetting' 

----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TSetting_Insert]
@Key uniqueidentifier , 
@Name nvarchar(50) , 
@Value nvarchar(50) , 
@Description nvarchar(100) = null , 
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
	INSERT INTO [dbo].[TSetting]( [Key],[Name],[Value],[Description],[TStamp],[DateCreated],[CreatedBy],[LastUpdatedBy],[Source] )
	OUTPUT inserted.*
	VALUES ( DEFAULT,@Name,@Value,@Description,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source )
ELSE IF (@ShouldReturnValues = 1)
	INSERT INTO [dbo].[TSetting]( [Key],[Name],[Value],[Description],[TStamp],[DateCreated],[CreatedBy],[LastUpdatedBy],[Source] )
	OUTPUT inserted.*
	VALUES ( @Key,@Name,@Value,@Description,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source )
ELSE
	INSERT INTO [dbo].[TSetting]( [Key],[Name],[Value],[Description],[TStamp],[DateCreated],[CreatedBy],[LastUpdatedBy],[Source] )
	VALUES ( @Key,@Name,@Value,@Description,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source )


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR