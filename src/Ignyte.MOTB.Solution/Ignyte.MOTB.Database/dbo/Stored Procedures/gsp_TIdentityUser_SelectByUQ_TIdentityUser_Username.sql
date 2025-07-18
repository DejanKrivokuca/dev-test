/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TIdentityUser_SelectByUQ_TIdentityUser_Username
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.14.3)
DATE	:	2025-07-08 15:42:20

INPUTS	: 
		@Username varchar (256) 

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select row(s) from the table 'TIdentityUser'
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TIdentityUser_SelectByUQ_TIdentityUser_Username]
@Username varchar (256) ,
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON

-- SELECT a row from the table
SELECT	[Id],[TStateProvinceKey],[TCountryKey],[Username],[Email],[EmailConfirmed],[TermsAccepted],[FirstName],[LastName],[PasswordHash],[SecurityStamp],[PhoneNumber],[PhoneNumberConfirmed],[TwoFactorEnabled],[LockoutEnd],[LockoutEnabled],[AccessFailedCount],[StreetAddress1],[StreetAddress2],[City],[ZipPostalCode],[FakeUser],[DateLastAccessed],[DateJoined],[TStamp],[DateCreated],[CreatedBy],[LastUpdatedBy],[Source]
FROM	[dbo].[TIdentityUser]
WHERE
	[Username] = @Username

-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR