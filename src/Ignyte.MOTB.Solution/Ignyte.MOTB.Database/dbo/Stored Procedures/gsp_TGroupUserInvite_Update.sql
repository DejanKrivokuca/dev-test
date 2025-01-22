/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TGroupUserInvite_Update
						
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

DESCRIPTION : This stored procedure will update 1 row in the table 'TGroupUserInvite' 

----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TGroupUserInvite_Update]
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


--Set default values for all defaulted columns in the table except for newsquentialid()
--since t-sql does not support this in stored procedures
SET @InvitationDate = ISNULL(@InvitationDate, (getdate()));
SET @IsAccepted = ISNULL(@IsAccepted, ((0)));
SET @TotalNumber = ISNULL(@TotalNumber, ((1)));
SET @TStamp = ISNULL(@TStamp, (getdate()));
SET @DateCreated = ISNULL(@DateCreated, (getdate()));
SET @CreatedBy = ISNULL(@CreatedBy, (suser_sname()));
SET @Source = ISNULL(@Source, (app_name()));
-- UPDATE a row in the table
UPDATE [dbo].[TGroupUserInvite]
SET
	[Key] = @Key ,
	[Email] = @Email ,
	[TIdentityUserId] = @TIdentityUserId ,
	[TGroupKey] = @TGroupKey ,
	[InvitationDate] = @InvitationDate ,
	[IsAccepted] = @IsAccepted ,
	[DateAccepted] = @DateAccepted ,
	[TotalNumber] = @TotalNumber ,
	[TStamp] = @TStamp ,
	[DateCreated] = @DateCreated ,
	[CreatedBy] = @CreatedBy ,
	[LastUpdatedBy] = @LastUpdatedBy ,
	[Source] = @Source
WHERE
[Key] = @Key


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR