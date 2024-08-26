/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TStateProvince_SelectByUQ_TStateProvince_TCountryKeyName
						
AUTHOR	:	Ignyte Software Inc © 2011 (DLG 5.0.0.8)
DATE	:	8/12/2024 2:32:23 PM

INPUTS	: 
		@Name nvarchar(64) 
		@TCountryKey uniqueidentifier 

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select row(s) from the table 'TStateProvince'
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TStateProvince_SelectByUQ_TStateProvince_TCountryKeyName]
@Name nvarchar(64) ,
@TCountryKey uniqueidentifier ,
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON

-- SELECT a row from the table
SELECT	[Key],[TCountryKey],[Code],[Name],[TStamp],[DateCreated],[CreatedBy],[LastUpdatedBy],[Source]
FROM	[dbo].[TStateProvince]
WHERE
	[Name] = @Name
 AND [TCountryKey] = @TCountryKey

-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR