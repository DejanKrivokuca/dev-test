/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TMessageBoardItem_Update
						
AUTHOR	:	Ignyte Software Inc © 2011 (DLG 5.0.0.8)
DATE	:	8/12/2024 2:32:15 PM

INPUTS	: 
		@Key uniqueidentifier  
		@TMessageBoardKey uniqueidentifier  
		@TIdentityUserId uniqueidentifier  
		@Message nvarchar(1000)  
		@DateTimeSent datetime  
		@TStamp datetime  
		@DateCreated datetime  
		@CreatedBy varchar (50)  
		@LastUpdatedBy varchar (50) = null  
		@Source varchar (50)  

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will update 1 row in the table 'TMessageBoardItem' 

----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TMessageBoardItem_Update]
@Key uniqueidentifier , 
@TMessageBoardKey uniqueidentifier , 
@TIdentityUserId uniqueidentifier , 
@Message nvarchar(1000) , 
@DateTimeSent datetime , 
@TStamp datetime , 
@DateCreated datetime , 
@CreatedBy varchar (50) , 
@LastUpdatedBy varchar (50) = null , 
@Source varchar (50) , 
@dlgErrorCode int OUTPUT

AS

SET NOCOUNT ON

-- UPDATE a row in the table
UPDATE [dbo].[TMessageBoardItem]
SET
	[Key] = @Key ,
	[TMessageBoardKey] = @TMessageBoardKey ,
	[TIdentityUserId] = @TIdentityUserId ,
	[Message] = @Message ,
	[DateTimeSent] = @DateTimeSent ,
	[TStamp] = @TStamp ,
	[DateCreated] = @DateCreated ,
	[CreatedBy] = @CreatedBy ,
	[LastUpdatedBy] = @LastUpdatedBy ,
	[Source] = @Source
WHERE
[Key] = @Key


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR