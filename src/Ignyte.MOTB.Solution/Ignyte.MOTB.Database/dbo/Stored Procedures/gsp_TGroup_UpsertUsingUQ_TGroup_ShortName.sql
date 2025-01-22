/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TGroup_UpsertUsingUQ_TGroup_ShortName
						
AUTHOR	:	DLG Software © 2011 (DLG 5.0.14.3)
DATE	:	1/20/2025 11:24:56 PM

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

DESCRIPTION : This stored procedure will insert/Update 1 row in the table 'TGroup' 

----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TGroup_UpsertUsingUQ_TGroup_ShortName]
@Key uniqueidentifier , 
@LeaderTIdentityUserId uniqueidentifier , 
@SubscrptionTStripePlanKey uniqueidentifier = null , 
@TMessageBoardKey uniqueidentifier , 
@Name nvarchar(50) , 
@ShortName nvarchar(20) , 
@IsPublic bit , 
@TournamentCredits int , 
@IsSubscriptionActive bit , 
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
SET @IsActive = ISNULL(@IsActive, ((1)));
SET @DateTimeLastViewed = ISNULL(@DateTimeLastViewed, (getdate()));
SET @TStamp = ISNULL(@TStamp, (getdate()));
SET @DateCreated = ISNULL(@DateCreated, (getdate()));
SET @CreatedBy = ISNULL(@CreatedBy, (suser_sname()));
SET @Source = ISNULL(@Source, (app_name()));
SET @IsOfficial = ISNULL(@IsOfficial, ((0)));

--Set default values for all defaulted columns in the table except for newsquentialid()
--since t-sql does not support this in stored procedures
SET @IsPublic = ISNULL(@IsPublic, ((1)));
SET @TournamentCredits = ISNULL(@TournamentCredits, ((0)));
SET @IsSubscriptionActive = ISNULL(@IsSubscriptionActive, ((0)));
SET @IsActive = ISNULL(@IsActive, ((1)));
SET @DateTimeLastViewed = ISNULL(@DateTimeLastViewed, (getdate()));
SET @TStamp = ISNULL(@TStamp, (getdate()));
SET @DateCreated = ISNULL(@DateCreated, (getdate()));
SET @CreatedBy = ISNULL(@CreatedBy, (suser_sname()));
SET @Source = ISNULL(@Source, (app_name()));
SET @IsOfficial = ISNULL(@IsOfficial, ((0)));

--Check Primary Key First for Speed
IF (@Key IS NULL)
	EXEC gsp_TGroup_Insert @Key,@LeaderTIdentityUserId,@SubscrptionTStripePlanKey,@TMessageBoardKey,@Name,@ShortName,@IsPublic,@TournamentCredits,@IsSubscriptionActive,@IsActive,@DateTimeLastViewed,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@IsOfficial,@dlgErrorCode
--Check if record exists for update, if not insert.
ELSE IF EXISTS(SELECT 1 FROM [dbo].TGroup WHERE [ShortName] = @ShortName)
	EXEC gsp_TGroup_Update @Key,@LeaderTIdentityUserId,@SubscrptionTStripePlanKey,@TMessageBoardKey,@Name,@ShortName,@IsPublic,@TournamentCredits,@IsSubscriptionActive,@IsActive,@DateTimeLastViewed,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@IsOfficial,@dlgErrorCode
ELSE
	EXEC gsp_TGroup_Insert @Key,@LeaderTIdentityUserId,@SubscrptionTStripePlanKey,@TMessageBoardKey,@Name,@ShortName,@IsPublic,@TournamentCredits,@IsSubscriptionActive,@IsActive,@DateTimeLastViewed,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@IsOfficial,@dlgErrorCode


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR