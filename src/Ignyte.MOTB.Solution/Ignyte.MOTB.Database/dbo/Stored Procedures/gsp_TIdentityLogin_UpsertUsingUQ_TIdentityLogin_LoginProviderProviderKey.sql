/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TIdentityLogin_UpsertUsingUQ_TIdentityLogin_LoginProviderProviderKey
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.14.3)
DATE	:	2025-02-20 13:35:26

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

DESCRIPTION : This stored procedure will insert/Update 1 row in the table 'TIdentityLogin' 

----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TIdentityLogin_UpsertUsingUQ_TIdentityLogin_LoginProviderProviderKey]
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


--Set default values for all defaulted columns in the table except for newsquentialid()
--since t-sql does not support this in stored procedures
SET @Source = ISNULL(@Source, (app_name()));
SET @TStamp = ISNULL(@TStamp, (getdate()));
SET @DateCreated = ISNULL(@DateCreated, (getdate()));
SET @CreatedBy = ISNULL(@CreatedBy, (suser_sname()));

--Check Primary Key First for Speed
IF (@Id IS NULL)
	EXEC gsp_TIdentityLogin_Insert @Id,@UserId,@LoginProvider,@ProviderKey,@Name,@LastUpdatedBy,@Source,@TStamp,@DateCreated,@CreatedBy,@dlgErrorCode
--Check if record exists for update, if not insert.
ELSE IF EXISTS(SELECT 1 FROM [dbo].TIdentityLogin WHERE [LoginProvider] = @LoginProvider
 AND [ProviderKey] = @ProviderKey)
	EXEC gsp_TIdentityLogin_Update @Id,@UserId,@LoginProvider,@ProviderKey,@Name,@LastUpdatedBy,@Source,@TStamp,@DateCreated,@CreatedBy,@dlgErrorCode
ELSE
	EXEC gsp_TIdentityLogin_Insert @Id,@UserId,@LoginProvider,@ProviderKey,@Name,@LastUpdatedBy,@Source,@TStamp,@DateCreated,@CreatedBy,@dlgErrorCode


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR