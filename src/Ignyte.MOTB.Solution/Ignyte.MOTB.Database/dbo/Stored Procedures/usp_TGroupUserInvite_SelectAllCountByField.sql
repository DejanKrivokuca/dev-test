/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : usp_TGroupUserInvite_SelectAllCountByField
						
AUTHOR	:	Dejan Krivokuca
DATE	:	2025-01-21 11:25:00

INPUTS	: 
		@Field varchar(100)
		@Value varchar(1000)

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select all rows count from the table 'TGroupUserInvite' 
				filtered by field value 
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[usp_TGroupUserInvite_SelectAllCountByField]
@Field varchar(100),
@Value varchar(1000),
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON
SET @Value = REPLACE(@Value,'''','''''')
-- SELECT all row(s) count from the table filtered by field value
DECLARE @Query nvarchar(2000)


SET @Query = N'SELECT Count(*)
			FROM [dbo].[TGroupUserInvite] WHERE [' + REPLACE(@Field, ']', ']]') + '] LIKE @Value'

EXEC sp_executesql @Query, N'@Value nvarchar(2000)', @Value


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR
