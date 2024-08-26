/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TStateProvince_ExistsByUQ_TStateProvince_TCountryKeyCode
						
AUTHOR	:	Ignyte Software Inc © 2011 (DLG 5.0.0.8)
DATE	:	8/12/2024 2:32:23 PM

INPUTS	: 
		@Code varchar (2) 
		@TCountryKey uniqueidentifier 

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select row(s) from the table 'TStateProvince'
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TStateProvince_ExistsByUQ_TStateProvince_TCountryKeyCode]
@Code varchar (2) ,
@TCountryKey uniqueidentifier ,
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON


SELECT CASE WHEN EXISTS (SELECT 1
FROM [dbo].[TStateProvince] WITH (NOLOCK)
WHERE [Code] = @Code
 AND [TCountryKey] = @TCountryKey)
THEN CAST (1 AS BIT)
ELSE CAST (0 AS BIT) END

-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR