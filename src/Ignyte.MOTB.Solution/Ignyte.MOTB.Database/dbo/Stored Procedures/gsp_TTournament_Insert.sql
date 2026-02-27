/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TTournament_Insert
						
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

DESCRIPTION : This stored procedure will insert 1 row in the table 'TTournament' 

----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TTournament_Insert]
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

DECLARE @ShouldReturnValues AS BIT = 0


--Check all columns with defined default values to see if we need to return the generated values
IF (@Key IS NULL OR
@MaxEntriesPerPlayer IS NULL OR
@IsPublished IS NULL OR
@TStamp IS NULL OR
@DateCreated IS NULL OR
@CreatedBy IS NULL OR
@Source IS NULL)
	SET @ShouldReturnValues = 1


--Set default values for all defaulted columns in the table except for newsquentialid()
--since t-sql does not support this in stored procedures
SET @MaxEntriesPerPlayer = ISNULL(@MaxEntriesPerPlayer, ((1)));
SET @IsPublished = ISNULL(@IsPublished, ((0)));
SET @TStamp = ISNULL(@TStamp, (getdate()));
SET @DateCreated = ISNULL(@DateCreated, (getdate()));
SET @CreatedBy = ISNULL(@CreatedBy, (suser_sname()));
SET @Source = ISNULL(@Source, (app_name()));

--Insert default value if the primary key column is using a default value of newsequentialid().
--Otherwise, we should just check @ShouldReturnValues = 1
IF (@Key IS NULL)
	INSERT INTO [dbo].[TTournament]( [Key],[TSportKey],[MasterTBracketKey],[TBracketSizeKey],[Name],[Year],[DateTimeStart],[MaxEntriesPerPlayer],[IsPublished],[TStamp],[DateCreated],[CreatedBy],[LastUpdatedBy],[Source],[DateTimeEnd],[EntryStartDateTime],[EntryEndDateTime] )
	OUTPUT inserted.*
	VALUES ( DEFAULT,@TSportKey,@MasterTBracketKey,@TBracketSizeKey,@Name,@Year,@DateTimeStart,@MaxEntriesPerPlayer,@IsPublished,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@DateTimeEnd,@EntryStartDateTime,@EntryEndDateTime )
ELSE IF (@ShouldReturnValues = 1)
	INSERT INTO [dbo].[TTournament]( [Key],[TSportKey],[MasterTBracketKey],[TBracketSizeKey],[Name],[Year],[DateTimeStart],[MaxEntriesPerPlayer],[IsPublished],[TStamp],[DateCreated],[CreatedBy],[LastUpdatedBy],[Source],[DateTimeEnd],[EntryStartDateTime],[EntryEndDateTime] )
	OUTPUT inserted.*
	VALUES ( @Key,@TSportKey,@MasterTBracketKey,@TBracketSizeKey,@Name,@Year,@DateTimeStart,@MaxEntriesPerPlayer,@IsPublished,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@DateTimeEnd,@EntryStartDateTime,@EntryEndDateTime )
ELSE
	INSERT INTO [dbo].[TTournament]( [Key],[TSportKey],[MasterTBracketKey],[TBracketSizeKey],[Name],[Year],[DateTimeStart],[MaxEntriesPerPlayer],[IsPublished],[TStamp],[DateCreated],[CreatedBy],[LastUpdatedBy],[Source],[DateTimeEnd],[EntryStartDateTime],[EntryEndDateTime] )
	VALUES ( @Key,@TSportKey,@MasterTBracketKey,@TBracketSizeKey,@Name,@Year,@DateTimeStart,@MaxEntriesPerPlayer,@IsPublished,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@DateTimeEnd,@EntryStartDateTime,@EntryEndDateTime )


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR