/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TPaymentRecord_Upsert
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.14.3)
DATE	:	2025-12-16 21:18:57

INPUTS	: 
		@Key uniqueidentifier  
		@TIdentityUserId uniqueidentifier  
		@TGroupKey uniqueidentifier  
		@TTournamentKey uniqueidentifier = null  
		@TGroupToTournamentKey uniqueidentifier = null  
		@TStripePlanKey uniqueidentifier  
		@PaymentType varchar (20)  
		@StripeId nvarchar(500)  
		@StripeStatus nvarchar(150)  
		@StripeAmount float  
		@WasSuccess bit  
		@DateTimePurchased datetime  
		@SubscriptionValidTo datetime = null  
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
@TTournamentKey uniqueidentifier = null , 
@TGroupToTournamentKey uniqueidentifier = null , 
@TStripePlanKey uniqueidentifier , 
@PaymentType varchar (20) , 
@StripeId nvarchar(500) , 
@StripeStatus nvarchar(150) , 
@StripeAmount float , 
@WasSuccess bit , 
@DateTimePurchased datetime , 
@SubscriptionValidTo datetime = null , 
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
SET @PaymentType = ISNULL(@PaymentType, ('Subscription'));
SET @StripeAmount = ISNULL(@StripeAmount, ((0)));
SET @DateTimePurchased = ISNULL(@DateTimePurchased, (getdate()));
SET @TStamp = ISNULL(@TStamp, (getdate()));
SET @DateCreated = ISNULL(@DateCreated, (getdate()));
SET @CreatedBy = ISNULL(@CreatedBy, (suser_sname()));
SET @Source = ISNULL(@Source, (app_name()));

--Check Primary Key First for Speed
IF (@Key IS NULL)
	EXEC gsp_TPaymentRecord_Insert @Key,@TIdentityUserId,@TGroupKey,@TTournamentKey,@TGroupToTournamentKey,@TStripePlanKey,@PaymentType,@StripeId,@StripeStatus,@StripeAmount,@WasSuccess,@DateTimePurchased,@SubscriptionValidTo,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@dlgErrorCode
--Check if record exists for update, if not insert.
ELSE IF EXISTS(SELECT 1 FROM [dbo].TPaymentRecord WHERE [Key] = @Key)
	EXEC gsp_TPaymentRecord_Update @Key,@TIdentityUserId,@TGroupKey,@TTournamentKey,@TGroupToTournamentKey,@TStripePlanKey,@PaymentType,@StripeId,@StripeStatus,@StripeAmount,@WasSuccess,@DateTimePurchased,@SubscriptionValidTo,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@dlgErrorCode
ELSE
	EXEC gsp_TPaymentRecord_Insert @Key,@TIdentityUserId,@TGroupKey,@TTournamentKey,@TGroupToTournamentKey,@TStripePlanKey,@PaymentType,@StripeId,@StripeStatus,@StripeAmount,@WasSuccess,@DateTimePurchased,@SubscriptionValidTo,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@dlgErrorCode


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR