

/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TGameType_Update
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.12.0)
DATE	:	16/12/2024 17:24:45

INPUTS	: 
		@Key uniqueidentifier  
		@Name nvarchar(50)  
		@IsPlayableOfficially bit  
		@IsPlayableByGroup bit  
		@TStamp datetime  
		@DateCreated datetime  
		@CreatedBy varchar (50)  
		@LastUpdatedBy varchar (50) = null  
		@Source varchar (50)  

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will update 1 row in the table 'TGameType' 

----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TGameType_Update]
@Key uniqueidentifier , 
@Name nvarchar(50) , 
@IsPlayableOfficially bit , 
@IsPlayableByGroup bit , 
@TStamp datetime , 
@DateCreated datetime , 
@CreatedBy varchar (50) , 
@LastUpdatedBy varchar (50) = null , 
@Source varchar (50) , 
@dlgErrorCode int OUTPUT

AS

SET NOCOUNT ON


--Set default values for all defaulted columns in the table except for newsquentialid()
--since t-sql does not support this in stored procedures
SET @TStamp = ISNULL(@TStamp, (getdate()));
SET @DateCreated = ISNULL(@DateCreated, (getdate()));
SET @CreatedBy = ISNULL(@CreatedBy, (suser_sname()));
SET @Source = ISNULL(@Source, (app_name()));
-- UPDATE a row in the table
UPDATE [dbo].[TGameType]
SET
	[Key] = @Key ,
	[Name] = @Name ,
	[IsPlayableOfficially] = @IsPlayableOfficially ,
	[IsPlayableByGroup] = @IsPlayableByGroup ,
	[TStamp] = @TStamp ,
	[DateCreated] = @DateCreated ,
	[CreatedBy] = @CreatedBy ,
	[LastUpdatedBy] = @LastUpdatedBy ,
	[Source] = @Source
WHERE
[Key] = @Key


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR