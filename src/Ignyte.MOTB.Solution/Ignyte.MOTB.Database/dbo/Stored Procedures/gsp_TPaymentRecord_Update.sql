/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TPaymentRecord_Update
						
AUTHOR	:	Ignyte Software Inc © 2011 (DLG 5.0.0.8)
DATE	:	8/12/2024 2:32:17 PM

INPUTS	: 
		@Key uniqueidentifier  
		@TIdentityUserId uniqueidentifier  
		@TGroupKey uniqueidentifier  
		@TStripePlanKey uniqueidentifier  
		@StripeId nvarchar(500)  
		@StripeStatus nvarchar(150)  
		@WasSuccess bit  
		@DateTimePurchased datetime  
		@TStamp datetime  
		@DateCreated datetime  
		@CreatedBy varchar (50)  
		@LastUpdatedBy varchar (50) = null  
		@Source varchar (50)  

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will update 1 row in the table 'TPaymentRecord' 

----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TPaymentRecord_Update]
@Key uniqueidentifier , 
@TIdentityUserId uniqueidentifier , 
@TGroupKey uniqueidentifier , 
@TStripePlanKey uniqueidentifier , 
@StripeId nvarchar(500) , 
@StripeStatus nvarchar(150) , 
@WasSuccess bit , 
@DateTimePurchased datetime , 
@TStamp datetime , 
@DateCreated datetime , 
@CreatedBy varchar (50) , 
@LastUpdatedBy varchar (50) = null , 
@Source varchar (50) , 
@dlgErrorCode int OUTPUT

AS

SET NOCOUNT ON

-- UPDATE a row in the table
UPDATE [dbo].[TPaymentRecord]
SET
	[Key] = @Key ,
	[TIdentityUserId] = @TIdentityUserId ,
	[TGroupKey] = @TGroupKey ,
	[TStripePlanKey] = @TStripePlanKey ,
	[StripeId] = @StripeId ,
	[StripeStatus] = @StripeStatus ,
	[WasSuccess] = @WasSuccess ,
	[DateTimePurchased] = @DateTimePurchased ,
	[TStamp] = @TStamp ,
	[DateCreated] = @DateCreated ,
	[CreatedBy] = @CreatedBy ,
	[LastUpdatedBy] = @LastUpdatedBy ,
	[Source] = @Source
WHERE
[Key] = @Key


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR