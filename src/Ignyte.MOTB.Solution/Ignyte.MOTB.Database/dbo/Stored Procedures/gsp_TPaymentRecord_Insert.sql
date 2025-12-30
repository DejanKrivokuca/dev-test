/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TPaymentRecord_Insert
						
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

DESCRIPTION : This stored procedure will insert 1 row in the table 'TPaymentRecord' 

----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TPaymentRecord_Insert]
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

DECLARE @ShouldReturnValues AS BIT = 0


--Check all columns with defined default values to see if we need to return the generated values
IF (@Key IS NULL OR
@PaymentType IS NULL OR
@StripeAmount IS NULL OR
@DateTimePurchased IS NULL OR
@TStamp IS NULL OR
@DateCreated IS NULL OR
@CreatedBy IS NULL OR
@Source IS NULL)
	SET @ShouldReturnValues = 1


--Set default values for all defaulted columns in the table except for newsquentialid()
--since t-sql does not support this in stored procedures
SET @PaymentType = ISNULL(@PaymentType, ('Subscription'));
SET @StripeAmount = ISNULL(@StripeAmount, ((0)));
SET @DateTimePurchased = ISNULL(@DateTimePurchased, (getdate()));
SET @TStamp = ISNULL(@TStamp, (getdate()));
SET @DateCreated = ISNULL(@DateCreated, (getdate()));
SET @CreatedBy = ISNULL(@CreatedBy, (suser_sname()));
SET @Source = ISNULL(@Source, (app_name()));

--Insert default value if the primary key column is using a default value of newsequentialid().
--Otherwise, we should just check @ShouldReturnValues = 1
IF (@Key IS NULL)
	INSERT INTO [dbo].[TPaymentRecord]( [Key],[TIdentityUserId],[TGroupKey],[TTournamentKey],[TGroupToTournamentKey],[TStripePlanKey],[PaymentType],[StripeId],[StripeStatus],[StripeAmount],[WasSuccess],[DateTimePurchased],[SubscriptionValidTo],[TStamp],[DateCreated],[CreatedBy],[LastUpdatedBy],[Source] )
	OUTPUT inserted.*
	VALUES ( DEFAULT,@TIdentityUserId,@TGroupKey,@TTournamentKey,@TGroupToTournamentKey,@TStripePlanKey,@PaymentType,@StripeId,@StripeStatus,@StripeAmount,@WasSuccess,@DateTimePurchased,@SubscriptionValidTo,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source )
ELSE IF (@ShouldReturnValues = 1)
	INSERT INTO [dbo].[TPaymentRecord]( [Key],[TIdentityUserId],[TGroupKey],[TTournamentKey],[TGroupToTournamentKey],[TStripePlanKey],[PaymentType],[StripeId],[StripeStatus],[StripeAmount],[WasSuccess],[DateTimePurchased],[SubscriptionValidTo],[TStamp],[DateCreated],[CreatedBy],[LastUpdatedBy],[Source] )
	OUTPUT inserted.*
	VALUES ( @Key,@TIdentityUserId,@TGroupKey,@TTournamentKey,@TGroupToTournamentKey,@TStripePlanKey,@PaymentType,@StripeId,@StripeStatus,@StripeAmount,@WasSuccess,@DateTimePurchased,@SubscriptionValidTo,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source )
ELSE
	INSERT INTO [dbo].[TPaymentRecord]( [Key],[TIdentityUserId],[TGroupKey],[TTournamentKey],[TGroupToTournamentKey],[TStripePlanKey],[PaymentType],[StripeId],[StripeStatus],[StripeAmount],[WasSuccess],[DateTimePurchased],[SubscriptionValidTo],[TStamp],[DateCreated],[CreatedBy],[LastUpdatedBy],[Source] )
	VALUES ( @Key,@TIdentityUserId,@TGroupKey,@TTournamentKey,@TGroupToTournamentKey,@TStripePlanKey,@PaymentType,@StripeId,@StripeStatus,@StripeAmount,@WasSuccess,@DateTimePurchased,@SubscriptionValidTo,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source )


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR