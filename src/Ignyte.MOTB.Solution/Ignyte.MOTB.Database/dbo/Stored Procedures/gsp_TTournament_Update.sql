/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TTournament_Update
						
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

DESCRIPTION : This stored procedure will update 1 row in the table 'TTournament' 

----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TTournament_Update]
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
-- UPDATE a row in the table
UPDATE [dbo].[TTournament]
SET
	[Key] = @Key ,
	[TSportKey] = @TSportKey ,
	[MasterTBracketKey] = @MasterTBracketKey ,
	[TBracketSizeKey] = @TBracketSizeKey ,
	[Name] = @Name ,
	[Year] = @Year ,
	[DateTimeStart] = @DateTimeStart ,
	[MaxEntriesPerPlayer] = @MaxEntriesPerPlayer ,
	[IsPublished] = @IsPublished ,
	[TStamp] = @TStamp ,
	[DateCreated] = @DateCreated ,
	[CreatedBy] = @CreatedBy ,
	[LastUpdatedBy] = @LastUpdatedBy ,
	[Source] = @Source ,
	[DateTimeEnd] = @DateTimeEnd ,
	[EntryStartDateTime] = @EntryStartDateTime ,
	[EntryEndDateTime] = @EntryEndDateTime
WHERE
[Key] = @Key


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR