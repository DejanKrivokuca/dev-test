/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TIdentityRoleClaim_UpsertUsingUQ_TIdentityRoleClaim_RoleIdClaimTypeClaimValue
						
AUTHOR	:	Ignyte Software Inc © 2011 (DLG 5.0.0.8)
DATE	:	8/12/2024 2:32:19 PM

INPUTS	: 
		@Id uniqueidentifier  
		@RoleId uniqueidentifier  
		@ClaimType varchar (256)  
		@ClaimValue varchar (256)  
		@TStamp datetime  
		@DateCreated datetime  
		@CreatedBy varchar (50)  
		@LastUpdatedBy varchar (50) = null  
		@Source varchar (50)  

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will insert/Update 1 row in the table 'TIdentityRoleClaim' 

----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TIdentityRoleClaim_UpsertUsingUQ_TIdentityRoleClaim_RoleIdClaimTypeClaimValue]
@Id uniqueidentifier , 
@RoleId uniqueidentifier , 
@ClaimType varchar (256) , 
@ClaimValue varchar (256) , 
@TStamp datetime , 
@DateCreated datetime , 
@CreatedBy varchar (50) , 
@LastUpdatedBy varchar (50) = null , 
@Source varchar (50) , 
@dlgErrorCode int OUTPUT

AS

SET NOCOUNT ON


--Check Primary Key First for Speed
IF (@Id IS NULL)
	EXEC gsp_TIdentityRoleClaim_Insert @Id,@RoleId,@ClaimType,@ClaimValue,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@dlgErrorCode
--Check if record exists for update, if not insert.
ELSE IF EXISTS(SELECT 1 FROM [dbo].TIdentityRoleClaim WHERE [ClaimType] = @ClaimType
 AND [ClaimValue] = @ClaimValue
 AND [RoleId] = @RoleId)
	EXEC gsp_TIdentityRoleClaim_Update @Id,@RoleId,@ClaimType,@ClaimValue,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@dlgErrorCode
ELSE
	EXEC gsp_TIdentityRoleClaim_Insert @Id,@RoleId,@ClaimType,@ClaimValue,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@dlgErrorCode


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR