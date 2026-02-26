/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TBanner_Update
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.14.3)
DATE	:	2/25/2026 5:17:41 PM

INPUTS	: 
		@Key uniqueidentifier  
		@Title nvarchar(100)  
		@Description nvarchar(500)  
		@ImageUrl nvarchar(100) = null  
		@ButtonText nvarchar(100) = null  
		@ButtonUrl nvarchar(100) = null  
		@IsActive bit  
		@ViewOrderIndex int  
		@TStamp datetime  
		@DateCreated datetime  
		@CreatedBy varchar (50)  
		@LastUpdatedBy varchar (50) = null  
		@Source varchar (50)  
		@CSSClass varchar (100) = null  

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will update 1 row in the table 'TBanner' 

----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TBanner_Update]
@Key uniqueidentifier , 
@Title nvarchar(100) , 
@Description nvarchar(500) , 
@ImageUrl nvarchar(100) = null , 
@ButtonText nvarchar(100) = null , 
@ButtonUrl nvarchar(100) = null , 
@IsActive bit , 
@ViewOrderIndex int , 
@TStamp datetime , 
@DateCreated datetime , 
@CreatedBy varchar (50) , 
@LastUpdatedBy varchar (50) = null , 
@Source varchar (50) , 
@CSSClass varchar (100) = null , 
@dlgErrorCode int OUTPUT

AS

SET NOCOUNT ON


--Set default values for all defaulted columns in the table except for newsquentialid()
--since t-sql does not support this in stored procedures
SET @IsActive = ISNULL(@IsActive, ((1)));
SET @ViewOrderIndex = ISNULL(@ViewOrderIndex, ((1)));
SET @TStamp = ISNULL(@TStamp, (getdate()));
SET @DateCreated = ISNULL(@DateCreated, (getdate()));
SET @CreatedBy = ISNULL(@CreatedBy, (suser_sname()));
SET @Source = ISNULL(@Source, (app_name()));
-- UPDATE a row in the table
UPDATE [dbo].[TBanner]
SET
	[Key] = @Key ,
	[Title] = @Title ,
	[Description] = @Description ,
	[ImageUrl] = @ImageUrl ,
	[ButtonText] = @ButtonText ,
	[ButtonUrl] = @ButtonUrl ,
	[IsActive] = @IsActive ,
	[ViewOrderIndex] = @ViewOrderIndex ,
	[TStamp] = @TStamp ,
	[DateCreated] = @DateCreated ,
	[CreatedBy] = @CreatedBy ,
	[LastUpdatedBy] = @LastUpdatedBy ,
	[Source] = @Source ,
	[CSSClass] = @CSSClass
WHERE
[Key] = @Key


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR