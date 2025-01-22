/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TGroupUserInvite_Insert
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.14.3)
DATE	:	2025-01-22 12:39:15

INPUTS	: 
		@Key uniqueidentifier  
		@Email varchar (256)  
		@TIdentityUserId uniqueidentifier = null  
		@TGroupKey uniqueidentifier  
		@InvitationDate datetime  
		@IsAccepted bit  
		@DateAccepted datetime = null  
		@TotalNumber int  
		@TStamp datetime  
		@DateCreated datetime  
		@CreatedBy varchar (50)  
		@LastUpdatedBy varchar (50) = null  
		@Source varchar (50)  

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will insert 1 row in the table 'TGroupUserInvite' 

----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TGroupUserInvite_Insert]
@Key uniqueidentifier , 
@Email varchar (256) , 
@TIdentityUserId uniqueidentifier = null , 
@TGroupKey uniqueidentifier , 
@InvitationDate datetime , 
@IsAccepted bit , 
@DateAccepted datetime = null , 
@TotalNumber int , 
@TStamp datetime , 
@DateCreated datetime , 
@CreatedBy varchar (50) , 
@LastUpdatedBy varchar (50) = null , 
@Source varchar (50) , 
@dlgErrorCode int OUTPUT

AS

SET NOCOUNT ON

DECLARE @ShouldReturnValues AS BIT = 0


--Check all columns with defined default values to see if we need to return the generated values
IF (@Key IS NULL OR
@InvitationDate IS NULL OR
@IsAccepted IS NULL OR
@TotalNumber IS NULL OR
@TStamp IS NULL OR
@DateCreated IS NULL OR
@CreatedBy IS NULL OR
@Source IS NULL)
	SET @ShouldReturnValues = 1


--Set default values for all defaulted columns in the table except for newsquentialid()
--since t-sql does not support this in stored procedures
SET @InvitationDate = ISNULL(@InvitationDate, (getdate()));
SET @IsAccepted = ISNULL(@IsAccepted, ((0)));
SET @TotalNumber = ISNULL(@TotalNumber, ((1)));
SET @TStamp = ISNULL(@TStamp, (getdate()));
SET @DateCreated = ISNULL(@DateCreated, (getdate()));
SET @CreatedBy = ISNULL(@CreatedBy, (suser_sname()));
SET @Source = ISNULL(@Source, (app_name()));

--Insert default value if the primary key column is using a default value of newsequentialid().
--Otherwise, we should just check @ShouldReturnValues = 1
IF (@Key IS NULL)
	INSERT INTO [dbo].[TGroupUserInvite]( [Key],[Email],[TIdentityUserId],[TGroupKey],[InvitationDate],[IsAccepted],[DateAccepted],[TotalNumber],[TStamp],[DateCreated],[CreatedBy],[LastUpdatedBy],[Source] )
	OUTPUT inserted.*
	VALUES ( DEFAULT,@Email,@TIdentityUserId,@TGroupKey,@InvitationDate,@IsAccepted,@DateAccepted,@TotalNumber,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source )
ELSE IF (@ShouldReturnValues = 1)
	INSERT INTO [dbo].[TGroupUserInvite]( [Key],[Email],[TIdentityUserId],[TGroupKey],[InvitationDate],[IsAccepted],[DateAccepted],[TotalNumber],[TStamp],[DateCreated],[CreatedBy],[LastUpdatedBy],[Source] )
	OUTPUT inserted.*
	VALUES ( @Key,@Email,@TIdentityUserId,@TGroupKey,@InvitationDate,@IsAccepted,@DateAccepted,@TotalNumber,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source )
ELSE
	INSERT INTO [dbo].[TGroupUserInvite]( [Key],[Email],[TIdentityUserId],[TGroupKey],[InvitationDate],[IsAccepted],[DateAccepted],[TotalNumber],[TStamp],[DateCreated],[CreatedBy],[LastUpdatedBy],[Source] )
	VALUES ( @Key,@Email,@TIdentityUserId,@TGroupKey,@InvitationDate,@IsAccepted,@DateAccepted,@TotalNumber,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source )


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR