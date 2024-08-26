/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TGroupToTournament_Update
						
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

DESCRIPTION : This stored procedure will update 1 row in the table 'TGroupToTournament' 

----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TGroupToTournament_Update]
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

-- UPDATE a row in the table
UPDATE [dbo].[TGroupToTournament]
SET
	[Key] = @Key ,
	[TGroupKey] = @TGroupKey ,
	[TTournamentKey] = @TTournamentKey ,
	[TGameTypeKey] = @TGameTypeKey ,
	[TMessageBoard] = @TMessageBoard ,
	[MaxEntriesPerPlayer] = @MaxEntriesPerPlayer ,
	[IncludesPrizePool] = @IncludesPrizePool ,
	[EntryPaymentMethod] = @EntryPaymentMethod ,
	[EntryPrice] = @EntryPrice ,
	[TStamp] = @TStamp ,
	[DateCreated] = @DateCreated ,
	[CreatedBy] = @CreatedBy ,
	[LastUpdatedBy] = @LastUpdatedBy ,
	[Source] = @Source
WHERE
[Key] = @Key


-- Get the Error Code for the statment just executed
SET @dlgErrorCode = @@ERROR