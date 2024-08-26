/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TCountry_SelectByUQ_TCountry_Code
						
AUTHOR	:	Ignyte Software Inc © 2011 (DLG 5.0.0.8)
DATE	:	8/12/2024 2:32:22 PM

INPUTS	: 
		@Code varchar (3) 

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select row(s) from the table 'TCountry'
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TCountry_SelectByUQ_TCountry_Code]
@Code varchar (3) ,
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON

-- SELECT a row from the table
SELECT	[Key],[Code],[Name],[PhoneCode],[TStamp],[DateCreated],[CreatedBy],[LastUpdatedBy],[Source]
FROM	[dbo].[TCountry]
WHERE
	[Code] = @Code

-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR