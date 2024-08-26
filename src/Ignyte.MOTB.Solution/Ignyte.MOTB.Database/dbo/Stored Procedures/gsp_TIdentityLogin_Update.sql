/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TIdentityLogin_Update
						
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