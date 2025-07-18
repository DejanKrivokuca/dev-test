/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TIdentityUserClaim_UpsertUsingUQ_TIdentityUserClaim_UserIdClaimTypeClaimValue
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.14.3)
DATE	:	2025-07-08 15:42:21

INPUTS	: 
		@Id uniqueidentifier  
		@UserId uniqueidentifier  
		@ClaimType varchar (256)  
		@ClaimValue varchar (256)  
		@LastUpdatedBy varchar (50) = null  
		@Source varchar (50)  
		@TStamp datetime  
		@DateCreated datetime  
		@CreatedBy varchar (50)  

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will insert/Update 1 row in the table 'TIdentityUserClaim' 

----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TIdentityUserClaim_UpsertUsingUQ_TIdentityUserClaim_UserIdClaimTypeClaimValue]
@Id uniqueidentifier , 
@UserId uniqueidentifier , 
@ClaimType varchar (256) , 
@ClaimValue varchar (256) , 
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
	EXEC gsp_TIdentityUserClaim_Insert @Id,@UserId,@ClaimType,@ClaimValue,@LastUpdatedBy,@Source,@TStamp,@DateCreated,@CreatedBy,@dlgErrorCode
--Check if record exists for update, if not insert.
ELSE IF EXISTS(SELECT 1 FROM [dbo].TIdentityUserClaim WHERE [ClaimType] = @ClaimType
 AND [ClaimValue] = @ClaimValue
 AND [UserId] = @UserId)
	EXEC gsp_TIdentityUserClaim_Update @Id,@UserId,@ClaimType,@ClaimValue,@LastUpdatedBy,@Source,@TStamp,@DateCreated,@CreatedBy,@dlgErrorCode
ELSE
	EXEC gsp_TIdentityUserClaim_Insert @Id,@UserId,@ClaimType,@ClaimValue,@LastUpdatedBy,@Source,@TStamp,@DateCreated,@CreatedBy,@dlgErrorCode


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR