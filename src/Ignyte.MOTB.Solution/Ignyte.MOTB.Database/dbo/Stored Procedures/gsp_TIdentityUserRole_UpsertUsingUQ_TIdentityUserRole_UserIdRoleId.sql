/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TIdentityUserRole_UpsertUsingUQ_TIdentityUserRole_UserIdRoleId
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.14.3)
DATE	:	2025-07-08 15:42:21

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

DESCRIPTION : This stored procedure will insert/Update 1 row in the table 'TIdentityUserRole' 

----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TIdentityUserRole_UpsertUsingUQ_TIdentityUserRole_UserIdRoleId]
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


--Set default values for all defaulted columns in the table except for newsquentialid()
--since t-sql does not support this in stored procedures
SET @Source = ISNULL(@Source, (app_name()));
SET @TStamp = ISNULL(@TStamp, (getdate()));
SET @DateCreated = ISNULL(@DateCreated, (getdate()));
SET @CreatedBy = ISNULL(@CreatedBy, (suser_sname()));

--Check Primary Key First for Speed
IF (@Id IS NULL)
	EXEC gsp_TIdentityUserRole_Insert @Id,@UserId,@RoleId,@Source,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@dlgErrorCode
--Check if record exists for update, if not insert.
ELSE IF EXISTS(SELECT 1 FROM [dbo].TIdentityUserRole WHERE [RoleId] = @RoleId
 AND [UserId] = @UserId)
	EXEC gsp_TIdentityUserRole_Update @Id,@UserId,@RoleId,@Source,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@dlgErrorCode
ELSE
	EXEC gsp_TIdentityUserRole_Insert @Id,@UserId,@RoleId,@Source,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@dlgErrorCode


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR