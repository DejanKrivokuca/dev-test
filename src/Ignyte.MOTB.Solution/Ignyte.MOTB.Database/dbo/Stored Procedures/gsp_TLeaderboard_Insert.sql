/*
---------------------------------------------------------------------------------------------------
OBJECT NAME : gsp_TLeaderboard_Insert
						
AUTHOR	:	Ignyte Software Inc © 2011 (DLG 4.0.8.0)
DATE	:	2/12/2024 10:19:04 AM

INPUTS	: 
		@Key uniqueidentifier  
		@TOfficialTournamentToGameTypeKey uniqueidentifier  
		@TUserKey uniqueidentifier  
		@Points int  
		@Position int  
		@DateLastUpdated datetime  
		@TStamp datetime  
		@DateCreated datetime  
		@CreatedBy varchar (50)  
		@LastUpdatedBy varchar (50) = null  
		@Source varchar (50)  

OUTPUTS	: 
		@Error     - The return code indicating if there was an error

DESCRIPTION : This stored procedure will insert 1 row in the table 'TLeaderboard' 

----------------------------------------------------------------------------------------------------
*/
CREATE PROCEDURE [dbo].[gsp_TLeaderboard_Insert]
@Key uniqueidentifier , 
@TOfficialTournamentToGameTypeKey uniqueidentifier , 
@TUserKey uniqueidentifier , 
@Points int , 
@Position int , 
@DateLastUpdated datetime , 
@TStamp datetime , 
@DateCreated datetime , 
@CreatedBy varchar (50) , 
@LastUpdatedBy varchar (50) = null , 
@Source varchar (50) , 
@dlgErrorCode int OUTPUT

AS

SET NOCOUNT ON


          -- INSERT a new row in the table
          INSERT INTO [dbo].[TLeaderboard]( [Key],[TOfficialTournamentToGameTypeKey],[TUserKey],[Points],[Position],[DateLastUpdated],[TStamp],[DateCreated],[CreatedBy],[LastUpdatedBy],[Source] )
          VALUES ( @Key,@TOfficialTournamentToGameTypeKey,@TUserKey,@Points,@Position,@DateLastUpdated,@TStamp,@DateCreated,@CreatedBy,@LastUpdatedBy,@Source )


          -- Get the Error Code for the statment just executed
          SET @dlgErrorCode = @@ERROR