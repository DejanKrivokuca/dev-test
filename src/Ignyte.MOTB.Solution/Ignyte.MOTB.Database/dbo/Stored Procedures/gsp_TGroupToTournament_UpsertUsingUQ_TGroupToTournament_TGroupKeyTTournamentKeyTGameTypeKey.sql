/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TGroupToTournament_UpsertUsingUQ_TGroupToTournament_TGroupKeyTTournamentKeyTGameTypeKey
						
AUTHOR	:	Ignyte Software Inc © 2011 (DLG 5.0.0.8)
DATE	:	8/12/2024 2:32:23 PM

INPUTS	: 
		@Key uniqueidentifier  
		@TGroupKey uniqueidentifier  
		@TTournamentKey uniqueidentifier  
		@TGameTypeKey uniqueidentifier  
		@TMessageBoard uniqueidentifier  
		@MaxEntriesPerPlayer int  
		@IncludesPrizePool bit  
		@EntryPaymentMethod nvarchar(50)  
		@EntryPrice float  
		@TStamp datetime  
		@DateCreated datetime  
		@CreatedBy varchar (50)  
		@LastUpdatedBy varchar (50) = null  
		@Source varchar (50)  

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will insert/Update 1 row in the table 'TGroupToTournament' 

----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TGroupToTournament_UpsertUsingUQ_TGroupToTournament_TGroupKeyTTournamentKeyTGameTypeKey]
@Key uniqueidentifier , 
@TGroupKey uniqueidentifier , 
@TTournamentKey uniqueidentifier , 
@TGameTypeKey uniqueidentifier , 
@TMessageBoard uniqueidentifier , 
@MaxEntriesPerPlayer int , 
@IncludesPrizePool bit , 
@EntryPaymentMethod nvarchar(50) , 
@EntryPrice float , 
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
	EXEC gsp_TGroupToTournament_Insert @Key,@TGroupKey,@TTournamentKey,@TGameTypeKey,@TMessageBoard,@MaxEntriesPerPlayer,@IncludesPrizePool,@EntryPaymentMethod,@EntryPrice,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@dlgErrorCode
--Check if record exists for update, if not insert.
ELSE IF EXISTS(SELECT 1 FROM [dbo].TGroupToTournament WHERE [TGameTypeKey] = @TGameTypeKey
 AND [TGroupKey] = @TGroupKey
 AND [TTournamentKey] = @TTournamentKey)
	EXEC gsp_TGroupToTournament_Update @Key,@TGroupKey,@TTournamentKey,@TGameTypeKey,@TMessageBoard,@MaxEntriesPerPlayer,@IncludesPrizePool,@EntryPaymentMethod,@EntryPrice,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@dlgErrorCode
ELSE
	EXEC gsp_TGroupToTournament_Insert @Key,@TGroupKey,@TTournamentKey,@TGameTypeKey,@TMessageBoard,@MaxEntriesPerPlayer,@IncludesPrizePool,@EntryPaymentMethod,@EntryPrice,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source,@dlgErrorCode


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR