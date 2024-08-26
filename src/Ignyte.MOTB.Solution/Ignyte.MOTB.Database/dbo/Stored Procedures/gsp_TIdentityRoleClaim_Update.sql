/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TIdentityRoleClaim_Update
						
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

DESCRIPTION : This stored procedure will update 1 row in the table 'TIdentityRoleClaim' 

----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TIdentityRoleClaim_Update]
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

-- UPDATE a row in the table
UPDATE [dbo].[TIdentityRoleClaim]
SET
	[Id] = @Id ,
	[RoleId] = @RoleId ,
	[ClaimType] = @ClaimType ,
	[ClaimValue] = @ClaimValue ,
	[TStamp] = @TStamp ,
	[DateCreated] = @DateCreated ,
	[CreatedBy] = @CreatedBy ,
	[LastUpdatedBy] = @LastUpdatedBy ,
	[Source] = @Source
WHERE
[Id] = @Id


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR