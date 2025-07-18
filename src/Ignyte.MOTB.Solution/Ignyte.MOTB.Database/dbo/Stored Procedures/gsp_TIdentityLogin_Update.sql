/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TIdentityLogin_Update
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.14.3)
DATE	:	2025-07-08 15:42:21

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

DESCRIPTION : This stored procedure will update 1 row in the table 'TIdentityLogin' 

----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TIdentityLogin_Update]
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
-- UPDATE a row in the table
UPDATE [dbo].[TIdentityLogin]
SET
	[Id] = @Id ,
	[UserId] = @UserId ,
	[LoginProvider] = @LoginProvider ,
	[ProviderKey] = @ProviderKey ,
	[Name] = @Name ,
	[LastUpdatedBy] = @LastUpdatedBy ,
	[Source] = @Source ,
	[TStamp] = @TStamp ,
	[DateCreated] = @DateCreated ,
	[CreatedBy] = @CreatedBy
WHERE
[Id] = @Id


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR