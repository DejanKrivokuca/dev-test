/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TLeaderboardRecord_SelectAllCount
						
AUTHOR	:	Ignyte.Software © 2011 (DLG 5.0.14.3)
DATE	:	1/13/2025 5:03:49 PM

INPUTS	: 
		

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select all rows count from the table 'TLeaderboardRecord' 
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TLeaderboardRecord_SelectAllCount]
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON

-- SELECT all row(s) count from the table
SELECT Count(*)
FROM [dbo].[TLeaderboardRecord]


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR