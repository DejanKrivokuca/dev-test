/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TGame_ExistsByUQ_TGame_RoundNumberGameNumber
						
AUTHOR	:	DLG Software © 2011 (DLG 5.0.14.3)
DATE	:	30/01/2025 14:57:41

INPUTS	: 
		@GameNumber int 
		@RoundNumber int 
		@TBracketKey uniqueidentifier 

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select row(s) from the table 'TGame'
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TGame_ExistsByUQ_TGame_RoundNumberGameNumber]
@GameNumber int ,
@RoundNumber int ,
@TBracketKey uniqueidentifier ,
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON


SELECT CASE WHEN EXISTS (SELECT 1
FROM [dbo].[TGame] WITH (NOLOCK)
WHERE [GameNumber] = @GameNumber
 AND [RoundNumber] = @RoundNumber
 AND [TBracketKey] = @TBracketKey)
THEN CAST (1 AS BIT)
ELSE CAST (0 AS BIT) END

-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR