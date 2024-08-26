/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TPaymentRecord_Upsert
						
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

DESCRIPTION : This stored procedure will insert/Update 1 row in the table 'TPaymentRecord' 

----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TPaymentRecord_Upsert]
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


--Check Primary Key First for Speed
IF (@Key IS NULL)
	EXEC gsp_TPaymentRecord_Insert @Key,@TIdentityUserId,@TGroupKey,@TStripePlanKey,@StripeId,@StripeStatus,@WasSuccess,@DateTimePurchased,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@dlgErrorCode
--Check if record exists for update, if not insert.
ELSE IF EXISTS(SELECT 1 FROM [dbo].TPaymentRecord WHERE [Key] = @Key)
	EXEC gsp_TPaymentRecord_Update @Key,@TIdentityUserId,@TGroupKey,@TStripePlanKey,@StripeId,@StripeStatus,@WasSuccess,@DateTimePurchased,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@dlgErrorCode
ELSE
	EXEC gsp_TPaymentRecord_Insert @Key,@TIdentityUserId,@TGroupKey,@TStripePlanKey,@StripeId,@StripeStatus,@WasSuccess,@DateTimePurchased,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@dlgErrorCode


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR