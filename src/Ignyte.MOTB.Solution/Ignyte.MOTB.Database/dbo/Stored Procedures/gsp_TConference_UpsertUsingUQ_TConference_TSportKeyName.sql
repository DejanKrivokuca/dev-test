/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TConference_UpsertUsingUQ_TConference_TSportKeyName
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.14.3)
DATE	:	2/27/2026 4:36:29 PM

INPUTS	: 
		@Key uniqueidentifier  
		@TSportKey uniqueidentifier  
		@Name nvarchar(100)  
		@Abbreviation nvarchar(20)  
		@Category nvarchar(20)  
		@DataCollectorId nvarchar(50) = null  
		@TStamp datetime  
		@DateCreated datetime  
		@CreatedBy varchar (50)  
		@LastUpdatedBy varchar (50) = null  
		@Source varchar (50)  

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will insert/Update 1 row in the table 'TConference' 

----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TConference_UpsertUsingUQ_TConference_TSportKeyName]
@Key uniqueidentifier , 
@TSportKey uniqueidentifier , 
@Name nvarchar(100) , 
@Abbreviation nvarchar(20) , 
@Category nvarchar(20) , 
@DataCollectorId nvarchar(50) = null , 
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

--Check Primary Key First for Speed
IF (@Key IS NULL)
	EXEC gsp_TConference_Insert @Key,@TSportKey,@Name,@Abbreviation,@Category,@DataCollectorId,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@dlgErrorCode
--Check if record exists for update, if not insert.
ELSE IF EXISTS(SELECT 1 FROM [dbo].TConference WHERE [Name] = @Name
 AND [TSportKey] = @TSportKey)
	EXEC gsp_TConference_Update @Key,@TSportKey,@Name,@Abbreviation,@Category,@DataCollectorId,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@dlgErrorCode
ELSE
	EXEC gsp_TConference_Insert @Key,@TSportKey,@Name,@Abbreviation,@Category,@DataCollectorId,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@dlgErrorCode


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR