/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TGame_DeleteByUQ_TGame_RoundNumberGameNumber
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.14.3)
DATE	:	2/27/2026 4:36:30 PM

INPUTS	: 
		@GameNumber int 
		@RoundNumber int 
		@TBracketKey uniqueidentifier 

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select row(s) from the table 'TGame'
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TGame_DeleteByUQ_TGame_RoundNumberGameNumber]
@GameNumber int ,
@RoundNumber int ,
@TBracketKey uniqueidentifier ,
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON

-- DELETE a row from the table
DELETE	
FROM	[dbo].[TGame]
WHERE
	[GameNumber] = @GameNumber
 AND [RoundNumber] = @RoundNumber
 AND [TBracketKey] = @TBracketKey

-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR