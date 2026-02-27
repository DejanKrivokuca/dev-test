/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TTournament_UpsertUsingUQ_TTournament_YearName
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.14.3)
DATE	:	2/26/2026 5:19:40 PM

INPUTS	: 
		@Key uniqueidentifier  
		@TSportKey uniqueidentifier  
		@MasterTBracketKey uniqueidentifier  
		@TBracketSizeKey uniqueidentifier  
		@Name nvarchar(100)  
		@Year int  
		@DateTimeStart datetime  
		@MaxEntriesPerPlayer int  
		@IsPublished bit  
		@TStamp datetime  
		@DateCreated datetime  
		@CreatedBy varchar (50)  
		@LastUpdatedBy varchar (50) = null  
		@Source varchar (50)  
		@DateTimeEnd datetime = null  
		@EntryStartDateTime datetime = null  
		@EntryEndDateTime datetime = null  

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will insert/Update 1 row in the table 'TTournament' 

----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TTournament_UpsertUsingUQ_TTournament_YearName]
@Key uniqueidentifier , 
@TSportKey uniqueidentifier , 
@MasterTBracketKey uniqueidentifier , 
@TBracketSizeKey uniqueidentifier , 
@Name nvarchar(100) , 
@Year int , 
@DateTimeStart datetime , 
@MaxEntriesPerPlayer int , 
@IsPublished bit , 
@TStamp datetime , 
@DateCreated datetime , 
@CreatedBy varchar (50) , 
@LastUpdatedBy varchar (50) = null , 
@Source varchar (50) , 
@DateTimeEnd datetime = null , 
@EntryStartDateTime datetime = null , 
@EntryEndDateTime datetime = null , 
@dlgErrorCode int OUTPUT

AS

SET NOCOUNT ON


--Set default values for all defaulted columns in the table except for newsquentialid()
--since t-sql does not support this in stored procedures
SET @MaxEntriesPerPlayer = ISNULL(@MaxEntriesPerPlayer, ((1)));
SET @IsPublished = ISNULL(@IsPublished, ((0)));
SET @TStamp = ISNULL(@TStamp, (getdate()));
SET @DateCreated = ISNULL(@DateCreated, (getdate()));
SET @CreatedBy = ISNULL(@CreatedBy, (suser_sname()));
SET @Source = ISNULL(@Source, (app_name()));

--Check Primary Key First for Speed
IF (@Key IS NULL)
	EXEC gsp_TTournament_Insert @Key,@TSportKey,@MasterTBracketKey,@TBracketSizeKey,@Name,@Year,@DateTimeStart,@MaxEntriesPerPlayer,@IsPublished,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@DateTimeEnd,@EntryStartDateTime,@EntryEndDateTime,@dlgErrorCode
--Check if record exists for update, if not insert.
ELSE IF EXISTS(SELECT 1 FROM [dbo].TTournament WHERE [Name] = @Name
 AND [Year] = @Year)
	EXEC gsp_TTournament_Update @Key,@TSportKey,@MasterTBracketKey,@TBracketSizeKey,@Name,@Year,@DateTimeStart,@MaxEntriesPerPlayer,@IsPublished,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@DateTimeEnd,@EntryStartDateTime,@EntryEndDateTime,@dlgErrorCode
ELSE
	EXEC gsp_TTournament_Insert @Key,@TSportKey,@MasterTBracketKey,@TBracketSizeKey,@Name,@Year,@DateTimeStart,@MaxEntriesPerPlayer,@IsPublished,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@DateTimeEnd,@EntryStartDateTime,@EntryEndDateTime,@dlgErrorCode


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR