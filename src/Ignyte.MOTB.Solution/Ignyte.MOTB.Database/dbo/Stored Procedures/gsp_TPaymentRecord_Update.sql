/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TPaymentRecord_Update
						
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

DESCRIPTION : This stored procedure will update 1 row in the table 'TPaymentRecord' 

----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TPaymentRecord_Update]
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
-- UPDATE a row in the table
UPDATE [dbo].[TPaymentRecord]
SET
	[Key] = @Key ,
	[TIdentityUserId] = @TIdentityUserId ,
	[TGroupKey] = @TGroupKey ,
	[TTournamentKey] = @TTournamentKey ,
	[TGroupToTournamentKey] = @TGroupToTournamentKey ,
	[TStripePlanKey] = @TStripePlanKey ,
	[PaymentType] = @PaymentType ,
	[StripeId] = @StripeId ,
	[StripeStatus] = @StripeStatus ,
	[StripeAmount] = @StripeAmount ,
	[WasSuccess] = @WasSuccess ,
	[DateTimePurchased] = @DateTimePurchased ,
	[SubscriptionValidTo] = @SubscriptionValidTo ,
	[TStamp] = @TStamp ,
	[DateCreated] = @DateCreated ,
	[CreatedBy] = @CreatedBy ,
	[LastUpdatedBy] = @LastUpdatedBy ,
	[Source] = @Source
WHERE
[Key] = @Key


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR