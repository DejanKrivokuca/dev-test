/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TGroup_UpsertUsingUQ_TGroup_ShortName
						
AUTHOR	:	Ignyte Software Inc © 2011 (DLG 5.0.0.8)
DATE	:	8/12/2024 2:32:21 PM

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
@dlgErrorCode int OUTPUT

AS

SET NOCOUNT ON


--Check Primary Key First for Speed
IF (@Key IS NULL)
	EXEC gsp_TGroup_Insert @Key,@LeaderTIdentityUserId,@SubscrptionTStripePlanKey,@TMessageBoardKey,@Name,@ShortName,@IsPublic,@TournamentCredits,@IsSubscriptionActive,@IsActive,@DateTimeLastViewed,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@dlgErrorCode
--Check if record exists for update, if not insert.
ELSE IF EXISTS(SELECT 1 FROM [dbo].TGroup WHERE [ShortName] = @ShortName)
	EXEC gsp_TGroup_Update @Key,@LeaderTIdentityUserId,@SubscrptionTStripePlanKey,@TMessageBoardKey,@Name,@ShortName,@IsPublic,@TournamentCredits,@IsSubscriptionActive,@IsActive,@DateTimeLastViewed,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@dlgErrorCode
ELSE
	EXEC gsp_TGroup_Insert @Key,@LeaderTIdentityUserId,@SubscrptionTStripePlanKey,@TMessageBoardKey,@Name,@ShortName,@IsPublic,@TournamentCredits,@IsSubscriptionActive,@IsActive,@DateTimeLastViewed,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@dlgErrorCode


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR