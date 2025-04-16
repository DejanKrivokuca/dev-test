/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TGroup_Update
						
AUTHOR	:	Ignyte Software © 2011 (DLG 5.0.14.3)
DATE	:	2025-04-09 14:04:13

INPUTS	: 
		@Key uniqueidentifier  
		@LeaderTIdentityUserId uniqueidentifier  
		@SubscrptionTStripePlanKey uniqueidentifier = null  
		@TMessageBoardKey uniqueidentifier  
		@Name nvarchar(50)  
		@ShortName nvarchar(20)  
		@IsPublic bit  
		@TournamentCredits int  
		@IsSubscriptionActive bit  
		@IsExtendedSubscriptionActive bit  
		@IsSubscriptionExpireNotificationActive bit  
		@IsActive bit  
		@DateTimeLastViewed datetime  
		@TStamp datetime  
		@DateCreated datetime  
		@CreatedBy varchar (50)  
		@LastUpdatedBy varchar (50) = null  
		@Source varchar (50)  
		@IsOfficial bit  

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will update 1 row in the table 'TGroup' 

----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TGroup_Update]
@Key uniqueidentifier , 
@LeaderTIdentityUserId uniqueidentifier , 
@SubscrptionTStripePlanKey uniqueidentifier = null , 
@TMessageBoardKey uniqueidentifier , 
@Name nvarchar(50) , 
@ShortName nvarchar(20) , 
@IsPublic bit , 
@TournamentCredits int , 
@IsSubscriptionActive bit , 
@IsExtendedSubscriptionActive bit , 
@IsSubscriptionExpireNotificationActive bit , 
@IsActive bit , 
@DateTimeLastViewed datetime , 
@TStamp datetime , 
@DateCreated datetime , 
@CreatedBy varchar (50) , 
@LastUpdatedBy varchar (50) = null , 
@Source varchar (50) , 
@IsOfficial bit , 
@dlgErrorCode int OUTPUT

AS

SET NOCOUNT ON


--Set default values for all defaulted columns in the table except for newsquentialid()
--since t-sql does not support this in stored procedures
SET @IsPublic = ISNULL(@IsPublic, ((1)));
SET @TournamentCredits = ISNULL(@TournamentCredits, ((0)));
SET @IsSubscriptionActive = ISNULL(@IsSubscriptionActive, ((0)));
SET @IsExtendedSubscriptionActive = ISNULL(@IsExtendedSubscriptionActive, ((0)));
SET @IsSubscriptionExpireNotificationActive = ISNULL(@IsSubscriptionExpireNotificationActive, ((0)));
SET @IsActive = ISNULL(@IsActive, ((1)));
SET @DateTimeLastViewed = ISNULL(@DateTimeLastViewed, (getdate()));
SET @TStamp = ISNULL(@TStamp, (getdate()));
SET @DateCreated = ISNULL(@DateCreated, (getdate()));
SET @CreatedBy = ISNULL(@CreatedBy, (suser_sname()));
SET @Source = ISNULL(@Source, (app_name()));
SET @IsOfficial = ISNULL(@IsOfficial, ((0)));
-- UPDATE a row in the table
UPDATE [dbo].[TGroup]
SET
	[Key] = @Key ,
	[LeaderTIdentityUserId] = @LeaderTIdentityUserId ,
	[SubscrptionTStripePlanKey] = @SubscrptionTStripePlanKey ,
	[TMessageBoardKey] = @TMessageBoardKey ,
	[Name] = @Name ,
	[ShortName] = @ShortName ,
	[IsPublic] = @IsPublic ,
	[TournamentCredits] = @TournamentCredits ,
	[IsSubscriptionActive] = @IsSubscriptionActive ,
	[IsExtendedSubscriptionActive] = @IsExtendedSubscriptionActive ,
	[IsSubscriptionExpireNotificationActive] = @IsSubscriptionExpireNotificationActive ,
	[IsActive] = @IsActive ,
	[DateTimeLastViewed] = @DateTimeLastViewed ,
	[TStamp] = @TStamp ,
	[DateCreated] = @DateCreated ,
	[CreatedBy] = @CreatedBy ,
	[LastUpdatedBy] = @LastUpdatedBy ,
	[Source] = @Source ,
	[IsOfficial] = @IsOfficial
WHERE
[Key] = @Key


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR