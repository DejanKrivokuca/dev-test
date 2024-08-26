/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TLeaderboard_SelectByField
						
AUTHOR	:	Ignyte Software Inc © 2011 (DLG 4.0.8.0)
DATE	:	2/12/2024 10:19:04 AM

INPUTS	: 
		@Field varchar(100)
		@Value varchar(1000)
		@Value2 varchar(1000)
		@Operation varchar(10)

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will select row(s) from the table 'TLeaderboard' 
----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TLeaderboard_SelectByField]
@Field varchar(100),
@Value varchar(1000),
@Value2 varchar(1000)='',
@Operation varchar(10),
@dlgErrorCode int OUTPUT
AS

SET NOCOUNT ON
SET @Value = REPLACE(@Value,'''','''''')
SET @Value2 = REPLACE(@Value2,'''','''''')
-- SELECT row(s) from the table
DECLARE @Query nvarchar(2000)
DECLARE @ParamDefinition nvarchar(500)

SET @Query = N'SELECT [Key],[TOfficialTournamentToGameTypeKey],[TUserKey],[Points],[Position],[DateLastUpdated],[TStamp],[DateCreated],[CreatedBy],[LastUpdatedBy],[Source]
			FROM [dbo].[TLeaderboard] WHERE [' + REPLACE(@Field, ']', ']]') + ']'

if @Value2 is not null and @Value2 <> ''
begin
SET @Query = @Query + N' BETWEEN @Value AND @Value2'
	SET @ParamDefinition = N'@Value nvarchar(2000), @Value2 nvarchar(2000)'
	EXEC sp_executesql @Query, @ParamDefinition, @Value, @Value2
end
else
begin
SET @Query = @Query + @Operation + N' @Value'
	SET @ParamDefinition = N'@Value nvarchar(2000)'
	EXEC sp_executesql @Query, @ParamDefinition, @Value
end


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR