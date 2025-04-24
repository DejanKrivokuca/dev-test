/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TPaymentRecord_SelectAllByForeignKeyTIdentityUserId
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.14.3)
DATE	:	2025-04-24 12:40:38

INPUTS	: 
		@Id uniqueidentifier 
		

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select a row from the table 'TPaymentRecord' 
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TPaymentRecord_SelectAllByForeignKeyTIdentityUserId]
@Id uniqueidentifier ,
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON

-- SELECT a row from the table
SELECT *
FROM [dbo].[TPaymentRecord]
WHERE [TIdentityUserId] = @Id


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR