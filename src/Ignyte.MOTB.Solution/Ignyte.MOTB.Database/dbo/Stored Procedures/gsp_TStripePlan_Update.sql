/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TStripePlan_Update
						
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

DESCRIPTION : This stored procedure will update 1 row in the table 'TStripePlan' 

----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TStripePlan_Update]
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

-- UPDATE a row in the table
UPDATE [dbo].[TStripePlan]
SET
	[Key] = @Key ,
	[Name] = @Name ,
	[Description] = @Description ,
	[StripeKey] = @StripeKey ,
	[IsSubscription] = @IsSubscription ,
	[IsSinglePayment] = @IsSinglePayment ,
	[IsActive] = @IsActive ,
	[TStamp] = @TStamp ,
	[DateCreated] = @DateCreated ,
	[CreatedBy] = @CreatedBy ,
	[LastUpdatedBy] = @LastUpdatedBy ,
	[Source] = @Source
WHERE
[Key] = @Key


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR