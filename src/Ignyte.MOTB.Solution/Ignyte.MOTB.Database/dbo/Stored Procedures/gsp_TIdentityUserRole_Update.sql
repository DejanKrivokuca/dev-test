/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TIdentityUserRole_Update
						
AUTHOR	:	Ignyte Software Inc © 2011 (DLG 5.0.0.8)
DATE	:	8/12/2024 2:32:20 PM

INPUTS	: 
		@Id uniqueidentifier  
		@UserId uniqueidentifier  
		@RoleId uniqueidentifier  
		@Source varchar (50)  
		@TStamp datetime  
		@DateCreated datetime  
		@CreatedBy varchar (50)  
		@LastUpdatedBy varchar (50) = null  

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will update 1 row in the table 'TIdentityUserRole' 

----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TIdentityUserRole_Update]
@Id uniqueidentifier , 
@UserId uniqueidentifier , 
@RoleId uniqueidentifier , 
@Source varchar (50) , 
@TStamp datetime , 
@DateCreated datetime , 
@CreatedBy varchar (50) , 
@LastUpdatedBy varchar (50) = null , 
@dlgErrorCode int OUTPUT

AS

SET NOCOUNT ON

-- UPDATE a row in the table
UPDATE [dbo].[TIdentityUserRole]
SET
	[Id] = @Id ,
	[UserId] = @UserId ,
	[RoleId] = @RoleId ,
	[Source] = @Source ,
	[TStamp] = @TStamp ,
	[DateCreated] = @DateCreated ,
	[CreatedBy] = @CreatedBy ,
	[LastUpdatedBy] = @LastUpdatedBy
WHERE
[Id] = @Id


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR