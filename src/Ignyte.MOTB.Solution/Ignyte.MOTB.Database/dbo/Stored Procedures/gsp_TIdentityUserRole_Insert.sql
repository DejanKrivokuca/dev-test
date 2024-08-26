------------------------------------------------------------------------


/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TIdentityUserRole_Insert
						
AUTHOR	:	Ignyte Software Inc © 2011 (DLG 5.0.0.8)
DATE	:	8/12/2024 2:32:20 PM

INPUTS	: 
		@Id uniqueidentifier  
		@UserId uniqueidentifier  
		@RoleId uniqueidentifier  
		@Source varchar (50)  
		@TStamp datetime  
		@DateCreated datetime  
		@CreatedBy varchar (50)  
		@LastUpdatedBy varchar (50) = null  

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will insert 1 row in the table 'TIdentityUserRole' 

----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TIdentityUserRole_Insert]
@Id uniqueidentifier , 
@UserId uniqueidentifier , 
@RoleId uniqueidentifier , 
@Source varchar (50) , 
@TStamp datetime , 
@DateCreated datetime , 
@CreatedBy varchar (50) , 
@LastUpdatedBy varchar (50) = null , 
@dlgErrorCode int OUTPUT

AS

SET NOCOUNT ON

DECLARE @ShouldReturnValues AS BIT = 0


--Check all columns with defined default values to see if we need to return the generated values
IF (@Id IS NULL OR
@Source IS NULL OR
@TStamp IS NULL OR
@DateCreated IS NULL OR
@CreatedBy IS NULL)
	SET @ShouldReturnValues = 1


--Set default values for all defaulted columns in the table except for newsquentialid()
--since t-sql does not support this in stored procedures
SET @Source = ISNULL(@Source, (app_name()));
SET @TStamp = ISNULL(@TStamp, (getdate()));
SET @DateCreated = ISNULL(@DateCreated, (getdate()));
SET @CreatedBy = ISNULL(@CreatedBy, (suser_sname()));

--Insert default value if the primary key column is using a default value of newsequentialid().
--Otherwise, we should just check @ShouldReturnValues = 1
IF (@Id IS NULL)
	INSERT INTO [dbo].[TIdentityUserRole]( [Id],[UserId],[RoleId],[Source],[TStamp],[DateCreated],[CreatedBy],[LastUpdatedBy] )
	OUTPUT inserted.*
	VALUES ( DEFAULT,@UserId,@RoleId,@Source,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy )
ELSE IF (@ShouldReturnValues = 1)
	INSERT INTO [dbo].[TIdentityUserRole]( [Id],[UserId],[RoleId],[Source],[TStamp],[DateCreated],[CreatedBy],[LastUpdatedBy] )
	OUTPUT inserted.*
	VALUES ( @Id,@UserId,@RoleId,@Source,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy )
ELSE
	INSERT INTO [dbo].[TIdentityUserRole]( [Id],[UserId],[RoleId],[Source],[TStamp],[DateCreated],[CreatedBy],[LastUpdatedBy] )
	VALUES ( @Id,@UserId,@RoleId,@Source,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy )


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR