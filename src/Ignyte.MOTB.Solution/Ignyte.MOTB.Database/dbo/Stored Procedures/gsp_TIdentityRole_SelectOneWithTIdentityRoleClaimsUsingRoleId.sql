/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TIdentityRole_SelectOneWithTIdentityRoleClaimsUsingRoleId
						
AUTHOR	:	Ignyte Software Inc © 2011 (DLG 5.0.0.8)
DATE	:	8/12/2024 2:32:19 PM

INPUTS	: 
		@Id uniqueidentifier 

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select a row from the table 'TIdentityRole' and also the respective child records from 'TIdentityRoleClaims'
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TIdentityRole_SelectOneWithTIdentityRoleClaimsUsingRoleId]
@Id uniqueidentifier ,
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON

-- SELECT a row from the main table
											
EXEC gsp_TIdentityRole_SelectByPrimaryKey @Id = @Id ,@dlgErrorCode=@dlgErrorCode
EXEC gsp_TIdentityRoleClaim_SelectAllByForeignKeyRoleId  @Id = @Id, @dlgErrorCode=@dlgErrorCode

-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR