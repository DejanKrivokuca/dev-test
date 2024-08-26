/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TIdentityUserClaim_DeleteByUQ_TIdentityUserClaim_UserIdClaimTypeClaimValue
						
AUTHOR	:	Ignyte Software Inc © 2011 (DLG 5.0.0.8)
DATE	:	8/12/2024 2:32:20 PM

INPUTS	: 
		@ClaimType varchar (256) 
		@ClaimValue varchar (256) 
		@UserId uniqueidentifier 

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select row(s) from the table 'TIdentityUserClaim'
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TIdentityUserClaim_DeleteByUQ_TIdentityUserClaim_UserIdClaimTypeClaimValue]
@ClaimType varchar (256) ,
@ClaimValue varchar (256) ,
@UserId uniqueidentifier ,
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON

-- DELETE a row from the table
DELETE	
FROM	[dbo].[TIdentityUserClaim]
WHERE
	[ClaimType] = @ClaimType
 AND [ClaimValue] = @ClaimValue
 AND [UserId] = @UserId

-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR