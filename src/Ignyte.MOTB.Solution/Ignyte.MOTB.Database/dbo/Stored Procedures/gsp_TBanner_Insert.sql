/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TBanner_Insert
						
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

DESCRIPTION : This stored procedure will insert 1 row in the table 'TBanner' 

----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TBanner_Insert]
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

DECLARE @ShouldReturnValues AS BIT = 0


--Check all columns with defined default values to see if we need to return the generated values
IF (@Key IS NULL OR
@IsActive IS NULL OR
@ViewOrderIndex IS NULL OR
@TStamp IS NULL OR
@DateCreated IS NULL OR
@CreatedBy IS NULL OR
@Source IS NULL)
	SET @ShouldReturnValues = 1


--Set default values for all defaulted columns in the table except for newsquentialid()
--since t-sql does not support this in stored procedures
SET @IsActive = ISNULL(@IsActive, ((1)));
SET @ViewOrderIndex = ISNULL(@ViewOrderIndex, ((1)));
SET @TStamp = ISNULL(@TStamp, (getdate()));
SET @DateCreated = ISNULL(@DateCreated, (getdate()));
SET @CreatedBy = ISNULL(@CreatedBy, (suser_sname()));
SET @Source = ISNULL(@Source, (app_name()));

--Insert default value if the primary key column is using a default value of newsequentialid().
--Otherwise, we should just check @ShouldReturnValues = 1
IF (@Key IS NULL)
	INSERT INTO [dbo].[TBanner]( [Key],[Title],[Description],[ImageUrl],[ButtonText],[ButtonUrl],[IsActive],[ViewOrderIndex],[TStamp],[DateCreated],[CreatedBy],[LastUpdatedBy],[Source],[CSSClass] )
	OUTPUT inserted.*
	VALUES ( DEFAULT,@Title,@Description,@ImageUrl,@ButtonText,@ButtonUrl,@IsActive,@ViewOrderIndex,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@CSSClass )
ELSE IF (@ShouldReturnValues = 1)
	INSERT INTO [dbo].[TBanner]( [Key],[Title],[Description],[ImageUrl],[ButtonText],[ButtonUrl],[IsActive],[ViewOrderIndex],[TStamp],[DateCreated],[CreatedBy],[LastUpdatedBy],[Source],[CSSClass] )
	OUTPUT inserted.*
	VALUES ( @Key,@Title,@Description,@ImageUrl,@ButtonText,@ButtonUrl,@IsActive,@ViewOrderIndex,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@CSSClass )
ELSE
	INSERT INTO [dbo].[TBanner]( [Key],[Title],[Description],[ImageUrl],[ButtonText],[ButtonUrl],[IsActive],[ViewOrderIndex],[TStamp],[DateCreated],[CreatedBy],[LastUpdatedBy],[Source],[CSSClass] )
	VALUES ( @Key,@Title,@Description,@ImageUrl,@ButtonText,@ButtonUrl,@IsActive,@ViewOrderIndex,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@CSSClass )


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR