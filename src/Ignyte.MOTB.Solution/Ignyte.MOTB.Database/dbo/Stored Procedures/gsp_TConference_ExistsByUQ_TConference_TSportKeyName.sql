/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TConference_ExistsByUQ_TConference_TSportKeyName
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.14.3)
DATE	:	2/27/2026 4:36:29 PM

INPUTS	: 
		@Name nvarchar(100) 
		@TSportKey uniqueidentifier 

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select row(s) from the table 'TConference'
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TConference_ExistsByUQ_TConference_TSportKeyName]
@Name nvarchar(100) ,
@TSportKey uniqueidentifier ,
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON


SELECT CASE WHEN EXISTS (SELECT 1
FROM [dbo].[TConference] WITH (NOLOCK)
WHERE [Name] = @Name
 AND [TSportKey] = @TSportKey)
THEN CAST (1 AS BIT)
ELSE CAST (0 AS BIT) END

-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR