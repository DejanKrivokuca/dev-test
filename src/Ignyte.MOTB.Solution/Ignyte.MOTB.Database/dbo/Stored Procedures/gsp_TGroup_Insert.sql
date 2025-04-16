/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TGroup_Insert
						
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

DESCRIPTION : This stored procedure will insert 1 row in the table 'TGroup' 

----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TGroup_Insert]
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

DECLARE @ShouldReturnValues AS BIT = 0


--Check all columns with defined default values to see if we need to return the generated values
IF (@Key IS NULL OR
@IsPublic IS NULL OR
@TournamentCredits IS NULL OR
@IsSubscriptionActive IS NULL OR
@IsExtendedSubscriptionActive IS NULL OR
@IsSubscriptionExpireNotificationActive IS NULL OR
@IsActive IS NULL OR
@DateTimeLastViewed IS NULL OR
@TStamp IS NULL OR
@DateCreated IS NULL OR
@CreatedBy IS NULL OR
@Source IS NULL OR
@IsOfficial IS NULL)
	SET @ShouldReturnValues = 1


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

--Insert default value if the primary key column is using a default value of newsequentialid().
--Otherwise, we should just check @ShouldReturnValues = 1
IF (@Key IS NULL)
	INSERT INTO [dbo].[TGroup]( [Key],[LeaderTIdentityUserId],[SubscrptionTStripePlanKey],[TMessageBoardKey],[Name],[ShortName],[IsPublic],[TournamentCredits],[IsSubscriptionActive],[IsExtendedSubscriptionActive],[IsSubscriptionExpireNotificationActive],[IsActive],[DateTimeLastViewed],[TStamp],[DateCreated],[CreatedBy],[LastUpdatedBy],[Source],[IsOfficial] )
	OUTPUT inserted.*
	VALUES ( DEFAULT,@LeaderTIdentityUserId,@SubscrptionTStripePlanKey,@TMessageBoardKey,@Name,@ShortName,@IsPublic,@TournamentCredits,@IsSubscriptionActive,@IsExtendedSubscriptionActive,@IsSubscriptionExpireNotificationActive,@IsActive,@DateTimeLastViewed,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@IsOfficial )
ELSE IF (@ShouldReturnValues = 1)
	INSERT INTO [dbo].[TGroup]( [Key],[LeaderTIdentityUserId],[SubscrptionTStripePlanKey],[TMessageBoardKey],[Name],[ShortName],[IsPublic],[TournamentCredits],[IsSubscriptionActive],[IsExtendedSubscriptionActive],[IsSubscriptionExpireNotificationActive],[IsActive],[DateTimeLastViewed],[TStamp],[DateCreated],[CreatedBy],[LastUpdatedBy],[Source],[IsOfficial] )
	OUTPUT inserted.*
	VALUES ( @Key,@LeaderTIdentityUserId,@SubscrptionTStripePlanKey,@TMessageBoardKey,@Name,@ShortName,@IsPublic,@TournamentCredits,@IsSubscriptionActive,@IsExtendedSubscriptionActive,@IsSubscriptionExpireNotificationActive,@IsActive,@DateTimeLastViewed,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@IsOfficial )
ELSE
	INSERT INTO [dbo].[TGroup]( [Key],[LeaderTIdentityUserId],[SubscrptionTStripePlanKey],[TMessageBoardKey],[Name],[ShortName],[IsPublic],[TournamentCredits],[IsSubscriptionActive],[IsExtendedSubscriptionActive],[IsSubscriptionExpireNotificationActive],[IsActive],[DateTimeLastViewed],[TStamp],[DateCreated],[CreatedBy],[LastUpdatedBy],[Source],[IsOfficial] )
	VALUES ( @Key,@LeaderTIdentityUserId,@SubscrptionTStripePlanKey,@TMessageBoardKey,@Name,@ShortName,@IsPublic,@TournamentCredits,@IsSubscriptionActive,@IsExtendedSubscriptionActive,@IsSubscriptionExpireNotificationActive,@IsActive,@DateTimeLastViewed,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@IsOfficial )


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR