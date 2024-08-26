/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TIdentityUserClaim_Update
						
AUTHOR	:	Ignyte Software Inc © 2011 (DLG 5.0.0.8)
DATE	:	8/12/2024 2:32:20 PM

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

DESCRIPTION : This stored procedure will update 1 row in the table 'TIdentityUserClaim' 

----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TIdentityUserClaim_Update]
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

-- UPDATE a row in the table
UPDATE [dbo].[TIdentityUserClaim]
SET
	[Id] = @Id ,
	[UserId] = @UserId ,
	[ClaimType] = @ClaimType ,
	[ClaimValue] = @ClaimValue ,
	[LastUpdatedBy] = @LastUpdatedBy ,
	[Source] = @Source ,
	[TStamp] = @TStamp ,
	[DateCreated] = @DateCreated ,
	[CreatedBy] = @CreatedBy
WHERE
[Id] = @Id


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR