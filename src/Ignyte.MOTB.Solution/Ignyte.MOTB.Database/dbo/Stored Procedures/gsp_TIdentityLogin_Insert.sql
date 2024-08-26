------------------------------------------------------------------------


/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TIdentityLogin_Insert
						
AUTHOR	:	Ignyte Software Inc © 2011 (DLG 5.0.0.8)
DATE	:	8/12/2024 2:32:19 PM

INPUTS	: 
		@Id uniqueidentifier  
		@UserId uniqueidentifier  
		@LoginProvider varchar (128)  
		@ProviderKey varchar (128)  
		@Name varchar (256)  
		@LastUpdatedBy varchar (50) = null  
		@Source varchar (50)  
		@TStamp datetime  
		@DateCreated datetime  
		@CreatedBy varchar (50)  

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will insert 1 row in the table 'TIdentityLogin' 

----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TIdentityLogin_Insert]
@Id uniqueidentifier , 
@UserId uniqueidentifier , 
@LoginProvider varchar (128) , 
@ProviderKey varchar (128) , 
@Name varchar (256) , 
@LastUpdatedBy varchar (50) = null , 
@Source varchar (50) , 
@TStamp datetime , 
@DateCreated datetime , 
@CreatedBy varchar (50) , 
@dlgErrorCode int OUTPUT

AS

SET NOCOUNT ON

DECLARE @ShouldReturnValues AS BIT = 0


--Check all columns with defined default values to see if we need to return the generated values
IF (@Id IS NULL OR
@Source IS NULL OR
@TStamp IS NULL OR
@DateCreated IS NULL OR
@CreatedBy IS NULL)
	SET @ShouldReturnValues = 1


--Set default values for all defaulted columns in the table except for newsquentialid()
--since t-sql does not support this in stored procedures
SET @Source = ISNULL(@Source, (app_name()));
SET @TStamp = ISNULL(@TStamp, (getdate()));
SET @DateCreated = ISNULL(@DateCreated, (getdate()));
SET @CreatedBy = ISNULL(@CreatedBy, (suser_sname()));

--Insert default value if the primary key column is using a default value of newsequentialid().
--Otherwise, we should just check @ShouldReturnValues = 1
IF (@Id IS NULL)
	INSERT INTO [dbo].[TIdentityLogin]( [Id],[UserId],[LoginProvider],[ProviderKey],[Name],[LastUpdatedBy],[Source],[TStamp],[DateCreated],[CreatedBy] )
	OUTPUT inserted.*
	VALUES ( DEFAULT,@UserId,@LoginProvider,@ProviderKey,@Name,@LastUpdatedBy,@Source,@TStamp,@DateCreated,@CreatedBy )
ELSE IF (@ShouldReturnValues = 1)
	INSERT INTO [dbo].[TIdentityLogin]( [Id],[UserId],[LoginProvider],[ProviderKey],[Name],[LastUpdatedBy],[Source],[TStamp],[DateCreated],[CreatedBy] )
	OUTPUT inserted.*
	VALUES ( @Id,@UserId,@LoginProvider,@ProviderKey,@Name,@LastUpdatedBy,@Source,@TStamp,@DateCreated,@CreatedBy )
ELSE
	INSERT INTO [dbo].[TIdentityLogin]( [Id],[UserId],[LoginProvider],[ProviderKey],[Name],[LastUpdatedBy],[Source],[TStamp],[DateCreated],[CreatedBy] )
	VALUES ( @Id,@UserId,@LoginProvider,@ProviderKey,@Name,@LastUpdatedBy,@Source,@TStamp,@DateCreated,@CreatedBy )


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR