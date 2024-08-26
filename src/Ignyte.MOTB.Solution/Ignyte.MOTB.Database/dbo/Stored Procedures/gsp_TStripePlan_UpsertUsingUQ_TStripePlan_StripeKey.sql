/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TStripePlan_UpsertUsingUQ_TStripePlan_StripeKey
						
AUTHOR	:	Ignyte Software Inc © 2011 (DLG 5.0.0.8)
DATE	:	8/12/2024 2:32:16 PM

INPUTS	: 
		@Key uniqueidentifier  
		@Name nvarchar(50)  
		@Description nvarchar(500)  
		@StripeKey nvarchar(150)  
		@IsSubscription bit  
		@IsSinglePayment bit  
		@IsActive bit  
		@TStamp datetime  
		@DateCreated datetime  
		@CreatedBy varchar (50)  
		@LastUpdatedBy varchar (50) = null  
		@Source varchar (50)  

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will insert/Update 1 row in the table 'TStripePlan' 

----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TStripePlan_UpsertUsingUQ_TStripePlan_StripeKey]
@Key uniqueidentifier , 
@Name nvarchar(50) , 
@Description nvarchar(500) , 
@StripeKey nvarchar(150) , 
@IsSubscription bit , 
@IsSinglePayment bit , 
@IsActive bit , 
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
	EXEC gsp_TStripePlan_Insert @Key,@Name,@Description,@StripeKey,@IsSubscription,@IsSinglePayment,@IsActive,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@dlgErrorCode
--Check if record exists for update, if not insert.
ELSE IF EXISTS(SELECT 1 FROM [dbo].TStripePlan WHERE [StripeKey] = @StripeKey)
	EXEC gsp_TStripePlan_Update @Key,@Name,@Description,@StripeKey,@IsSubscription,@IsSinglePayment,@IsActive,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@dlgErrorCode
ELSE
	EXEC gsp_TStripePlan_Insert @Key,@Name,@Description,@StripeKey,@IsSubscription,@IsSinglePayment,@IsActive,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@dlgErrorCode


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR